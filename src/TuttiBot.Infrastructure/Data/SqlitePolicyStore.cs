using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqlitePolicyStore(Database database) : IPolicyStore
{
    public PolicyDecision? Find(Guid botId, string kind) => database.Query(
        "SELECT coalesce((SELECT decision FROM policy_overrides WHERE bot_id = $bot AND kind = $kind), "
        + "(SELECT decision FROM policy_defaults WHERE kind = $kind))",
        r => r.TextOrNull(0) switch
        {
            null => (PolicyDecision?)null,
            nameof(PolicyDecision.Run) => PolicyDecision.Run,
            _ => PolicyDecision.Ask,
        },
        ("$bot", botId), ("$kind", kind)).Single();
}
