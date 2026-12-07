namespace FileStoringService.Entities.Models;

public sealed class StoredFile
{
    public Guid Id { get; }
    public string StudentName { get; }
    public string AssignmentId { get; }
    public string OriginalName { get; }
    public long Size { get; }
    public DateTimeOffset UploadedAt { get; }

    public StoredFile(Guid id, string studentName, string assignmentId, string originalName, long size, DateTimeOffset uploadedAt)
    {
        if (id == Guid.Empty) throw new ArgumentException("id is required");
        if (string.IsNullOrWhiteSpace(studentName)) throw new ArgumentException("studentName is required");
        if (string.IsNullOrWhiteSpace(assignmentId)) throw new ArgumentException("assignmentId is required");
        if (size < 0) throw new ArgumentException("size must be >= 0");

        Id = id;
        StudentName = studentName.Trim();
        AssignmentId = assignmentId.Trim();
        OriginalName = string.IsNullOrWhiteSpace(originalName) ? "file" : Path.GetFileName(originalName);
        Size = size;
        UploadedAt = uploadedAt;
    }
}
