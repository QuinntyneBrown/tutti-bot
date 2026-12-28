using TuttiBot.Application.Changes;
using TuttiBot.Domain;
using TuttiBot.Domain.Bots;

namespace TuttiBot.Application.Bots;

/// <summary>What the owner does to bots. No action kind reaches it, so no model can change a bot (L2-002).</summary>
public sealed class BotService(IBotStore bots, ChangeFeed changes)
{
    public Bot Create(string? name, string? purpose)
    {
        Check(null, name, purpose, "");
        var bot = Bot.Create(name, purpose);
        bots.Add(bot);
        changes.Publish("bots", bot.Id);
        return bot;
    }

    /// <returns>Null when there is no such bot.</returns>
    public Bot? Edit(Guid id, string? name, string? purpose, string? agentsFile)
    {
        if (bots.Find(id) is not { } bot)
        {
            return null;
        }

        Check(id, name, purpose, agentsFile);
        var edited = bot.Edit(name, purpose, agentsFile);
        bots.Update(edited);
        changes.Publish("bots", id);
        return edited;
    }

    /// <returns>Null when there is no such bot.</returns>
    public Bot? Limit(Guid id, BotLimits limits)
    {
        bots.SaveLimits(id, limits);
        changes.Publish("bots", id);
        return bots.Find(id);
    }

    /// <summary>Changes a bot's active/paused state (L2-001 AC3).</summary>
    public Bot? SetStatus(Guid id, BotStatus status)
    {
        if (bots.Find(id) is not { } bot)
        {
            return null;
        }

        var updated = bot with { Status = status };
        bots.Update(updated);
        changes.Publish("bots", id);
        return updated;
    }

    /// <summary>The store refuses a used name too; here it is said together with the other fields to fix.</summary>
    private void Check(Guid? id, string? name, string? purpose, string? agentsFile)
    {
        var errors = Bot.Problems(name, purpose, agentsFile);
        if (!errors.ContainsKey("name")
            && bots.List().FirstOrDefault(other => other.Id != id && Same(other.Name, name!.Trim())) is { } taken)
        {
            errors["name"] = $"A bot is already called {taken.Name}. Choose another name.";
        }

        if (errors.Count > 0)
        {
            throw new DomainException(errors);
        }
    }

    private static bool Same(string one, string other) => one.ToUpperInvariant() == other.ToUpperInvariant();
}
