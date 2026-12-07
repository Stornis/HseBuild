using FileStoringService.Infrastructure.Data;
using FileStoringService.Infrastructure.Data.Files;
using FileStoringService.UseCases.GetFile;
using FileStoringService.UseCases.GetFileMeta;
using FileStoringService.UseCases.SaveFile;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FileStoringService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<FileStoringDbContext>((sp, options) =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<EfFileRepository>();
        services.AddScoped<ISaveFileRepository>(sp => sp.GetRequiredService<EfFileRepository>());
        services.AddScoped<IGetFileRepository>(sp => sp.GetRequiredService<EfFileRepository>());
        services.AddScoped<IGetFileMetaRepository>(sp => sp.GetRequiredService<EfFileRepository>());
        services.AddHostedService<MigrationRunner>();
        return services;
    }
}
