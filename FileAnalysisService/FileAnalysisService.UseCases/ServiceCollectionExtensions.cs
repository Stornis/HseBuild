using FileAnalysisService.UseCases.Reports.Analyze;
using FileAnalysisService.UseCases.Reports.GetReport;
using FileAnalysisService.UseCases.Reports.ListReports;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalysisService.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IAnalyzeRequestHandler, AnalyzeRequestHandler>();
        services.AddScoped<IGetReportRequestHandler, GetReportRequestHandler>();
        services.AddScoped<IListReportsRequestHandler, ListReportsRequestHandler>();
        return services;
    }
}
