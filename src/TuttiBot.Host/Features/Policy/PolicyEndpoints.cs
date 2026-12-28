using TuttiBot.Application.Actions;

namespace TuttiBot.Host.Features.Policy;

public sealed class PolicyEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/policy", (PolicyService policy) => Found(policy.Rules(null)));
        routes.MapPut("/api/policy", (PolicyChange change, PolicyService policy) => Found(policy.Save(null, change.Decisions ?? [])));
        routes.MapGet("/api/bots/{botId:guid}/policy", (Guid botId, PolicyService policy) => Found(policy.Rules(botId)));
        routes.MapPut("/api/bots/{botId:guid}/policy", (Guid botId, PolicyChange change, PolicyService policy) =>
            Found(policy.Save(botId, change.Decisions ?? [])));
    }

    private static IResult Found(IReadOnlyList<PolicyRule>? rules) => rules is null ? Results.NotFound() : Results.Ok(rules);
}
