namespace TuttiBot.Domain.Memories;

public enum ExtractionState
{
    Open,

    /// <summary>The messages are read; what was found is compared with the bot's memories.</summary>
    Comparing,
    Succeeded,
    Failed,
}
