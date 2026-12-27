namespace TuttiBot.Domain.Bots;

public sealed record Bot(Guid Id, string Name, string Purpose, string AgentsFile, BotStatus Status, BotLimits Limits)
{
    public const int NameLength = 60;
    public const int PurposeLength = 2000;

    public static Bot Create(string name, string purpose)
    {
        var trimmed = (name ?? "").Trim();
        if (trimmed.Length is 0 or > NameLength)
        {
            throw new DomainException("name", $"Give the bot a name of 1 to {NameLength} characters.");
        }

        var said = (purpose ?? "").Trim();
        if (said.Length is 0 or > PurposeLength)
        {
            throw new DomainException("purpose", $"Say what the bot is for in 1 to {PurposeLength} characters.");
        }

        return new Bot(Guid.NewGuid(), trimmed, said, "", BotStatus.Active, new BotLimits());
    }
}
