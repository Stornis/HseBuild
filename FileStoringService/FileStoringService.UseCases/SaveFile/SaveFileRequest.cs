namespace FileStoringService.UseCases.SaveFile;

public sealed record SaveFileRequest(string StudentName, string AssignmentId, string OriginalName, byte[] Content);
