using System.Text.Json;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Engine;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Engine;

namespace TuttiBot.Application.Actions;

/// <summary>Verifies original photo hashes after a photo job finishes and reports new files and any changes (L2-039 AC4).</summary>
public sealed class PhotosEditResultHandler(IActionStore actions, HostVoice voice, ChangeFeed changes) : IJobResultHandler
{
    public RequestPurpose Purpose => RequestPurpose.Photo;

    public string? OutputSchema => null;

    public void Handle(EngineRequest request)
    {
        if (request.ActionId is not { } actionId)
        {
            return;
        }

        if (request.State != RequestState.Succeeded)
        {
            if (actions.TryTransition(actionId, ActionState.Running, ActionState.Failed))
            {
                voice.Say(request.BotId, "The photo edit job did not finish.");
            }

            Publish(request.BotId);
            return;
        }

        var manifestPath = PhotosEditHandler.ManifestPath(actionId);
        PhotoCheckResult? checkedFiles = null;
        if (File.Exists(manifestPath))
        {
            var stage = JsonSerializer.Deserialize<PhotoStageResult>(File.ReadAllText(manifestPath));
            if (stage is not null)
            {
                checkedFiles = PhotoStagingService.Verify(stage);
            }
        }

        var parts = new List<string>();
        if (checkedFiles is null)
        {
            parts.Add("Photo edit finished.");
        }
        else
        {
            parts.Add(checkedFiles.NewFiles.Count == 0
                ? "Photo edit finished with no new files."
                : $"Photo edit finished. New files: {string.Join(", ", checkedFiles.NewFiles.Select(Path.GetFileName))}.");
            if (checkedFiles.ChangedOriginals.Count > 0)
            {
                parts.Add($"Warning: original files changed: {string.Join(", ", checkedFiles.ChangedOriginals.Select(Path.GetFileName))}.");
            }
        }

        if (actions.TryTransition(actionId, ActionState.Running, ActionState.Done))
        {
            voice.Say(request.BotId, string.Join(" ", parts));
        }

        Publish(request.BotId);
    }

    private void Publish(Guid botId)
    {
        changes.Publish("work", botId);
        changes.Publish("bots", botId);
    }
}
