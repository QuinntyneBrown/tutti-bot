using TuttiBot.Application.Research;
using TuttiBot.Application.Status;

namespace TuttiBot.Host.Features.Setup;

/// <summary>The two restricted profiles that the owner makes in Tutti (L2-051).</summary>
public sealed class ProfileEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes) =>
        routes.MapGet("/api/settings/profiles", (ProfileStatus profiles, ContainmentRecord containment) => new ProfileView[]
        {
            new("tutti-bot-think", "Writes its output file, nothing else", profiles.Thinking),
            new("tutti-bot-research",
                "Web reading and its output file. Off until you record the check in Settings.", profiles.Research,
                containment.Last?.Cli, containment.Last?.On),
        });
}
