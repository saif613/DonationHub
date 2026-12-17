using DonationHub.Api;
using DonationHub.Api.Authorization;
using DonationHub.Api.ExceptionHandlers;
using DonationHub.Api.Extensions;
using DonationHub.Api.Filters;
using DonationHub.Api.Options;
using DonationHub.Application;
using DonationHub.Application.Common.Localization;
using DonationHub.Domain.Common.Results;
using DonationHub.Infrastructure;
using DonationHub.Infrastructure.Persistence.Seeding;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using QuestPDF.Drawing;
using QuestPDF.Infrastructure;
using Scalar.AspNetCore;
using System.Globalization;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddOptions<RateLimitOptions>()
    .BindConfiguration(RateLimitOptions.SectionName)
    .Validate(options =>  
        options.GlobalPermitLimit > 0 &&
        options.AuthPermitLimit > 0 &&
        options.DonationsPermitLimit > 0 &&
        options.WindowMinutes > 0,
        "Invalid rate limit configuration.")
    .ValidateOnStart();

var rateLimitOptions = builder.Configuration
    .GetSection(RateLimitOptions.SectionName)
    .Get<RateLimitOptions>() ?? throw new InvalidOperationException("Rate limit configuration is missing.");

builder.Services.AddRateLimiter(options =>
{

options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
{
            var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: ipAddress,
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = rateLimitOptions.GlobalPermitLimit,
                    Window = TimeSpan.FromMinutes(rateLimitOptions.WindowMinutes),
                    QueueLimit = 0,
                    AutoReplenishment = true
                });
    });

    options.AddPolicy("auth", httpContext =>
    {
        var ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: ipAddress,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = rateLimitOptions.AuthPermitLimit,
                Window = TimeSpan.FromMinutes(rateLimitOptions.WindowMinutes),
                QueueLimit = 0,
                AutoReplenishment = true
            });
    });

    options.AddPolicy("donations", httpContext =>
    {
        var userId = httpContext.User
            .FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?
            .Value ?? "anonymous";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: userId,
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = rateLimitOptions.DonationsPermitLimit,
                Window = TimeSpan.FromMinutes(rateLimitOptions.WindowMinutes),
                QueueLimit = 0,
                AutoReplenishment = true
            });
    });

    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.OnRejected = async (context, cancellationToken) =>
    {
        var httpContext = context.HttpContext;

        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            httpContext.Response.Headers.RetryAfter = Math.Ceiling(retryAfter.TotalSeconds)
            .ToString(CultureInfo.InvariantCulture);
        }

        var error = Errors.Common.RateLimited;
        var result = Result.Failure(error);

        var errorLocalizer = httpContext.RequestServices.GetRequiredService<IErrorLocalizer>();

        var problem = result.ToProblem(httpContext, errorLocalizer);

        await problem.ExecuteResultAsync(new ActionContext(
            httpContext,
            httpContext.GetRouteData(),
            new ActionDescriptor()));
    };
});

var corsSettings = builder.Configuration
    .GetSection(CorsOptions.SectionName)
    .Get<CorsOptions>() ?? new CorsOptions();

builder.Services
    .AddOptions<CorsOptions>()
    .BindConfiguration(CorsOptions.SectionName)
    .Validate(options => options.AllowedOrigins.Length > 0 &&
    options.AllowedOrigins.All(origin =>
    Uri.TryCreate(origin, UriKind.Absolute, out var uri) &&
    (uri.Scheme == Uri.UriSchemeHttp ||
    uri.Scheme == Uri.UriSchemeHttps)) &&
    options.AllowedMethods.Length > 0 &&
    options.AllowedMethods.All(method =>
    !string.IsNullOrWhiteSpace(method)) &&
    options.AllowedHeaders.Length > 0 &&
    options.AllowedHeaders.All(header =>
    !string.IsNullOrWhiteSpace(header)),"Invalid CORS configuration.")
    .ValidateOnStart();

builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsOptions.PolicyName, policy =>
    {
        policy
        .WithOrigins(corsSettings.AllowedOrigins)
        .WithMethods(corsSettings.AllowedMethods)
        .WithHeaders(corsSettings.AllowedHeaders);
    });
});

builder.Services.AddOptions<HangfireDashboardOptions>()
    .BindConfiguration(HangfireDashboardOptions.SectionName)
    .ValidateDataAnnotations()
    .Validate(options => !string.IsNullOrWhiteSpace(options.Username) &&
    !string.IsNullOrWhiteSpace(options.Password), "Hangfire Dashboard credentials are required.")
    .ValidateOnStart();

builder.Services.AddTransient<HangfireDashboardAuthorizationFilter>();

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});

var supportedCultures = new[]
{
    new CultureInfo("en"),
    new CultureInfo("ar")
};

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services
    .AddApiVersioning(options =>
    {
        options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
        options.AssumeDefaultVersionWhenUnspecified = true;
        options.ReportApiVersions = true;
    })
    .AddMvc()
    .AddApiExplorer(options =>
    {
        options.GroupNameFormat = "'v'VVV";
        options.SubstituteApiVersionInUrl = true;
    });

builder.Services.AddOpenApi("v1", option =>
{
    option.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
});
builder.Services.AddInfrastructureServices(builder.Configuration);

var hangfireConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection connection string was not found.");

builder.Services.AddHangfire(configuration =>
{
    configuration.UseSqlServerStorage(hangfireConnectionString);
});

GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute
{
    Attempts = 3,
    OnAttemptsExceeded = AttemptsExceededAction.Fail
});

builder.Services.AddHangfireServer();

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CampaignOwnership", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.AddRequirements(new CampaignOwnershipRequirement());
    });
});

builder.Services.AddApplicationServices();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddScoped<IAuthorizationHandler, CampaignOwnershipHandler>();
builder.Services.AddSingleton<HangfireJobFailureLoggingFilter>();

var app = builder.Build();

var fontsPath = Path.Combine(AppContext.BaseDirectory, "Fonts");

if (!Directory.Exists(fontsPath))
{
    throw new DirectoryNotFoundException($"Fonts directory not found: {fontsPath}");
}

FontManager.RegisterFontsFromDirectory(fontsPath);

GlobalJobFilters.Filters.Add(app.Services.GetRequiredService<HangfireJobFailureLoggingFilter>());

app.UseRequestLocalization(localizationOptions);

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DbSeeder>();

    await seeder.SeedAsync(app.Environment.IsDevelopment());
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseCors(CorsOptions.PolicyName);

app.UseAuthentication();

app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();

app.MapHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization =
    [
        app.Services.GetRequiredService<HangfireDashboardAuthorizationFilter>()
    ]
});

app.Run();
