using FileStoringService.UseCases.SaveFile;

namespace FileStoringService.UseCases.GetFileMeta;

internal sealed class GetFileMetaRequestHandler(IGetFileMetaRepository repository) : IGetFileMetaRequestHandler
{
    public SaveFileResponse? Handle(Guid id) => repository.GetMeta(id)?.ToDto();
}
