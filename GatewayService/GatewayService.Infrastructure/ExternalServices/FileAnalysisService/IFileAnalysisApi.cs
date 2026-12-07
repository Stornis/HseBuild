using Refit;

namespace GatewayService.Infrastructure.ExternalServices.FileAnalysis;

internal interface IFileAnalysisApi
{
    [Post("/analyze")]
    Task<ReportDto> AnalyzeAsync([Body] AnalyzeBody body);

    [Get("/reports")]
    Task<List<ReportDto>> ListAsync([Query] string assignmentId);

    [Get("/reports/{id}")]
    Task<ReportDto> GetAsync(Guid id);
}

internal sealed class AnalyzeBody
{
    public Guid FileId { get; set; }
    public string StudentName { get; set; } = "";
    public string AssignmentId { get; set; } = "";
}

internal sealed class ReportDto
{
    public Guid Id { get; set; }
    public Guid FileId { get; set; }
    public string StudentName { get; set; } = "";
    public string AssignmentId { get; set; } = "";
    public bool Success { get; set; }
    public string Status { get; set; } = "";
    public string Details { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
}
