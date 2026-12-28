using TuttiBot.Application.Changes;
using TuttiBot.Domain.Bots;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Testing;

/// <summary>A check whose world is <see cref="World"/>: a value other than the marker is a change.</summary>
public sealed class ScriptedCheck(string name) : ICheck
{
    private int runs;

    public string Name => name;

    public string? World { get; set; }

    public bool Fails { get; set; }

    public int Runs => Volatile.Read(ref runs);

    public Task<CheckResult?> RunAsync(Bot bot, string? marker, CancellationToken cancellation)
    {
        Interlocked.Increment(ref runs);
        if (Fails)
        {
            throw new InvalidOperationException("Synthetic failure");
        }

        return Task.FromResult(World is null || World == marker ? null : new CheckResult([new DetectedChange($"{name} saw {World}")], World));
    }
}
