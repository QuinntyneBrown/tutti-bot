using TuttiBot.Application.Engine;
using TuttiBot.Application.Secrets;
using TuttiBot.Testing;

namespace TuttiBot.Host.Tests;

public sealed class CallbackSecretTests
{
    // Traces to: L2-031, L2-050
    [Fact]
    public void Each_request_has_its_own_secret_which_stays_the_same_after_a_restart()
    {
        var store = new InMemorySecretStore();
        var (one, other) = (Guid.NewGuid(), Guid.NewGuid());

        var secret = new CallbackSecret(store).For(one);

        Assert.Equal(secret, new CallbackSecret(store).For(one));
        Assert.NotEqual(secret, new CallbackSecret(store).For(other));
        Assert.NotEqual(secret, new CallbackSecret(new InMemorySecretStore()).For(one));
        Assert.DoesNotContain(store.Get(SecretNames.CallbackMaster)!, secret);
    }
}
