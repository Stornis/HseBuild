namespace FileAnalysisService.Entities.Models;

public sealed class BuildReport
{
    public Guid Id { get; }
    public Guid FileId { get; }
    public string StudentName { get; }
    public string AssignmentId { get; }
    public bool Success { get; }
    public string Status { get; }
    public string Details { get; }
    public DateTimeOffset CreatedAt { get; }

    public BuildReport(Guid id, Guid fileId, string studentName, string assignmentId, bool success, string details, DateTimeOffset createdAt)
    {
        if (id == Guid.Empty) throw new ArgumentException("id is required");
        if (fileId == Guid.Empty) throw new ArgumentException("fileId is required");
        if (string.IsNullOrWhiteSpace(studentName)) throw new ArgumentException("studentName is required");
        if (string.IsNullOrWhiteSpace(assignmentId)) throw new ArgumentException("assignmentId is required");

        Id = id;
        FileId = fileId;
        StudentName = studentName.Trim();
        AssignmentId = assignmentId.Trim();
        Success = success;
        Status = success ? "Success" : "Failed";
        Details = details ?? "";
        CreatedAt = createdAt;
    }
}
