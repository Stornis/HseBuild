using FileAnalysisService.Entities.Models;
using FileAnalysisService.Infrastructure.Data.Dtos;
using Riok.Mapperly.Abstractions;

namespace FileAnalysisService.Infrastructure.Data;

[Mapper]
internal static partial class DataMapper
{
    public static partial BuildReportDto ToDto(this BuildReport entity);
    public static partial BuildReport ToEntity(this BuildReportDto dto);
}
