using Microsoft.Extensions.Logging.Abstractions;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Chat;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Tests;

public sealed class PolicyTests : IActionStore, IActionLog, IPolicyStore, IActionKind, IActionHandler
{
    private BotAction action = null!;
    private int runs;

    public string Kind => action.Kind;
    public string Use => "";
    public bool SafeToRepeat => false;

    // Traces to: L2-034
    [Theory]
    [InlineData("ab")]
    [InlineData("email.send")]
    [InlineData("money.spend")]
    [InlineData("account.signup")]
    public void A_kind_without_a_policy_entry_asks(string kind)
    {
        Decide(kind, ActionState.Proposed);

        Assert.Equal(ActionState.Waiting, action.State);
        Assert.Equal(0, runs);
    }

    // Traces to: L2-035
    [Fact]
    public void A_Running_action_does_not_run_again_unless_that_is_safe()
    {
        Decide("ab", ActionState.Running);

        Assert.Equal(0, runs);
    }

    // Traces to: L2-035
    [Fact]
    public void Only_the_moves_of_the_state_diagram_are_allowed()
    {
        var states = Enum.GetValues<ActionState>();

        Assert.Equal(
            "Proposed>Waiting Proposed>Running Waiting>Running Waiting>Declined Waiting>Expired Running>Done Running>Failed",
            string.Join(' ', from a in states from b in states where BotAction.Allows(a, b) select $"{a}>{b}"));
    }

    private void Decide(string kind, ActionState state)
    {
        action = new(default, default, default, 1, 0, kind, "{}", "Test", state);
        var approvals = new ListedApprovals(this);
        new ActionGate(
            this, this, this, approvals, approvals, new(approvals, [], new(new InMemorySettings()), TimeProvider.System), new([this]), [this], new(), new NoCrashPoint(),
            NullLogger<ActionGate>.Instance).Decide(default);
    }

    BotAction? IActionStore.Find(Guid actionId) => action;
    public IReadOnlyList<BotAction> Running() => [];

    public IReadOnlyList<BotAction> Done(Guid wakeUpId, string kind) => [];

    public IReadOnlyList<BotAction> Unfinished(Guid wakeUpId) => [action];

    public bool TryTransition(Guid actionId, ActionState from, ActionState to)
    {
        action = action with { State = to };
        return true;
    }

    public PolicyDecision? Find(Guid botId, string kind) => null;
    public string? Refuse(System.Text.Json.JsonElement values) => null;
    void IActionHandler.Execute(BotAction a) => runs++;
    void IActionStore.CompleteWithMessage(Guid actionId, Message message, ReplyTiming? timing) { }
    void IActionLog.Reject(BotAction a, string why) => Assert.Fail(why);
}
