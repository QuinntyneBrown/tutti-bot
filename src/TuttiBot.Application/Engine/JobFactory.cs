using System.Text.Json;
using System.Text.Json.Nodes;
using TuttiBot.Application.Think;
using TuttiBot.Domain.Engine;
using TuttiBot.Domain.Wake;

namespace TuttiBot.Application.Engine;

/// <summary>Builds a job draft once. A retry sends the saved bytes (L2-029).</summary>
public sealed class JobFactory
{
    public const string ThinkingCapability = "agent:tutti-bot-think";

    public EngineRequest Think(Guid botId, WakeUp wakeUp, int step, int attempt, Prompt prompt)
    {
        var id = Guid.NewGuid();
        var draft = new JsonObject
        {
            ["kind"] = "custom",
            ["title"] = $"tutti-bot think {id:N}",
            ["prompt"] = prompt.Text,
            ["output"] = new JsonObject { ["format"] = "json", ["schema"] = JsonNode.Parse(ThinkSchema.Json) },
            ["timeLimitSeconds"] = 300,
            ["requiredCapabilities"] = new JsonArray(ThinkingCapability),
            ["priority"] = wakeUp.Origin == WakeOrigin.Message ? "high" : "normal",
            ["localOnly"] = true,
            ["maxAttempts"] = 1,
            ["dedupKey"] = id.ToString("N"),
        };
        return new EngineRequest(
            id, botId, RequestPurpose.Think, draft.ToJsonString(JsonSerializerOptions.Default), id.ToString("N"),
            RequestState.Saved, wakeUp.Id, step, attempt);
    }
}
