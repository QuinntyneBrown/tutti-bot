namespace TuttiBot.Host.Features.Diagnostics;

public sealed record LatencyFigures(long MedianMs, long P95Ms)
{
    /// <summary>The nearest-rank median and 95th percentile, or null when nothing was recorded.</summary>
    public static LatencyFigures? Of(IEnumerable<long?> times)
    {
        var sorted = times.OfType<long>().Order().ToList();
        return sorted.Count == 0 ? null : new(sorted[(sorted.Count - 1) / 2], sorted[((sorted.Count * 95) + 99) / 100 - 1]);
    }
}
