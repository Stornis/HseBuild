namespace GatewayService.UseCases.Submissions;

internal sealed class SubmitRequestHandler(IStoreClient store, IAnalyzeClient analyze) : ISubmitRequestHandler
{
    public async Task<SubmissionResponse> Handle(SubmitRequest request, CancellationToken ct)
    {
        var file = await store.UploadAsync(
            request.StudentName, request.AssignmentId, request.FileName, request.Content, ct);
        var report = await analyze.AnalyzeAsync(file.Id, file.StudentName, file.AssignmentId, ct);
        return new SubmissionResponse(
            file.Id, report.Id, file.StudentName, file.AssignmentId,
            report.Success, report.Status, report.Details);
    }
}
