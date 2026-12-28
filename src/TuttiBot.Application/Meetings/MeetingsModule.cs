using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application.Engine;

namespace TuttiBot.Application.Meetings;

public sealed class MeetingsModule : IServiceModule
{
    public void AddServices(IServiceCollection services)
    {
        services.AddSingleton<MeetingService>();
        services.AddSingleton<IJobResultHandler, MinutesResultHandler>();
    }
}
