using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Chat;

/// <summary>The saved message and the reply the host gave at once, if any.</summary>
public sealed record Receipt(Message Message, Message? HostReply);
