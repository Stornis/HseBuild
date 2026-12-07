using FileStoringService.Entities.Models;

namespace FileStoringService.UseCases.SaveFile;

public interface ISaveFileRepository
{
    void Save(StoredFile file, byte[] content);
}
