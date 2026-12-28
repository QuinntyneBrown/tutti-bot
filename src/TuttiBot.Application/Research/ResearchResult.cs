using TuttiBot.Domain.Watch;

namespace TuttiBot.Application.Research;

/// <summary>What one research job found on the web. <see cref="Findings"/> is JSON with each finding's address.</summary>
public sealed record ResearchResult(Guid Id, Guid BotId, string Request, string Summary, string Findings, DateTimeOffset At)
{
    /// <summary>The prices it found for watched items.</summary>
    public IReadOnlyList<PriceReading> Prices { get; init; } = [];
}
