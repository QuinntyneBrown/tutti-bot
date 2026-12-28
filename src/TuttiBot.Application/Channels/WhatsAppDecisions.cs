using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Settings;
using TuttiBot.Application.Status;
using TuttiBot.Domain.Actions;
using TuttiBot.Domain.Chat;

namespace TuttiBot.Application.Channels;

/// <summary>Only the verified owner's direct messages reach this handler (L2-047).</summary>
public sealed class WhatsAppDecisions(
    IWhatsAppInboxStore inbox, IApprovalStore approvals, ApprovalService service, ISettingStore settings,
    ChangeFeed changes, TimeProvider clock) : IStatusSource
{
    private const string Attempts = "whatsapp.wrongCodes";
    private const string Paused = "Too many wrong codes. WhatsApp approvals are paused for 10 minutes. You can still approve in the app.";
    private const string Wrong = "That code doesn’t match an open request. Nothing ran.";
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(10);
    private readonly Lock turn = new();
    private bool wasPaused;

    public string? Offer(Delivery delivery)
    {
        if (delivery.ApprovalId is not { } id || approvals.Find(id) is not { State: ApprovalState.Pending } request
            || request.ExpiresAt <= clock.GetUtcNow())
        {
            return null;
        }

        var content = request.Content;
        var code = RandomNumberGenerator.GetString("ABCDEFGHJKLMNPQRSTUVWXYZ23456789", 6);
        var text = $"Approve? {content.Kind}\nWhy: {request.Reason}\n"
            + (request.Untrusted ? "Based on untrusted content.\n" : "")
            + (content.Current is null ? "" : $"Current: {content.Current}\n")
            + $"{content.Values}\n"
            + (content.Files.Count == 0 ? "" : $"Files: {JsonSerializer.Serialize(content.Files)}\n")
            + $"Expires {request.ExpiresAt:u}\nReply YES {code} or NO {code}.";
        return delivery.BotName.Length + 2 + text.Length <= 4000 && inbox.Reserve(id, Digest(code)) ? text : null;
    }

    public bool Handle(string id, string text)
    {
        var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (words.Length != 2 || words[0] is not ("YES" or "NO"))
        {
            return false;
        }

        lock (turn)
        {
            if (!inbox.Knows(id))
            {
                inbox.Reply(id, Decide(words[0] == "YES", words[1]));
            }
        }

        return true;
    }

    public IEnumerable<SystemCondition> Read()
    {
        lock (turn)
        {
            if (IsPaused(Recent()))
            {
                return [new("whatsappApprovals", ConditionTone.Warning, Paused, "Open approvals", "/approvals")];
            }

            return [];
        }
    }

    private string Decide(bool yes, string code)
    {
        var attempts = Recent();
        if (IsPaused(attempts))
        {
            return Paused;
        }

        if (code.Length == 6 && inbox.Request(Digest(code)) is { } id && approvals.Find(id) is { } request)
        {
            if (request.State == ApprovalState.Expired || request.ExpiresAt <= clock.GetUtcNow())
            {
                return "That request has expired. Nothing ran.";
            }

            if (request.State == ApprovalState.Pending)
            {
                var answer = yes ? service.Approve(id, request.Digest, MessageChannel.WhatsApp) : service.Decline(id, MessageChannel.WhatsApp);
                return answer?.Accepted == true ? (yes ? "Approved." : "Declined. Nothing will run.") : Wrong;
            }
        }

        attempts.Add(clock.GetUtcNow());
        settings.Set(Attempts, JsonSerializer.Serialize(attempts));
        return IsPaused(attempts) ? Paused : Wrong;
    }

    private List<DateTimeOffset> Recent()
    {
        var times = JsonSerializer.Deserialize<List<DateTimeOffset>>(settings.Get(Attempts) ?? "[]")!;
        var cutoff = clock.GetUtcNow() - Window;
        if (times.Count < 5 || times[^1] <= cutoff)
        {
            times.RemoveAll(at => at <= cutoff);
        }

        return times;
    }

    private bool IsPaused(List<DateTimeOffset> times)
    {
        var paused = times.Count >= 5;
        if (paused != wasPaused)
        {
            wasPaused = paused;
            changes.Publish("health");
        }

        return paused;
    }

    private static string Digest(string code) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
}
