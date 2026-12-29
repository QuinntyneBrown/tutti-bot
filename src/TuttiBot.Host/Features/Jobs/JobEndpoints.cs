using TuttiBot.Application.Engine;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Host.Features.Jobs;

public sealed class JobEndpoints : IEndpointModule
{
    /// <summary>The ended jobs that are listed; the action log keeps what they did.</summary>
    private const int MostEnded = 100;

    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/work", (IJobListStore store, EngineStatus engine, TimeProvider clock) =>
        {
            var now = clock.GetUtcNow();
            var found = store.Latest(MostEnded + 1);
            var last = found.Where(job => job.Ended).Skip(MostEnded).FirstOrDefault();
            var jobs = found.Where(job => job != last).ToList();
            return new JobListView(
                [.. jobs.Select(JobRow.Of)],
                last is not null,
                engine.State == EngineState.Connected ? 0 : jobs.Count(job => job.State == RequestState.Unknown && now - job.SentAt >= EngineSender.KeyPeriod),
                jobs.FirstOrDefault(job => job.TooLarge && now - job.EndedAt < TimeSpan.FromDays(1))?.Title);
        });
        routes.MapGet("/api/work/{id:guid}", (Guid id, JobViews views) => views.Find(id) is { } job ? Results.Ok(job) : Results.NotFound());
        routes.MapPost("/api/work/{id:guid}/cancel", async (Guid id, JobCanceller jobs, CancellationToken aborted) => await jobs.CancelAsync(id, aborted) switch
        {
            null => Results.NotFound(),
            CancelOutcome.Asked => Results.Accepted(),
            CancelOutcome.AlreadyEnded => Results.Problem("The job has already ended.", statusCode: StatusCodes.Status409Conflict),
            CancelOutcome.NotKnownYet => Unavailable("It isn’t known yet whether Tutti has it. Try again once Tutti answers."),
            _ => Unavailable("Tutti didn’t answer, so it goes on. Try again."),
        });
        routes.MapPost("/api/work/{id:guid}/resend", (Guid id, UncertainSendResolver resolver) =>
            resolver.Resend(id) is { } next ? Results.Accepted($"/api/work/{next}", new { id = next }) : Results.NotFound());
        routes.MapPost("/api/work/{id:guid}/abandon", (Guid id, UncertainSendResolver resolver) =>
            resolver.Abandon(id) ? Results.NoContent() : Results.NotFound());
    }

    private static IResult Unavailable(string why) => Results.Problem(why, statusCode: StatusCodes.Status503ServiceUnavailable);
}
