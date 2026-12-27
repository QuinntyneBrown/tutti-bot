namespace TuttiBot.Application.Channels;

/// <summary>The host's calls to the sidecar.</summary>
public interface IWhatsAppSidecar
{
    /// <exception cref="SidecarUnavailableException">No sidecar is running, or it did not do it.</exception>
    Task PairAsync(CancellationToken stopping);

    /// <inheritdoc cref="PairAsync"/>
    Task UnpairAsync(CancellationToken stopping);

    /// <summary>The same delivery asked twice is sent once.</summary>
    /// <inheritdoc cref="PairAsync"/>
    Task SendAsync(string deliveryId, string messageId, string to, string text, CancellationToken stopping);
}
