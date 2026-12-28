namespace TuttiBot.Application.Bots;

public interface IBotEraser
{
    /// <summary>Erases a bot's private data, declines open approvals, redacts its action log, and keeps shared history (L2-001 AC4, L2-040 AC5).</summary>
    bool Erase(Guid botId);
}
