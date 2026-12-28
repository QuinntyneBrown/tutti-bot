namespace TuttiBot.Application.Recovery;

/// <summary>The boundaries where a stop shall lose and repeat nothing (L2-062).</summary>
public static class CrashPoints
{
    public const string AfterThinkRequest = "after-think-request";
    public const string BeforeStepSaved = "before-step-saved";
    public const string AfterStepSaved = "after-step-saved";
    public const string BeforeDecision = "before-decision";
    public const string AfterDecision = "after-decision";
    public const string AfterWaiting = "after-waiting";
    public const string BeforeApproval = "before-approval";
    public const string AfterApproval = "after-approval";
    public const string AfterReply = "after-reply";
    public const string BeforeJobSent = "before-job-sent";
    public const string AfterJobSent = "after-job-sent";
    public const string AfterJobId = "after-job-id";
    public const string AfterCallbackApplied = "after-callback-applied";
    public const string BeforeHandling = "before-handling";
    public const string AfterHandling = "after-handling";
    public const string BeforeOutsideAction = "before-outside-action";
    public const string DuringOutsideAction = "during-outside-action";
    public const string AfterOutsideAction = "after-outside-action";
    public const string AfterOutsideEnd = "after-outside-end";
    public const string BeforeNotice = "before-notice";
    public const string DuringNotice = "during-notice";
    public const string AfterNotice = "after-notice";
    public const string BeforeChangesSaved = "before-changes-saved";
    public const string AfterChangesSaved = "after-changes-saved";
}
