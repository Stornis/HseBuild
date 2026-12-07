using FileAnalysisService.Entities.Models;
using Riok.Mapperly.Abstractions;

namespace FileAnalysisService.UseCases.Reports;

[Mapper]
internal static partial class ReportMapper
{
    public static partial BuildReportResponse ToDto(this BuildReport report);
}
