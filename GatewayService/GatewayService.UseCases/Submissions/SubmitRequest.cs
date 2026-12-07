namespace GatewayService.UseCases.Submissions;

public sealed record SubmitRequest(string StudentName, string AssignmentId, string FileName, byte[] Content);
