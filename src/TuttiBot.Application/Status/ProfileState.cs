namespace TuttiBot.Application.Status;

public enum ProfileState
{
    /// <summary>No job has needed it yet, and Tutti's client API does not list profiles.</summary>
    Unknown,
    Available,

    /// <summary>A job waits because no computer has it.</summary>
    Missing,

    /// <summary>Research waits for the owner's containment check (L2-051).</summary>
    Off,

    /// <summary>The owner recorded the check, so research may run.</summary>
    On,
}
