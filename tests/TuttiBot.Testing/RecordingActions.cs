using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Email;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Testing;

public static class RecordingActions
{
    /// <summary>Registers a <see cref="RecordingAction"/> for the kind, both as kind and as handler.</summary>
    /// <summary>Takes out the built-in outside action kinds and handlers, for tests that put their own under those names.</summary>
    public static IServiceCollection RemoveOutside(this IServiceCollection services)
    {
        foreach (var real in services.Where(service =>
            service.ImplementationType == typeof(EmailSendKind)
            || service.ImplementationType == typeof(EmailSendHandler)
            || service.ImplementationType == typeof(MoneySpendKind)
            || service.ImplementationType == typeof(MoneySpendHandler)
            || service.ImplementationType == typeof(AccountSignupKind)
            || service.ImplementationType == typeof(AccountSignupHandler)
            || service.ImplementationType == typeof(GeneralJobKind)
            || service.ImplementationType == typeof(GeneralJobHandler)).ToList())
        {
            services.Remove(real);
        }

        return services;
    }

    /// <summary>Takes out the kind that sends email, for a test that puts its own under the name.</summary>
    public static IServiceCollection RemoveEmail(this IServiceCollection services)
    {
        foreach (var real in services.Where(service =>
            service.ImplementationType == typeof(EmailSendKind) || service.ImplementationType == typeof(EmailSendHandler)).ToList())
        {
            services.Remove(real);
        }

        return services;
    }

    public static IServiceCollection AddRecordingAction(
        this IServiceCollection services, string kind, List<BotAction> executed, params FieldRule[] rules)
    {
        services.AddKeyedSingleton(kind, (provider, _) =>
            new RecordingAction(provider.GetRequiredService<IActionStore>(), executed, kind, rules));
        services.AddSingleton<IActionKind>(provider => provider.GetRequiredKeyedService<RecordingAction>(kind));
        services.AddSingleton<IActionHandler>(provider => provider.GetRequiredKeyedService<RecordingAction>(kind));
        return services;
    }
}
