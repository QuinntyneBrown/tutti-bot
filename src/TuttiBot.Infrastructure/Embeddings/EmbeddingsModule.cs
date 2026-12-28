using Microsoft.Extensions.DependencyInjection;
using TuttiBot.Application;
using TuttiBot.Application.Memory;

namespace TuttiBot.Infrastructure.Embeddings;

public sealed class EmbeddingsModule : IServiceModule
{
    public void AddServices(IServiceCollection services) => services.AddSingleton<IEmbeddingModel, OnnxEmbeddingModel>();
}
