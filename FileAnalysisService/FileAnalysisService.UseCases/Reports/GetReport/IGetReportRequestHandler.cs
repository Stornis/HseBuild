using FileAnalysisService.UseCases.Reports;

namespace FileAnalysisService.UseCases.Reports.GetReport;

public interface IGetReportRequestHandler
{
    BuildReportResponse? Handle(Guid id);
}
