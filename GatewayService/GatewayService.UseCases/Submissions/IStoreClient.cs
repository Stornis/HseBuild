namespace GatewayService.UseCases.Submissions;

public interface IStoreClient
{
    Task<StoredFileMeta> UploadAsync(string studentName, string assignmentId, string fileName, byte[] content, CancellationToken ct);
}

public sealed record StoredFileMeta(
    Guid Id, string StudentName, string AssignmentId, string OriginalName, long Size, DateTimeOffset UploadedAt);
