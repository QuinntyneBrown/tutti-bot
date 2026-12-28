using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Engine;

namespace TuttiBot.Application.Think;

public sealed class ThinkModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<IPromptSection, ActionsSection>();
        services.AddSingleton<IPromptSection, BotSection>();
        services.AddSingleton<IPromptSection, TodaySection>();
        services.AddSingleton<IPromptSection, OwnerSection>();
        services.AddSingleton<IPromptSection, ChangesSection>();
        services.AddSingleton<IPromptSection, RecentMessagesSection>();
        services.AddSingleton<SecretGuard>();
        services.AddSingleton<ContextBuilder>();
        services.AddSingleton<AnswerValidator>();
        services.AddSingleton<Thinker>();
        services.AddSingleton<IJobResultHandler, ThinkResultHandler>();
    }
}
