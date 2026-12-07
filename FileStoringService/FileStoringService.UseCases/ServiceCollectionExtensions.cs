using FileStoringService.UseCases.GetFile;
using FileStoringService.UseCases.GetFileMeta;
using FileStoringService.UseCases.SaveFile;
using Microsoft.Extensions.DependencyInjection;

namespace FileStoringService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<ISaveFileRequestHandler, SaveFileRequestHandler>();
        services.AddScoped<IGetFileRequestHandler, GetFileRequestHandler>();
        services.AddScoped<IGetFileMetaRequestHandler, GetFileMetaRequestHandler>();
        return services;
    }
}
