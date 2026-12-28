using System.Globalization;
using TuttiBot.Application.Settings;
using TuttiBot.Domain;

namespace TuttiBot.Application.Actions;

/// <summary>How long a request waits for the owner (L2-037). A change applies to the requests made after it.</summary>
public sealed class ApprovalLifetime(ISettingStore settings)
{
    public const int DefaultHours = 24;
    public const int MostHours = 168;

    public int Hours => int.TryParse(settings.Get(SettingKeys.ApprovalLifetime), CultureInfo.InvariantCulture, out var hours) ? hours : DefaultHours;

    /// <exception cref="DomainException">Not a whole number from 1 to 168.</exception>
    public void Set(double? hours)
    {
        if (hours is not { } number || number is < 1 or > MostHours || number != Math.Floor(number))
        {
            throw new DomainException("hours", $"Enter a number of hours from 1 to {MostHours}.");
        }

        settings.Set(SettingKeys.ApprovalLifetime, number.ToString(CultureInfo.InvariantCulture));
    }
}
