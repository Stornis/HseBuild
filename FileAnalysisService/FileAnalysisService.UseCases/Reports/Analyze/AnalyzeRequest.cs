namespace FileAnalysisService.UseCases.Reports.Analyze;

public sealed record AnalyzeRequest(Guid FileId, string StudentName, string AssignmentId);
