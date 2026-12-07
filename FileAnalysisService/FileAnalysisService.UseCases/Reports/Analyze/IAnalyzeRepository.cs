using FileAnalysisService.Entities.Models;

namespace FileAnalysisService.UseCases.Reports.Analyze;

public interface IAnalyzeRepository
{
    Task<(string FileName, byte[] Content)> DownloadAsync(Guid fileId, CancellationToken ct);
    void Save(BuildReport report);
}
