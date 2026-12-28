using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Email;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Testing;

public static class RecordingActions
{
    /// <summary>Registers a <see cref="RecordingAction"/> for the kind, both as kind and as handler.</summary>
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
