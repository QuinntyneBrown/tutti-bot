using TuttiBot.Domain.Bots;

namespace TuttiBot.Application.Changes;

/// <summary>Compares the world with a saved marker, in C# and without a model (L2-004).</summary>
public interface ICheck
{
    /// <summary>Names the marker, so it never changes.</summary>
    string Name { get; }

    /// <summary>False for a check that something else runs by its name.</summary>
    bool OnHeartbeat => true;

    /// <summary>Null when nothing changed. <paramref name="marker"/> is null until the first change.</summary>
    Task<CheckResult?> RunAsync(Bot bot, string? marker, CancellationToken cancellation);
}
