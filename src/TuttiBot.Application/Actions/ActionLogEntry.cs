namespace TuttiBot.Application.Actions;

/// <summary>What the log keeps of an action that has ended or was rejected (L2-040).</summary>
/// <param name="Bot">Null when the bot was deleted, and then <paramref name="Content"/> and <paramref name="Reason"/> are too.</param>
/// <param name="Content">The values as JSON.</param>
/// <param name="Policy">Run or Ask; null when it was rejected before that.</param>
/// <param name="Decision">Approved, Declined or Expired; null when the owner was not asked.</param>
/// <param name="Channel">Where the owner answered.</param>
/// <param name="Outcome">Done, Failed, Declined, Expired or Rejected.</param>
/// <param name="Detail">Why it was rejected, or how an outside action ended.</param>
public sealed record ActionLogEntry(
    long Id,
    Guid BotId,
    string? Bot,
    string Kind,
    string? Content,
    string? Reason,
    string? Policy,
    string? Decision,
    string? Channel,
    DateTimeOffset? DecidedAt,
    string Outcome,
    string? Detail,
    DateTimeOffset? ProposedAt,
    DateTimeOffset EndedAt);
