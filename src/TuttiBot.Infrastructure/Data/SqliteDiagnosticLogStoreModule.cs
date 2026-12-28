using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Diagnostics;

namespace TuttiBot.Infrastructure.Data;

public sealed class SqliteDiagnosticLogStoreModule : IServiceModule
{
    public void AddServices(IServiceCollection services) =>
        services.AddSingleton<IDiagnosticLogStore, SqliteDiagnosticLogStore>();
}
