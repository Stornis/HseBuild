namespace FileAnalysisService.UseCases.Reports;

public sealed record BuildReportResponse(
    Guid Id, Guid FileId, string StudentName, string AssignmentId,
    bool Success, string Status, string Details, DateTimeOffset CreatedAt);
