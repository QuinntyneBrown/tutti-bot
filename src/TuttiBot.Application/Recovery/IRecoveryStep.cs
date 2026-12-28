namespace TuttiBot.Application.Recovery;

/// <summary>One part of taking up the work that a stop left, owned by the feature that owns the data (L2-061).</summary>
public interface IRecoveryStep
{
    /// <summary>Lower ones run first. What settles an outcome comes before what can send.</summary>
    int Order { get; }

    /// <summary>Repeats nothing when it runs again.</summary>
    void Run();
}
