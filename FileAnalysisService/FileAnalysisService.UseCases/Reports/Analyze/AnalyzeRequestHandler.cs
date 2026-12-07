using FileAnalysisService.Entities.Models;
using FileAnalysisService.UseCases.Reports;

namespace FileAnalysisService.UseCases.Reports.Analyze;

internal sealed class AnalyzeRequestHandler(IAnalyzeRepository repository) : IAnalyzeRequestHandler
{
    public async Task<BuildReportResponse> Handle(AnalyzeRequest request, CancellationToken ct)
    {
        var (name, bytes) = await repository.DownloadAsync(request.FileId, ct);
        var (ok, details) = BuildChecker.Check(name, bytes);
        var report = new BuildReport(
            Guid.NewGuid(), request.FileId, request.StudentName, request.AssignmentId,
            ok, details, DateTimeOffset.UtcNow);
        repository.Save(report);
        return report.ToDto();
    }
}
