namespace FileStoringService.UseCases.GetFile;

public sealed record GetFileResponse(Guid Id, string OriginalName, byte[] Content);
