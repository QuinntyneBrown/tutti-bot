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
    }
}
