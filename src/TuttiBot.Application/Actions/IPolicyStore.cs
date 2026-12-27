using TuttiBot.Domain.Actions;

namespace TuttiBot.Application.Actions;

/// <summary>Only reads, so no proposal can change the policy (L2-034).</summary>
public interface IPolicyStore
{
    /// <summary>The bot's override, else the owner's default, else null.</summary>
    PolicyDecision? Find(Guid botId, string kind);
}
