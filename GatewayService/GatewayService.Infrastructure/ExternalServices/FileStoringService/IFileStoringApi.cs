using Refit;

namespace GatewayService.Infrastructure.ExternalServices.FileStoring;

internal interface IFileStoringApi
{
    [Multipart]
    [Post("/files")]
    Task<StoreFileResponseDto> UploadAsync(
        [AliasAs("studentName")] string studentName,
        [AliasAs("assignmentId")] string assignmentId,
        [AliasAs("file")] StreamPart file);
}

internal sealed class StoreFileResponseDto
{
    public Guid Id { get; set; }
    public string StudentName { get; set; } = "";
    public string AssignmentId { get; set; } = "";
    public string OriginalName { get; set; } = "";
    public long Size { get; set; }
    public DateTimeOffset UploadedAt { get; set; }
}
