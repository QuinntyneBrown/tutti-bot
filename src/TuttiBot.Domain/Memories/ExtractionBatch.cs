namespace TuttiBot.Domain.Memories;

/// <summary>The messages of one conversation that one job reads for memories.</summary>
/// <param name="Attempts">How many jobs in a row have read these messages, this one included.</param>
public sealed record ExtractionBatch(
    Guid Id, Guid BotId, Guid ConversationId, Guid FirstMessageId, Guid LastMessageId, ExtractionState State, int Attempts,
    DateTimeOffset? NextTryAt = null)
{
    /// <summary>10 minutes after the first failure, doubling to 6 hours.</summary>
    public TimeSpan Pause => TimeSpan.FromMinutes(Math.Min(360, 10 * Math.Pow(2, Math.Min(Attempts, 7) - 1)));
}
