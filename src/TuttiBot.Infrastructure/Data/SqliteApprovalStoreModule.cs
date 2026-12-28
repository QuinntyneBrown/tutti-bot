using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Actions;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteApprovalStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<IApprovalStore, SqliteApprovalStore>();
        services.AddSingleton<IActionFiles, FolderActionFiles>();
    }
}
