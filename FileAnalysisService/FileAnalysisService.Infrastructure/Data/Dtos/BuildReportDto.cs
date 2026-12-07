namespace FileAnalysisService.Infrastructure.Data.Dtos;

internal sealed class BuildReportDto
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
