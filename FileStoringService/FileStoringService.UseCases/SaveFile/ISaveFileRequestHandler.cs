namespace FileStoringService.UseCases.SaveFile;

public interface ISaveFileRequestHandler
{
    SaveFileResponse Handle(SaveFileRequest request);
}
