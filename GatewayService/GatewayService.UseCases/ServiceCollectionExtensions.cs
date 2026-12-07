using GatewayService.UseCases.Submissions;
using Microsoft.Extensions.DependencyInjection;

namespace GatewayService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<ISubmitRequestHandler, SubmitRequestHandler>();
        return services;
    }
}
