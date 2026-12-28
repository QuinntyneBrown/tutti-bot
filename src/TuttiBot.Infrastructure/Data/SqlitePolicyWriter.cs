using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqlitePolicyWriter(Database database) : IPolicyWriter
{
    public IReadOnlyDictionary<string, PolicyDecision> Set(Guid? botId) => database.Query(
        botId is null ? "SELECT kind, decision FROM policy_defaults" : "SELECT kind, decision FROM policy_overrides WHERE bot_id = $bot",
        // As SqlitePolicyStore: what is not Run asks.
        row => (Kind: row.GetString(0), Decision: row.GetString(1) == nameof(PolicyDecision.Run) ? PolicyDecision.Run : PolicyDecision.Ask),
        ("$bot", botId)).ToDictionary(set => set.Kind, set => set.Decision);

    public void Save(Guid? botId, IReadOnlyDictionary<string, PolicyDecision?> decisions) => database.InTransaction(connection =>
    {
        foreach (var (kind, decision) in decisions)
        {
            (string, object?)[] values = [("$bot", botId), ("$kind", kind), ("$decision", decision?.ToString())];
            connection.Execute((botId, decision) switch
            {
                (null, null) => "DELETE FROM policy_defaults WHERE kind = $kind",
                (null, _) => "INSERT INTO policy_defaults (kind, decision) VALUES ($kind, $decision) "
                    + "ON CONFLICT (kind) DO UPDATE SET decision = $decision",
                (_, null) => "DELETE FROM policy_overrides WHERE bot_id = $bot AND kind = $kind",
                _ => "INSERT INTO policy_overrides (bot_id, kind, decision) VALUES ($bot, $kind, $decision) "
                    + "ON CONFLICT (bot_id, kind) DO UPDATE SET decision = $decision",
            }, values);
        }
    });
}
