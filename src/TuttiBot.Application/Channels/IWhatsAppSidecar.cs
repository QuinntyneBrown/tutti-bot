namespace TuttiBot.Application.Channels;

/// <summary>The host's calls to the sidecar.</summary>
public interface IWhatsAppSidecar
{
    /// <summary>Waits for a sidecar that is being started, and does not let one wait to be started again.</summary>
    /// <exception cref="SidecarUnavailableException">None is running soon.</exception>
    Task ReadyAsync(CancellationToken stopping);

    /// <summary>The reported link state or null when the helper cannot answer.</summary>
    Task<string?> StatusAsync(CancellationToken stopping);

    /// <exception cref="SidecarUnavailableException">No sidecar is running, or it did not do it.</exception>
    Task PairAsync(CancellationToken stopping);

    /// <inheritdoc cref="PairAsync"/>
    Task UnpairAsync(CancellationToken stopping);

    /// <summary>The same delivery asked twice is sent once.</summary>
    /// <inheritdoc cref="PairAsync"/>
    Task SendAsync(string deliveryId, string messageId, string to, string text, CancellationToken stopping);
}
