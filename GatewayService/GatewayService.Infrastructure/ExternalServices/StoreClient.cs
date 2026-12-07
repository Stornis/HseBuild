using GatewayService.Infrastructure.ExternalServices.FileStoring;
using GatewayService.UseCases.Submissions;
using Refit;

namespace GatewayService.Infrastructure.ExternalServices;

internal sealed class StoreClient(IFileStoringApi api) : IStoreClient
{
    public async Task<StoredFileMeta> UploadAsync(
        string studentName, string assignmentId, string fileName, byte[] content, CancellationToken ct)
    {
        await using var stream = new MemoryStream(content);
        var part = new StreamPart(stream, fileName, "application/octet-stream");
        try
        {
            var dto = await api.UploadAsync(studentName, assignmentId, part);
            return new StoredFileMeta(dto.Id, dto.StudentName, dto.AssignmentId, dto.OriginalName, dto.Size, dto.UploadedAt);
        }
        catch (ApiException ex)
        {
            throw new HttpRequestException("store " + (int)ex.StatusCode + ": " + ex.Content, ex);
        }
    }
}
