namespace GatewayService.UseCases.Submissions;

public interface IAnalyzeClient
{
    Task<ReportMeta> AnalyzeAsync(Guid fileId, string studentName, string assignmentId, CancellationToken ct);
    Task<IReadOnlyList<ReportMeta>> ListByAssignmentAsync(string assignmentId, CancellationToken ct);
    Task<ReportMeta?> GetAsync(Guid id, CancellationToken ct);
}

public sealed record ReportMeta(
    Guid Id, Guid FileId, string StudentName, string AssignmentId,
    bool Success, string Status, string Details, DateTimeOffset CreatedAt);
