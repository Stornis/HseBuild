using FileAnalysisService.UseCases.Reports;

namespace FileAnalysisService.UseCases.Reports.ListReports;

public interface IListReportsRequestHandler
{
    IReadOnlyList<BuildReportResponse> Handle(string assignmentId);
}
