using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Actions;
using TuttiBot.Application.Think;

namespace TuttiBot.Application.Records;

public sealed class RecordsModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<RecordText>();
        services.AddSingleton<RecordSource>();
        services.AddSingleton<RecordQueryCatalog>();
        services.AddSingleton<IPromptSection, QueryResultsSection>();
        services.AddSingleton<IActionKind, RecordsQueryKind>();
        services.AddSingleton<IActionHandler, RecordsQueryHandler>();
        services.AddSingleton<IActionKind, RecordsWriteKind>();
        services.AddSingleton<IActionTarget, RecordWriteTarget>();
        services.AddSingleton<IActionHandler, RecordWriteHandler>();
    }
}
