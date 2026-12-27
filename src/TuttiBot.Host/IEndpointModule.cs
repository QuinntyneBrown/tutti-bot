namespace TuttiBot.Host;

/// <summary>The routes of one feature folder, found by reflection like <c>IServiceModule</c>.</summary>
public interface IEndpointModule
{
    void MapEndpoints(IEndpointRouteBuilder routes);
}
