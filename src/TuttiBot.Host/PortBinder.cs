using System.Net;
using System.Net.NetworkInformation;

namespace TuttiBot.Host;

/// <summary>Sees a port as taken even where the system would still let loopback be bound over it.</summary>
public static class PortBinder
{
    public static bool IsHeld(int port) =>
        IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(listener => listener.Port == port
            && (IPAddress.IsLoopback(listener.Address)
                || listener.Address.Equals(IPAddress.Any)
                || listener.Address.Equals(IPAddress.IPv6Any)));
}
