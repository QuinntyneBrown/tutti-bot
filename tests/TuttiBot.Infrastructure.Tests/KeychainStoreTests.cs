using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Secrets;
using TuttiBot.Infrastructure.Secrets;
using TuttiBot.Testing;

namespace TuttiBot.Infrastructure.Tests;

public sealed class KeychainStoreTests
{
    private const string Name = SecretNames.TuttiToken;
    private const string Secret = "synthetic-token-7f3a91c4";

    // Traces to: L2-050
    [Fact]
    public void A_secret_round_trips_through_a_temporary_keychain_and_reaches_no_file() => OnMacOS(keychain =>
    {
        var store = Store(keychain.Path);
        Assert.Null(store.Get(Name));
        store.Set(Name, "synthetic-first-value");
        store.Set(Name, Secret);
        Assert.Equal(Secret, Store(keychain.Path).Get(Name));
        AssertNoFileHolds(keychain.Folder);

        store.Delete(Name);
        store.Delete(Name);
        Assert.Null(store.Get(Name));
    });

    // Traces to: L2-050
    [Fact]
    public void A_locked_or_missing_keychain_refuses_with_a_reason_until_unlocked() => OnMacOS(keychain =>
    {
        var store = Store(keychain.Path);
        store.Set(Name, Secret);
        keychain.Lock();
        AssertRefuses(store, "The keychain is locked.");
        var missing = Path.Combine(keychain.Folder, "missing.keychain");
        AssertRefuses(Store(missing), "The keychain cannot be found.");
        Assert.False(File.Exists(missing));
        AssertNoFileHolds(keychain.Folder);

        keychain.Unlock();
        Assert.Equal(Secret, store.Get(Name));
    });

    // Traces to: L2-050
    [Theory]
    [InlineData("OSX", "KeychainStore")]
    [InlineData("WINDOWS", "CredentialManagerStore")]
    [InlineData("LINUX", null)]
    public void Each_system_gets_only_its_store(string system, string? store) =>
        Assert.Equal(store is null ? [] : [store], Registered(all => SecretsModule.Add(all, OSPlatform.Create(system).Equals)));

    // Traces to: L2-050
    [Fact]
    public void The_host_gets_its_systems_store() =>
        Assert.Equal(
            Registered(all => SecretsModule.Add(all, RuntimeInformation.IsOSPlatform)),
            Registered(new SecretsModule().AddServices));

    /// <summary>Elsewhere there is no Keychain, and the store must not be registered.</summary>
    private static void OnMacOS(Action<TemporaryKeychain> test)
    {
        if (!OperatingSystem.IsMacOS())
        {
            Assert.DoesNotContain("KeychainStore", Registered(new SecretsModule().AddServices));
            return;
        }

        using var keychain = new TemporaryKeychain();
        test(keychain);
    }

    private static ISecretStore Store(string path) =>
        OperatingSystem.IsMacOS() ? new KeychainStore(path) : throw new PlatformNotSupportedException();

    private static string?[] Registered(Action<IServiceCollection> add)
    {
        var services = new ServiceCollection();
        add(services);
        return services.Where(service => service.ServiceType == typeof(ISecretStore))
            .Select(service => service.ImplementationInstance?.GetType().Name).ToArray();
    }

    private static void AssertRefuses(ISecretStore store, string reason)
    {
        Action[] uses = [() => store.Get(Name), () => store.Set(Name, Secret), () => store.Delete(Name)];
        foreach (var use in uses)
        {
            Assert.Equal(reason, Assert.Throws<SecretStoreUnavailableException>(use).Message);
        }
    }

    private static void AssertNoFileHolds(string folder) => Assert.All(
        Directory.GetFiles(folder, "*", SearchOption.AllDirectories),
        file => Assert.DoesNotContain(Secret, File.ReadAllText(file, Encoding.Latin1)));
}
