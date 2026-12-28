using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Goals;

namespace TuttiBot.Host.Features.Goals;

public sealed class GoalEndpoints : IEndpointModule
{
    public void MapEndpoints(IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/bots/{botId:guid}/goals", (Guid botId, IGoalStore goals, IApprovalStore approvals) =>
        {
            var notes = goals.Notes(botId, GoalsSection.NotesPerGoal);
            var asked = approvals.Pending().Where(request => request.BotId == botId && request.Content.Kind == GoalChangeKind.Name).ToList();
            return goals.List(botId).Select(goal => GoalView.Of(goal, notes) with
            {
                ChangeWaiting = asked.Find(request => JsonSerializer.Deserialize<JsonElement>(request.Content.Values)
                    .GetProperty("goalId").GetGuid() == goal.Id)?.Id,
            });
        });
        routes.MapPost("/api/bots/{botId:guid}/goals", (Guid botId, GoalFields fields, GoalService goals) =>
            goals.Add(botId, fields.Title, fields.Description, fields.Status, fields.FollowUpOn) is { } goal
                ? Results.Created($"/api/bots/{botId}/goals/{goal.Id}", GoalView.Of(goal, []))
                : Results.NotFound());
        routes.MapPut("/api/bots/{botId:guid}/goals/{goalId:guid}", (Guid botId, Guid goalId, GoalFields fields, GoalService goals) =>
            goals.Edit(botId, goalId, fields.Title, fields.Description, fields.Status, fields.FollowUpOn, fields.Place) is { } goal
                ? Results.Ok(GoalView.Of(goal, []))
                : Results.NotFound());
        routes.MapPost("/api/bots/{botId:guid}/goals/{goalId:guid}/confirm", (Guid botId, Guid goalId, GoalService goals) =>
            goals.Confirm(botId, goalId) ? Results.NoContent() : Results.NotFound());
        routes.MapDelete("/api/bots/{botId:guid}/goals/{goalId:guid}", (Guid botId, Guid goalId, GoalService goals) =>
            goals.Delete(botId, goalId) ? Results.NoContent() : Results.NotFound());
    }
}
