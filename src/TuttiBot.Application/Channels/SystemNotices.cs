using TuttiBot.Application.Status;

namespace TuttiBot.Application.Channels;

/// <summary>
/// Tells the owner outside this app of each condition that its banners show, once while it holds (L2-045). It has to
/// hold, or be gone, for a minute, so that a restart of Tutti tells nothing.
/// </summary>
public sealed class SystemNotices(IEnumerable<IStatusSource> sources, ISystemNoticeStore notices, TimeProvider clock)
{
    private static readonly TimeSpan Settled = TimeSpan.FromMinutes(1);
    private readonly Dictionary<string, (bool Holds, DateTimeOffset Since)> seen = [];

    public void Run()
    {
        var now = clock.GetUtcNow();
        var holding = sources.SelectMany(source => source.Read()).DistinctBy(condition => condition.Kind).ToDictionary(condition => condition.Kind);
        var open = notices.Open();
        foreach (var kind in holding.Keys.Union(open).Union(seen.Keys).ToList())
        {
            var holds = holding.TryGetValue(kind, out var condition);
            if (!seen.TryGetValue(kind, out var before) || before.Holds != holds)
            {
                seen[kind] = (holds, now);
            }
            else if (now - before.Since >= Settled && holds != open.Contains(kind))
            {
                if (holds)
                {
                    notices.Raise(kind, condition!.Text);
                }
                else
                {
                    notices.End(kind);
                }
            }
        }
    }
}
