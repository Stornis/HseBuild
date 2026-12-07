using FileAnalysisService.UseCases.Reports;

namespace FileAnalysisService.UseCases.Reports.Analyze;

public interface IAnalyzeRequestHandler
{
    Task<BuildReportResponse> Handle(AnalyzeRequest request, CancellationToken ct);
}
