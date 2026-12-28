using System.Globalization;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Research;
using TuttiBot.Domain;

namespace TuttiBot.Host.Features.Limits;

public sealed class ResearchTimeEndpoints : IEndpointModule
{
    private const string Format = "HH:mm";

    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/bots/{botId:guid}/research-times", (Guid botId, IResearchTimeStore times) => View(botId, times));
        routes.MapPut("/api/bots/{botId:guid}/research-times",
            (Guid botId, ResearchTimes edit, IResearchTimeStore times, IBotStore bots, TimeProvider clock) =>
            {
                if (bots.Find(botId) is null)
                {
                    return Results.NotFound();
                }

                var now = clock.GetUtcNow();
                times.Replace(botId, [.. (edit.Times ?? []).Select(Read).Distinct().Select(at => new Domain.Bots.ResearchTime(at, now))]);
                return Results.Ok(View(botId, times));
            });
    }

    private static TimeOnly Read(string text) =>
        TimeOnly.TryParseExact(text, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var at)
            ? at
            : throw new DomainException("times", "Enter a time from 00:00 to 23:59.");

    private static ResearchTimes View(Guid botId, IResearchTimeStore times) =>
        new([.. times.List(botId).Select(time => time.At.ToString(Format, CultureInfo.InvariantCulture))]);
}
