using FileStoringService.UseCases.SaveFile;

namespace FileStoringService.UseCases.GetFileMeta;

public interface IGetFileMetaRequestHandler
{
    SaveFileResponse? Handle(Guid id);
}
