namespace GatewayService.UseCases.Submissions;

public interface ISubmitRequestHandler
{
    Task<SubmissionResponse> Handle(SubmitRequest request, CancellationToken ct);
}
