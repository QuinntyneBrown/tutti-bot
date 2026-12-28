using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;
using TuttiBot.Domain.Actions;

namespace TuttiBot.Testing;

public static class RecordingActions
{
    /// <summary>Registers a <see cref="RecordingAction"/> for the kind, both as kind and as handler.</summary>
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
