using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Changes;
using TuttiBot.Application.Think;

namespace TuttiBot.Application.Records;

public sealed class RecordsModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<RecordText>();
        services.AddSingleton<RecordSource>();
        services.AddSingleton<RecordQueryCatalog>();
        services.AddSingleton<ICheck, FollowUpCheck>();
        services.AddSingleton<IPromptSection, RecordsSection>();
        services.AddSingleton<IPromptSection, QueryResultsSection>();
        services.AddSingleton<IActionKind, RecordsQueryKind>();
        services.AddSingleton<IActionHandler, RecordsQueryHandler>();
        services.AddSingleton<IActionKind, RecordsWriteKind>();
        services.AddSingleton<IActionTarget>(all => ActivatorUtilities.CreateInstance<RecordTarget>(all, RecordsWriteKind.Name));
        services.AddSingleton<IActionHandler, RecordWriteHandler>();
        services.AddSingleton<IActionKind, RecordsDeleteKind>();
        services.AddSingleton<IActionTarget>(all => ActivatorUtilities.CreateInstance<RecordTarget>(all, RecordsDeleteKind.Name));
        services.AddSingleton<IActionHandler, RecordDeleteHandler>();
    }
}
