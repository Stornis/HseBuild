using FileAnalysisService.Infrastructure.Data;
using FileAnalysisService.Infrastructure.Data.Reports;
using FileAnalysisService.Infrastructure.ExternalServices.FileStoring;
using FileAnalysisService.UseCases.Reports.Analyze;
using FileAnalysisService.UseCases.Reports.GetReport;
using FileAnalysisService.UseCases.Reports.ListReports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;

namespace FileAnalysisService.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<FileAnalysisDbContext>((sp, options) =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<EfReportRepository>();
        services.AddScoped<IAnalyzeRepository>(sp => sp.GetRequiredService<EfReportRepository>());
        services.AddScoped<IGetReportRepository>(sp => sp.GetRequiredService<EfReportRepository>());
        services.AddScoped<IListReportsRepository>(sp => sp.GetRequiredService<EfReportRepository>());
        services.AddHostedService<MigrationRunner>();

        services.AddOptions<FileStoringApiOptions>().BindConfiguration("FileStoringApi");
        services.AddRefitClient<IFileStoringApi>()
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<FileStoringApiOptions>>();
                client.BaseAddress = new Uri(options.Value.BaseUrl);
            });

        return services;
    }
}
