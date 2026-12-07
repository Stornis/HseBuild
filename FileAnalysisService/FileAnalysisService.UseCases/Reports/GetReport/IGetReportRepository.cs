using FileAnalysisService.Entities.Models;

namespace FileAnalysisService.UseCases.Reports.GetReport;

public interface IGetReportRepository
{
    BuildReport? Get(Guid id);
}
