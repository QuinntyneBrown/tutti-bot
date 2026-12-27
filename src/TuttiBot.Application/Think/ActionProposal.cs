using System.Text.Json;

namespace TuttiBot.Application.Think;

public sealed record ActionProposal(string Kind, JsonElement Values, string Reason);
