using System.Text.RegularExpressions;
using TuttiBot.Application.Settings;
using TuttiBot.Domain;

namespace TuttiBot.Application.Channels;

/// <summary>The one WhatsApp number that Tutti Bot listens to and writes to, as "+" and digits.</summary>
public sealed partial class OwnerNumber(ISettingStore settings)
{
    public string? Value => settings.Get(SettingKeys.OwnerNumber);

    /// <exception cref="DomainException">It is no international number.</exception>
    public void Save(string? typed)
    {
        var number = Separators().Replace(typed ?? "", "");
        settings.Set(SettingKeys.OwnerNumber, International().IsMatch(number) ? number : throw Refused());
    }

    /// <exception cref="DomainException">None is saved.</exception>
    public void Require()
    {
        if (Value is null)
        {
            throw Refused();
        }
    }

    private static DomainException Refused() =>
        new("ownerNumber", "Enter the number with its country code, like +44 7700 900456.");

    [GeneratedRegex(@"[\s().\-\u2010-\u2015]")]
    private static partial Regex Separators();

    [GeneratedRegex(@"^\+[1-9][0-9]{6,14}\z")]
    private static partial Regex International();
}
