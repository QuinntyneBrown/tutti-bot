using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

namespace TuttiBot.Host.Security;

/// <summary>The loopback address the host answers on, known once it has started.</summary>
public sealed class HostAddress(IServer server)
{
    public string Url
    {
        get
        {
            var address = new Uri(server.Features.Get<IServerAddressesFeature>()!.Addresses.First());
            return $"http://127.0.0.1:{address.Port}";
        }
    }
}
