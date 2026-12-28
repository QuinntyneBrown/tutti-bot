using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Engine;

/// <summary>Builds a job draft once, within Tutti's limits (L2-028). A retry sends the saved bytes (L2-029).</summary>
public sealed class JobFactory
{
    public const string ThinkingCapability = "agent:tutti-bot-think";
    public const string ResearchCapability = "agent:tutti-bot-research";
    /// <summary>What runs on the thinking profile.</summary>
    public static readonly IReadOnlyList<RequestPurpose> ThinkingPurposes =
        [RequestPurpose.Think, RequestPurpose.Extract, RequestPurpose.Compare, RequestPurpose.Minutes];

    public const int ThinkingSeconds = 300;

    public const int MaxBody = 128 * 1024;

    // Text in any script keeps its size: the default encoder makes six bytes of each character that is not ASCII.
    internal static readonly JsonSerializerOptions Json = new(JsonSerializerOptions.Default)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public EngineRequest Think(Guid botId, WakeUp wakeUp, int step, int attempt, int rebuild, Prompt prompt, Guid? retryOf = null) => Draft(
        new JobSpec(botId, RequestPurpose.Think, prompt.Text)
        {
            Schema = ThinkSchema.Json,
            Urgent = wakeUp.Origin == WakeOrigin.Message,
            WakeUpId = wakeUp.Id,
            Step = step,
            Attempt = attempt,
            Rebuild = rebuild,
            RetryOf = retryOf,
        });

    /// <summary>The request to save. It is already Refused when its prompt or body is over the limit.</summary>
    public EngineRequest Draft(JobSpec spec)
    {
        var id = Guid.NewGuid();
        var thinks = ThinkingPurposes.Contains(spec.Purpose);
        var research = spec.Purpose == RequestPurpose.Research;
        var draft = new JsonObject
        {
            ["kind"] = "custom",
            ["title"] = Title(spec.Purpose, id),
            ["prompt"] = Prompt(spec),
            ["timeLimitSeconds"] = Math.Clamp(spec.TimeLimitSeconds ?? (thinks ? ThinkingSeconds : 1800), 60, 14_400),
            ["priority"] = spec.Urgent ? "high" : "normal",
            ["localOnly"] = spec.LocalOnly || !research || spec.After.Any(IsLocal),
            // A rerun would repeat a model call past the daily limit, or an unrestricted agent's work (ADR 0021).
            ["maxAttempts"] = 1,
            ["dedupKey"] = id.ToString("N"),
        };
        if (spec.Schema is { } schema)
        {
            draft["output"] = new JsonObject { ["format"] = "json", ["schema"] = JsonNode.Parse(schema) };
        }

        if (thinks || research)
        {
            draft["requiredCapabilities"] = new JsonArray(thinks ? ThinkingCapability : ResearchCapability);
        }

        if (spec.After.Count > 0)
        {
            draft["dependsOn"] = new JsonArray([.. spec.After.Select(earlier => JsonValue.Create(earlier.JobId!.Value.ToString()))]);
        }

        var body = draft.ToJsonString(Json);
        var fits = draft["prompt"]!.GetValue<string>().Length <= ContextBuilder.Budget && Encoding.UTF8.GetByteCount(body) <= MaxBody - CallbackDraft.Room;
        return new EngineRequest(
            id, spec.BotId, spec.Purpose, fits ? body : "", id.ToString("N"), fits ? RequestState.Saved : RequestState.Refused,
            spec.WakeUpId, spec.Step, spec.Attempt)
        {
            ActionId = spec.ActionId,
            ConversationId = spec.ConversationId,
            BatchId = spec.BatchId,
            RetryOf = spec.RetryOf,
            Rebuild = spec.Rebuild,
        };
    }

    /// <summary>The same draft as a new job.</summary>
    public EngineRequest Again(EngineRequest request)
    {
        var id = Guid.NewGuid();
        var draft = JsonNode.Parse(request.Body)!.AsObject();
        draft["title"] = Title(request.Purpose, id);
        draft["dedupKey"] = id.ToString("N");
        draft.Remove("callback"); // It names the first request.
        return new EngineRequest(
            id, request.BotId, request.Purpose, draft.ToJsonString(Json), id.ToString("N"), RequestState.Saved,
            request.WakeUpId, request.Step, request.Attempt + 1)
        {
            ActionId = request.ActionId,
            ConversationId = request.ConversationId,
            BatchId = request.BatchId,
            RetryOf = request.Id,
        };
    }

    private static string Title(RequestPurpose purpose, Guid id) => $"tutti-bot {purpose.ToString().ToLowerInvariant()} {id:N}";

    private static string Prompt(JobSpec spec)
    {
        if (!spec.ReadsResults || spec.After.Count == 0)
        {
            return spec.Prompt;
        }

        var data = new DataBlock();
        var results = spec.After.Select(earlier => data.Write("earlier job", earlier.Result ?? ""));
        return $"{spec.Prompt}\n\n{data.Rule}\n{string.Join('\n', results)}";
    }

    // A body that was cleared after its result was applied counts as local, the default.
    private static bool IsLocal(EngineRequest request) =>
        request.Body.Length == 0 || JsonNode.Parse(request.Body)!["localOnly"]?.GetValue<bool>() == true;
}
