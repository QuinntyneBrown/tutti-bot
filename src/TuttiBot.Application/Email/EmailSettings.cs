using System.Text.Json.Serialization;
using TuttiBot.Domain.Email;

namespace TuttiBot.Application.Email;

/// <summary>Where mail is sent through and to whom notices go. The password is not here (L2-048).</summary>
public sealed record EmailSettings(string Server, int Port, string User, string OwnerAddress)
{
    /// <summary>The address that mail comes from.</summary>
    [JsonIgnore]
    public string Sender => EmailAddress.IsOne(User) ? User : OwnerAddress;
}
