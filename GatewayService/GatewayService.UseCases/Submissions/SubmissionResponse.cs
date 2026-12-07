namespace GatewayService.UseCases.Submissions;

public sealed record SubmissionResponse(
    Guid FileId,
    Guid ReportId,
    string StudentName,
    string AssignmentId,
    bool Success,
    string Status,
    string Details);
