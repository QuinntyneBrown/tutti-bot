using Microsoft.Extensions.DependencyInjection;

namespace TuttiBot.Application;

/// <summary>
/// The services of one feature folder. The host finds every module by reflection, so that a new feature
/// adds its own folder and edits no shared composition file.
/// </summary>
public interface IServiceModule
{
    void AddServices(IServiceCollection services);
}
