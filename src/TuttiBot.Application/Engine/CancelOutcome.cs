namespace TuttiBot.Application.Engine;

public enum CancelOutcome
{
    /// <summary>Tutti was asked to stop it, or it was never sent. Its state follows.</summary>
    Asked,
    AlreadyEnded,

    /// <summary>Its send ended unclearly, so it is not known yet which job to stop.</summary>
    NotKnownYet,
    TuttiDidNotAnswer,
}
