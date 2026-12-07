namespace FileStoringService.UseCases.GetFile;

public interface IGetFileRepository
{
    GetFileResponse? Get(Guid id);
}
