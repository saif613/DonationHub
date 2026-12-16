using Hangfire.Server;

namespace DonationHub.Api.Filters
{
    public class HangfireJobFailureLoggingFilter(ILogger<HangfireJobFailureLoggingFilter> logger) : IServerFilter
    {
        public void OnPerforming(PerformingContext context)
        {
            // No action needed before the job starts
        }
        public void OnPerformed(PerformedContext context)
        {
            if (context.Exception is null)
                return;

            logger.LogError(context.Exception, "Hangfire job {JobId} failed. Job: {JobType}.{MethodName}", context.BackgroundJob.Id, context.BackgroundJob.Job.Type.FullName, context.BackgroundJob.Job.Method.Name);
        }
    }
}
