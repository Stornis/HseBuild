using FileStoringService.Entities.Models;

namespace FileStoringService.UseCases.SaveFile;

internal sealed class SaveFileRequestHandler(ISaveFileRepository repository) : ISaveFileRequestHandler
{
    public SaveFileResponse Handle(SaveFileRequest request)
    {
        var file = new StoredFile(
            Guid.NewGuid(),
            request.StudentName,
            request.AssignmentId,
            request.OriginalName,
            request.Content.LongLength,
            DateTimeOffset.UtcNow);
        repository.Save(file, request.Content);
        return file.ToDto();
    }
}
