using FileAnalysisService.Entities.Models;

namespace FileAnalysisService.UseCases.Reports.ListReports;

public interface IListReportsRepository
{
    IReadOnlyList<BuildReport> ByAssignment(string assignmentId);
}
