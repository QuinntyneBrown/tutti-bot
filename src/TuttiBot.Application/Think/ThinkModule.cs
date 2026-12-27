using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Engine;

namespace TuttiBot.Application.Think;

public sealed class ThinkModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<ContextBuilder>();
        services.AddSingleton<AnswerValidator>();
        services.AddSingleton<Thinker>();
        services.AddSingleton<IJobResultHandler, ThinkResultHandler>();
    }
}
