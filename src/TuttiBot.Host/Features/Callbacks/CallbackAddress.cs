using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using TuttiBot.Application.Engine;

namespace TuttiBot.Host.Features.Callbacks;

public sealed class CallbackAddress(IServer server) : ICallbackAddress
{
    public string? For(Guid requestId) =>
        server.Features.Get<IServerAddressesFeature>()?.Addresses.FirstOrDefault() is { } address
        && new Uri(address).Port is var port and > 0
            ? $"http://127.0.0.1:{port}{CallbackEndpoints.Path}/{requestId:N}"
            : null;
}
