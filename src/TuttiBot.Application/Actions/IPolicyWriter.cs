using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>What the owner set. Only <see cref="PolicyService"/> uses it, so nothing a bot proposes can (L2-034).</summary>
public interface IPolicyWriter
{
    /// <param name="botId">Null for what applies to every bot.</param>
    IReadOnlyDictionary<string, PolicyDecision> Set(Guid? botId);

    /// <summary>All of them or none. A null takes the setting away.</summary>
    void Save(Guid? botId, IReadOnlyDictionary<string, PolicyDecision?> decisions);
}
