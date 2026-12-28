using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>What an answer led to. Unless accepted, nothing ran and <see cref="Request"/> is what the owner should see.</summary>
public sealed record ApprovalAnswer(bool Accepted, ApprovalRequest Request);
