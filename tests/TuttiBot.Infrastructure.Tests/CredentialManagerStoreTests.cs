using System.Runtime.InteropServices;
using System.Text;
using TuttiBot.Application.Engine;
using TuttiBot.Application.Secrets;
using TuttiBot.Application.Settings;
using TuttiBot.Domain.Engine;
using TuttiBot.Infrastructure.Data;
using TuttiBot.Infrastructure.Engine;
using TuttiBot.Infrastructure.Secrets;
using TuttiBot.Testing;

namespace TuttiBot.Infrastructure.Tests;

public sealed class CredentialManagerStoreTests
{
    private const string Name = SecretNames.TuttiToken;
    private const string Secret = "synthetic-token-2b8e64d0";
    private const int NoLogonSession = 1312;
    private readonly FakeCredentialApi api = new();

    // Traces to: L2-050
    [Fact]
    public void A_secret_is_written_read_and_deleted_under_the_TuttiBot_name()
    {
        var store = new CredentialManagerStore(api);
        Assert.Null(store.Get(Name));
        store.Set(Name, "synthetic-first-value");
        store.Set(Name, Secret);

        Assert.Equal("TuttiBot/tutti-token", Assert.Single(api.Credentials).Key);
        Assert.Equal(Secret, new CredentialManagerStore(api).Get(Name));

        store.Delete(Name);
        store.Delete(Name);
        Assert.Null(store.Get(Name));
    }

    // Traces to: L2-050
    [Fact]
    public void An_api_error_refuses_every_use_with_a_reason()
    {
        var store = new CredentialManagerStore(api);
        api.Error = 5;

        Action[] uses = [() => store.Get(Name), () => store.Set(Name, Secret), () => store.Delete(Name)];
        Assert.All(uses, use => Assert.Equal(
            "Windows Credential Manager refused the request (error 5).",
            Assert.Throws<SecretStoreUnavailableException>(use).Message));
    }

    // Traces to: L2-050
    [Fact]
    public async Task A_refusing_store_stops_the_engine_until_it_recovers()
    {
        using var folder = new TempFolder();
        await using var tutti = await TuttiDoubleProcess.StartAsync();
        using var database = new Database(new DataFolder(folder.Path));
        new MigrationRunner(database).Run();
        var settings = new SqliteSettingStore(database);
        settings.Set(SettingKeys.EngineAddress, tutti.Url.ToString());
        var store = new CredentialManagerStore(api);
        var client = new TuttiEngineClient(new HttpClient(), settings, store);
        api.Error = NoLogonSession;

        Assert.Throws<SecretStoreUnavailableException>(() => store.Set(Name, tutti.Token));
        var failure = await Assert.ThrowsAsync<EngineUnavailableException>(() => client.GetClientAsync(default));
        Assert.Equal(EngineState.NotConfigured, failure.State);
        Assert.Contains("Credential Manager is not available", failure.Message);
        AssertNoFileHolds(folder.Path, tutti.Token);

        api.Error = 0;
        store.Set(Name, tutti.Token);
        Assert.Equal("Test client", (await client.GetClientAsync(default)).Name);
        AssertNoFileHolds(folder.Path, tutti.Token);
    }

    // Traces to: L2-050
    [Fact]
    public void The_record_matches_CREDENTIALW() => Assert.Equal(
        (80, 40), (Marshal.SizeOf<CredentialRecord>(), (int)Marshal.OffsetOf<CredentialRecord>("Blob")));

    private static void AssertNoFileHolds(string folder, string secret)
    {
        var files = Directory.GetFiles(folder, "*", SearchOption.AllDirectories);
        Assert.NotEmpty(files);
        Assert.All(files, file =>
        {
            using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            Assert.DoesNotContain(secret, new StreamReader(stream, Encoding.Latin1).ReadToEnd());
        });
    }
}
