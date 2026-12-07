using Refit;

namespace FileAnalysisService.Infrastructure.ExternalServices.FileStoring;

internal interface IFileStoringApi
{
    [Get("/files/{id}")]
    Task<HttpResponseMessage> DownloadAsync(Guid id);
}
