namespace TuttiBot.Domain.Bots;

public sealed record Bot(Guid Id, string Name, string Purpose, string AgentsFile, BotStatus Status, BotLimits Limits)
{
    public const int NameLength = 60;
    public const int PurposeLength = 2000;
    public const int AgentsFileLength = 8000;

    public static Bot Create(string? name, string? purpose) =>
        new Bot(Guid.NewGuid(), "", "", "", BotStatus.Active, new BotLimits()).Edit(name, purpose, "");

    /// <exception cref="DomainException">Names every field to fix.</exception>
    public Bot Edit(string? name, string? purpose, string? agentsFile)
    {
        var errors = Problems(name, purpose, agentsFile);
        return errors.Count > 0
            ? throw new DomainException(errors)
            : this with { Name = name!.Trim(), Purpose = purpose!.Trim(), AgentsFile = agentsFile ?? "" };
    }

    public static Dictionary<string, string> Problems(string? name, string? purpose, string? agentsFile)
    {
        var errors = new Dictionary<string, string>();
        var said = (name ?? "").Trim().Length;
        if (said is 0 or > NameLength)
        {
            errors["name"] = said is 0 ? "Enter a name." : "Shorten the name to 60 characters or fewer.";
        }

        if ((purpose ?? "").Trim().Length is 0 or > PurposeLength)
        {
            errors["purpose"] = "Say what this bot is for, in 1 to 2,000 characters.";
        }

        if (agentsFile?.Length > AgentsFileLength)
        {
            errors["agentsFile"] = "Shorten the agents file to 8,000 characters or fewer.";
        }

        return errors;
    }
}
