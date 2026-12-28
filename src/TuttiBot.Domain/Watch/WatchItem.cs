namespace TuttiBot.Domain.Watch;

/// <summary>A thing that a bot checks again on an interval (L2-026).</summary>
/// <param name="Untrusted">Written while outside text was in the prompt, and not yet confirmed by the owner.</param>
public sealed record WatchItem(
    Guid Id, Guid BotId, string Description, string? Url, WatchInterval Interval, DateTimeOffset NextCheckAt, Price? Target,
    bool Untrusted = false)
{
    public const int DescriptionLength = 200;
    public const int UrlLength = 2000;
    public const int MostPerBot = 50;

    /// <summary>The first check is due at once.</summary>
    public static WatchItem Create(
        Guid botId, string? description, string? url, WatchInterval interval, Price? target, DateTimeOffset now, bool untrusted = false) =>
        new WatchItem(Guid.NewGuid(), botId, "", null, interval, now, null, untrusted).Edit(description, url, interval, target, now);

    /// <exception cref="DomainException">Names every field to fix.</exception>
    public WatchItem Edit(string? description, string? url, WatchInterval interval, Price? target, DateTimeOffset now)
    {
        var errors = new Dictionary<string, string>();
        var what = (description ?? "").Trim();
        if (what.Length is 0 or > DescriptionLength)
        {
            errors["description"] = what.Length is 0 ? "Enter what to watch." : "Shorten this to 200 characters or fewer.";
        }

        var address = string.IsNullOrWhiteSpace(url) ? null : url.Trim();
        if (address is not null && !IsWebAddress(address))
        {
            errors["url"] = "Enter an address that starts with https:// or http://.";
        }

        if (!Enum.IsDefined(interval))
        {
            errors["interval"] = "Choose hourly, daily or weekly.";
        }

        if (target is { Valid: false })
        {
            errors["targetPrice"] = "Enter an amount of 0 or more and a currency such as GBP.";
        }

        if (errors.Count > 0)
        {
            throw new DomainException(errors);
        }

        var soonest = now + Length(interval);
        return this with
        {
            Description = what, Url = address, Interval = interval, Target = target, NextCheckAt = NextCheckAt < soonest ? NextCheckAt : soonest,
        };
    }

    /// <summary>The first time after now that is a whole number of intervals later, so missed checks count as one.</summary>
    public DateTimeOffset After(DateTimeOffset now)
    {
        var length = Length(Interval);
        return NextCheckAt > now ? NextCheckAt : NextCheckAt + (((now - NextCheckAt).Ticks / length.Ticks) + 1) * length;
    }

    public static bool IsWebAddress(string text) => text.Length <= UrlLength && Uri.TryCreate(text, UriKind.Absolute, out var address)
        && address.Scheme is ("https" or "http") && address.Host.Length > 0 && address.UserInfo.Length == 0;

    private static TimeSpan Length(WatchInterval interval) => interval switch
    {
        WatchInterval.Hourly => TimeSpan.FromHours(1),
        WatchInterval.Daily => TimeSpan.FromDays(1),
        _ => TimeSpan.FromDays(7),
    };
}
