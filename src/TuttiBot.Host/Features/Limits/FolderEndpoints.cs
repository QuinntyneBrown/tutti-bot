using TuttiBot.Application.Changes;

namespace TuttiBot.Host.Features.Limits;

public sealed class FolderEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/bots/{botId:guid}/folders", (Guid botId, IWatchedFolders folders) => new FolderPaths(folders.Of(botId)));
        routes.MapPut("/api/bots/{botId:guid}/folders", (Guid botId, FolderPaths wanted, IWatchedFolders folders, WatchedFolderService service) =>
            service.Replace(botId, wanted.Paths ?? []) ? Results.Ok(new FolderPaths(folders.Of(botId))) : Results.NotFound());
        // Says whether a folder could be watched, and changes nothing.
        routes.MapPost("/api/folders/check", (FolderPath typed, WatchedFolderService service) => new FolderPath(service.Check(typed.Path)));
    }
}
