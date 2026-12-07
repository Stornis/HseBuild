using GatewayService.UseCases.Submissions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace GatewayService.Presentation.Endpoints;

public static class ApiEndpoints
{
    public static WebApplication MapApiEndpoints(this WebApplication app)
    {
        app.MapPost("/api/submissions", async (HttpRequest request, ISubmitRequestHandler handler, CancellationToken ct) =>
            {
                if (!request.HasFormContentType)
                    return Results.BadRequest(new { error = "form is required" });

                var form = await request.ReadFormAsync(ct);
                var studentName = form["studentName"].ToString();
                var assignmentId = form["assignmentId"].ToString();
                var file = form.Files.GetFile("file");

                if (string.IsNullOrWhiteSpace(studentName) || string.IsNullOrWhiteSpace(assignmentId))
                    return Results.BadRequest(new { error = "studentName and assignmentId are required" });
                if (file is null)
                    return Results.BadRequest(new { error = "file is required" });

                await using var ms = new MemoryStream();
                await file.CopyToAsync(ms, ct);

                try
                {
                    var result = await handler.Handle(
                        new SubmitRequest(studentName, assignmentId, file.FileName, ms.ToArray()), ct);
                    return Results.Ok(result);
                }
                catch (HttpRequestException ex) when (ex.Message.StartsWith("store", StringComparison.Ordinal))
                {
                    return Results.Json(new { error = "File storing service unavailable", detail = ex.Message },
                        statusCode: StatusCodes.Status503ServiceUnavailable);
                }
                catch (HttpRequestException ex)
                {
                    return Results.Json(new { error = "File analysis service unavailable", detail = ex.Message },
                        statusCode: StatusCodes.Status503ServiceUnavailable);
                }
                catch (TaskCanceledException)
                {
                    return Results.Json(new { error = "downstream service timed out" },
                        statusCode: StatusCodes.Status504GatewayTimeout);
                }
            })
            .WithTags("Submissions")
            .DisableAntiforgery();

        app.MapGet("/api/assignments/{assignmentId}/reports", async (
                string assignmentId, IAnalyzeClient analyze, CancellationToken ct) =>
            {
                try
                {
                    return Results.Ok(await analyze.ListByAssignmentAsync(assignmentId, ct));
                }
                catch (HttpRequestException ex)
                {
                    return Results.Json(new { error = "File analysis service unavailable", detail = ex.Message },
                        statusCode: StatusCodes.Status503ServiceUnavailable);
                }
            })
            .WithTags("Reports");

        app.MapGet("/api/reports/{id:guid}", async (Guid id, IAnalyzeClient analyze, CancellationToken ct) =>
            {
                try
                {
                    var report = await analyze.GetAsync(id, ct);
                    return report is null
                        ? Results.NotFound(new { error = "report not found" })
                        : Results.Ok(report);
                }
                catch (HttpRequestException ex)
                {
                    return Results.Json(new { error = "File analysis service unavailable", detail = ex.Message },
                        statusCode: StatusCodes.Status503ServiceUnavailable);
                }
            })
            .WithTags("Reports");

        return app;
    }
}
