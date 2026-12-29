using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TuttiBot.Application.Secrets;
using TuttiBot.Infrastructure.Secrets;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class CredentialStoreUnavailableTests : HostTest
{
    // Traces to: L2-050
    [Fact]
    public async Task Unavailable_secret_store_surfaces_status_refuses_saves_and_writes_no_plaintext()
    {
        const string secretToken = "synthetic-top-secret-token-xyz";
        const string mailPassword = "synthetic-top-secret-mail-pw";

        await using var host = await TestHosting.StartAsync(
            new() { DataFolder = Folder.Path, Port = 0, PollInterval = TimeSpan.FromMilliseconds(50) },
            Tutti.Url,
            Tutti.Token,
            replace: services =>
            {
                services.RemoveAll<ISecretStore>();
                services.AddSingleton<ISecretStore, UnavailableSecretStore>();
            });
        await host.SignInAsync();

        var status = await host.Client.GetFromJsonAsync<JsonElement>("/api/status");
        Assert.Contains(status.EnumerateArray(), item =>
            item.GetProperty("kind").GetString() == "secrets"
            && item.GetProperty("text").GetString()!.Contains("credential store", StringComparison.OrdinalIgnoreCase));

        using var engineSave = await host.Client.PostAsJsonAsync(
            "/api/settings/engine",
            new { address = Tutti.Url.ToString(), token = Tutti.Token });
        Assert.Equal(HttpStatusCode.ServiceUnavailable, engineSave.StatusCode);

        using var mailSave = await host.Client.PutAsJsonAsync(
            "/api/settings/email",
            new { server = "localhost", port = 587, user = "bot@example.com", password = mailPassword, ownerAddress = "owner@example.com" });
        Assert.Equal(HttpStatusCode.ServiceUnavailable, mailSave.StatusCode);

        await host.DisposeAsync();

        // Verify zero synthetic secrets leaked to any file inside the data folder.
        foreach (var file in Directory.EnumerateFiles(Folder.Path, "*", SearchOption.AllDirectories))
        {
            if (Path.GetFileName(file).Equals("host.lock", StringComparison.OrdinalIgnoreCase))
                continue;
            var bytes = await File.ReadAllBytesAsync(file);
            var text = System.Text.Encoding.UTF8.GetString(bytes);
            Assert.DoesNotContain(Tutti.Token, text, StringComparison.Ordinal);
            Assert.DoesNotContain(secretToken, text, StringComparison.Ordinal);
            Assert.DoesNotContain(mailPassword, text, StringComparison.Ordinal);
        }
    }
}
