namespace FileStoringService.UseCases.GetFile;

public interface IGetFileRequestHandler
{
    GetFileResponse? Handle(Guid id);
}
