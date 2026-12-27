using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application.Think;

public sealed class ThinkModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<ContextBuilder>();
        services.AddSingleton<AnswerValidator>();
        services.AddSingleton<Thinker>();
    }
}
