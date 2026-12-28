using TuttiBot.Application.Engine;

namespace TuttiBot.Application.Tests;

internal sealed class FixedCallbackAddress : ICallbackAddress
{
    public string? For(Guid requestId) => $"http://127.0.0.1:1/callbacks/tutti/{requestId:N}";
}
