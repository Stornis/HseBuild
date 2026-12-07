using FileStoringService.Entities.Models;

namespace FileStoringService.UseCases.GetFileMeta;

public interface IGetFileMetaRepository
{
    StoredFile? GetMeta(Guid id);
}
