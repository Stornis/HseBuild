namespace FileStoringService.Infrastructure.Data.Dtos;

internal sealed class StoredFileDto
{
    public Guid Id { get; set; }
    public string StudentName { get; set; } = "";
    public string AssignmentId { get; set; } = "";
    public string OriginalName { get; set; } = "";
    public long Size { get; set; }
    public DateTimeOffset UploadedAt { get; set; }
}
