using System.Globalization;
using TuttiBot.Application.Changes;
using TuttiBot.Domain.Bots;

namespace TuttiBot.Application.Research;

/// <summary>
/// Reaching a research time counts as a change (L2-008). The marker is the local time that ran last, so a time that
/// the clock shows twice runs once.
/// </summary>
public sealed class ResearchTimeCheck(IResearchTimeStore times, TimeProvider clock) : ICheck
{
    public const string CheckName = "research-time";
    private const string Format = "yyyy-MM-ddTHH:mm";

    public string Name => CheckName;

    // The scheduler runs it, so that the wake-up holds nothing else and is on time.
    public bool OnHeartbeat => false;

    public Task<CheckResult?> RunAsync(Bot bot, string? marker, CancellationToken cancellation)
    {
        var last = marker is null ? (DateTime?)null : DateTime.ParseExact(marker, Format, CultureInfo.InvariantCulture);
        if (ResearchSchedule.Due(times.List(bot.Id), last, clock.GetUtcNow(), clock.LocalTimeZone) is not { } due)
        {
            return Task.FromResult<CheckResult?>(null);
        }

        var text = $"It is one of your research times, {due.ToString("HH:mm", CultureInfo.InvariantCulture)}. Nothing else changed. "
            + "If your goals or watched items need news from the web, propose research.run.";
        return Task.FromResult<CheckResult?>(new([new(text)], due.ToString(Format, CultureInfo.InvariantCulture)));
    }
}
