namespace FileStoringService.UseCases.GetFile;

internal sealed class GetFileRequestHandler(IGetFileRepository repository) : IGetFileRequestHandler
{
    public GetFileResponse? Handle(Guid id) => repository.Get(id);
}
