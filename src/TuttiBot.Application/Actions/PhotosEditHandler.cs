using System.Text.Json;
using TuttiBot.Application.Bots;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Chat;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Think;
using TuttiBot.Application.Wake;
using TuttiBot.Domain;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Actions;

/// <summary>Stages isolated copies of photos and queues a local-only photo job referencing only those copies (L2-039 AC4).</summary>
public sealed class PhotosEditHandler(
    IActionStore actions,
    IEngineRequestStore requests,
    IWatchedFolders folders,
    IWakeStore wakes,
    CallBudget budget,
    RequestPlanner planner,
    SecretGuard guard,
    HostVoice voice) : IActionHandler
{
    public string Kind => PhotosEditKind.Name;

    public bool SafeToRepeat => true;

    public void Execute(BotAction action)
    {
        if (requests.FindForAction(action.Id) is not null)
        {
            return;
        }

        try
        {
            using var values = JsonDocument.Parse(action.Values);
            var resolved = PhotosEditKind.Paths(values.RootElement)
                .Select(path => folders.Resolve(action.BotId, path))
                .ToList();
            if (resolved.Any(path => path is null))
            {
                throw new DomainException("files", "I didn’t edit those photos: a file is no longer in a watched folder.");
            }

            var stage = PhotoStagingService.Stage(resolved.OfType<string>().ToList(), StagingDirectory(action.Id));
            Directory.CreateDirectory(Root);
            File.WriteAllText(ManifestPath(action.Id), JsonSerializer.Serialize(stage));

            var instruction = values.RootElement.GetProperty("instruction").GetString()!;
            var lines = string.Join('\n', stage.StagedFiles.Select(path => $"- {path}"));
            var prompt = $"Edit only these copied files and write new output files into {stage.StagingDirectory}. "
                + $"Do not modify any original files. Only prepare outputs.\n\nInstruction:\n{DataBlock.Filter(instruction)}\n\nCopies:\n{lines}";
            guard.Check(prompt);
            budget.Reserve(action.BotId);
            var request = planner.Plan(new JobSpec(action.BotId, RequestPurpose.Photo, prompt)
            {
                LocalOnly = true,
                Urgent = wakes.Find(action.WakeUpId)?.Origin == WakeOrigin.Message,
                ActionId = action.Id,
            });
            if (request?.State == RequestState.Refused)
            {
                actions.TryTransition(action.Id, ActionState.Running, ActionState.Failed);
            }
        }
        catch (DomainException refusal)
        {
            actions.TryTransition(action.Id, ActionState.Running, ActionState.Failed);
            voice.Say(action.BotId, refusal.Message);
        }
    }

    internal static string Root => Path.Combine(Path.GetTempPath(), "tutti-bot-photos");

    internal static string StagingDirectory(Guid actionId) => Path.Combine(Root, actionId.ToString("N"));

    internal static string ManifestPath(Guid actionId) => Path.Combine(Root, $"{actionId:N}-stage.json");
}
