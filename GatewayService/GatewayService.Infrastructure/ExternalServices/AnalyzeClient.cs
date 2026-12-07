using GatewayService.Infrastructure.ExternalServices.FileAnalysis;
using GatewayService.UseCases.Submissions;
using Refit;

namespace GatewayService.Infrastructure.ExternalServices;

internal sealed class AnalyzeClient(IFileAnalysisApi api) : IAnalyzeClient
{
    public async Task<ReportMeta> AnalyzeAsync(Guid fileId, string studentName, string assignmentId, CancellationToken ct)
    {
        try
        {
            var dto = await api.AnalyzeAsync(new AnalyzeBody
            {
                FileId = fileId,
                StudentName = studentName,
                AssignmentId = assignmentId
            });
            return Map(dto);
        }
        catch (ApiException ex)
        {
            throw new HttpRequestException("analyze " + (int)ex.StatusCode + ": " + ex.Content, ex);
        }
    }

    public async Task<IReadOnlyList<ReportMeta>> ListByAssignmentAsync(string assignmentId, CancellationToken ct)
    {
        try
        {
            var list = await api.ListAsync(assignmentId);
            return list.Select(Map).ToList();
        }
        catch (ApiException ex)
        {
            throw new HttpRequestException("analyze " + (int)ex.StatusCode + ": " + ex.Content, ex);
        }
    }

    public async Task<ReportMeta?> GetAsync(Guid id, CancellationToken ct)
    {
        try
        {
            return Map(await api.GetAsync(id));
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
        catch (ApiException ex)
        {
            throw new HttpRequestException("analyze " + (int)ex.StatusCode + ": " + ex.Content, ex);
        }
    }

    private static ReportMeta Map(ReportDto dto) =>
        new(dto.Id, dto.FileId, dto.StudentName, dto.AssignmentId, dto.Success, dto.Status, dto.Details, dto.CreatedAt);
}
