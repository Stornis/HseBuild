using GatewayService.Infrastructure.ExternalServices;
using GatewayService.Infrastructure.ExternalServices.FileAnalysis;
using GatewayService.Infrastructure.ExternalServices.FileStoring;
using GatewayService.UseCases.Submissions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;

namespace GatewayService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddOptions<FileStoringApiOptions>().BindConfiguration("FileStoringApi");
        services.AddOptions<FileAnalysisApiOptions>().BindConfiguration("FileAnalysisApi");

        services.AddRefitClient<IFileStoringApi>()
            .ConfigureHttpClient((sp, client) =>
            {
                var o = sp.GetRequiredService<IOptions<FileStoringApiOptions>>();
                client.BaseAddress = new Uri(o.Value.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(60);
            });

        services.AddRefitClient<IFileAnalysisApi>()
            .ConfigureHttpClient((sp, client) =>
            {
                var o = sp.GetRequiredService<IOptions<FileAnalysisApiOptions>>();
                client.BaseAddress = new Uri(o.Value.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(60);
            });

        services.AddScoped<IStoreClient, StoreClient>();
        services.AddScoped<IAnalyzeClient, AnalyzeClient>();
        return services;
    }
}
