using FileAnalysisService.UseCases.Reports;

namespace FileAnalysisService.UseCases.Reports.ListReports;

internal sealed class ListReportsRequestHandler(IListReportsRepository repository) : IListReportsRequestHandler
{
    public IReadOnlyList<BuildReportResponse> Handle(string assignmentId) =>
        repository.ByAssignment(assignmentId).Select(x => x.ToDto()).ToList();
}
