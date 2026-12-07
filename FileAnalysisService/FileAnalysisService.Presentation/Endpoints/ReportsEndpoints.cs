using FileAnalysisService.UseCases.Reports.Analyze;
using FileAnalysisService.UseCases.Reports.GetReport;
using FileAnalysisService.UseCases.Reports.ListReports;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace FileAnalysisService.Presentation.Endpoints;

public static class ReportsEndpoints
{
    public static WebApplication MapReportsEndpoints(this WebApplication app)
    {
        app.MapPost("/analyze", async (AnalyzeRequest request, IAnalyzeRequestHandler handler, CancellationToken ct) =>
            {
                try
                {
                    return Results.Ok(await handler.Handle(request, ct));
                }
                catch (HttpRequestException)
                {
                    return Results.Json(new { error = "file storing service unavailable" },
                        statusCode: StatusCodes.Status503ServiceUnavailable);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Json(new { error = ex.Message },
                        statusCode: StatusCodes.Status502BadGateway);
                }
            })
            .WithTags("Reports")
            .WithName("Analyze");

        app.MapGet("/reports/{id:guid}", (Guid id, IGetReportRequestHandler handler) =>
            {
                var report = handler.Handle(id);
                return report is null
                    ? Results.NotFound(new { error = "report not found" })
                    : Results.Ok(report);
            })
            .WithTags("Reports")
            .WithName("GetReport");

        app.MapGet("/reports", (string assignmentId, IListReportsRequestHandler handler) =>
            {
                if (string.IsNullOrWhiteSpace(assignmentId))
                    return Results.BadRequest(new { error = "assignmentId is required" });
                return Results.Ok(handler.Handle(assignmentId));
            })
            .WithTags("Reports")
            .WithName("ListReports");

        return app;
    }
}
