using DonationHub.Api;
using DonationHub.Api.Authorization;
using DonationHub.Api.ExceptionHandlers;
using DonationHub.Api.Options;
using DonationHub.Application;
using DonationHub.Infrastructure;
using DonationHub.Infrastructure.Persistence.Seeding;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Scalar.AspNetCore;
using System.Globalization;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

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

var app = builder.Build();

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
app.UseAuthorization();

app.MapControllers();

app.Run();
