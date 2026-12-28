using TuttiBot.Application.Bots;
using TuttiBot.Domain;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>How the owner reads and changes the policy, for every bot or for one (L2-034).</summary>
public sealed class PolicyService(IPolicyWriter policy, ActionKindRegistry kinds, IBotStore bots)
{
    /// <summary>Every kind of action there is.</summary>
    /// <param name="botId">Null for what applies to every bot.</param>
    /// <returns>Null when there is no such bot.</returns>
    public IReadOnlyList<PolicyRule>? Rules(Guid? botId)
    {
        if (Missing(botId))
        {
            return null;
        }

        var defaults = policy.Set(null);
        var own = botId is null ? new Dictionary<string, PolicyDecision>() : policy.Set(botId);
        return [.. kinds.Names
            .Select(kind => (Kind: kind, Words: PolicyWords.Of(kind)))
            .OrderBy(kind => kind.Words.Place).ThenBy(kind => kind.Kind, StringComparer.Ordinal)
            .Select(kind => new PolicyRule(
                kind.Kind, kind.Words.Title, kind.Words.Outside,
                defaults.TryGetValue(kind.Kind, out var set) ? set : DefaultPolicy.For(kind.Kind),
                own.TryGetValue(kind.Kind, out var instead) ? instead : null))];
    }

    /// <summary>Applies to actions proposed from now on. A null lets the bot follow the default again.</summary>
    /// <returns>Null when there is no such bot.</returns>
    /// <exception cref="DomainException">A kind or a value is not known. Nothing was saved.</exception>
    public IReadOnlyList<PolicyRule>? Save(Guid? botId, IReadOnlyDictionary<string, string?> decisions)
    {
        if (Missing(botId))
        {
            return null;
        }

        policy.Save(botId, decisions.ToDictionary(pair => pair.Key, pair => Checked(botId, pair.Key, pair.Value)));
        return Rules(botId);
    }

    private bool Missing(Guid? botId) => botId is { } id && bots.Find(id) is null;

    private PolicyDecision? Checked(Guid? botId, string kind, string? decision)
    {
        if (kinds.Find(kind) is null)
        {
            throw new DomainException("decisions", "There is no such kind of action.");
        }

        return decision switch
        {
            nameof(PolicyDecision.Run) => PolicyDecision.Run,
            nameof(PolicyDecision.Ask) => PolicyDecision.Ask,
            null when botId is not null => null,
            _ => throw new DomainException("decisions", "An action either runs or asks."),
        };
    }
}
