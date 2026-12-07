namespace FileStoringService.UseCases.SaveFile;

public sealed record SaveFileResponse(
    Guid Id, string StudentName, string AssignmentId, string OriginalName, long Size, DateTimeOffset UploadedAt);
