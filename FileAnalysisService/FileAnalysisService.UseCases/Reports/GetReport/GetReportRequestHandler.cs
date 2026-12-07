using FileAnalysisService.UseCases.Reports;

namespace FileAnalysisService.UseCases.Reports.GetReport;

internal sealed class GetReportRequestHandler(IGetReportRepository repository) : IGetReportRequestHandler
{
    public BuildReportResponse? Handle(Guid id) => repository.Get(id)?.ToDto();
}
