using FileStoringService.UseCases.GetFile;
using FileStoringService.UseCases.GetFileMeta;
using FileStoringService.UseCases.SaveFile;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FileStoringService.Presentation.Endpoints;

public static class FilesEndpoints
{
    public static WebApplication MapFilesEndpoints(this WebApplication app)
    {
        app.MapGroup("/files")
            .WithTags("Files")
            .MapUpload()
            .MapDownload()
            .MapMeta();
        return app;
    }

    private static IEndpointRouteBuilder MapUpload(this IEndpointRouteBuilder group)
    {
        group.MapPost("/", async (HttpRequest request, ISaveFileRequestHandler handler, CancellationToken ct) =>
            {
                if (!request.HasFormContentType)
                    return Results.BadRequest(new { error = "form is required" });

                var form = await request.ReadFormAsync(ct);
                var file = form.Files.GetFile("file");
                if (file is null)
                    return Results.BadRequest(new { error = "file is required" });

                await using var ms = new MemoryStream();
                await file.CopyToAsync(ms, ct);
                var response = handler.Handle(new SaveFileRequest(
                    form["studentName"].ToString(),
                    form["assignmentId"].ToString(),
                    file.FileName,
                    ms.ToArray()));
                return Results.Created($"/files/{response.Id}", response);
            })
            .WithName("SaveFile")
            .DisableAntiforgery();
        return group;
    }

    private static IEndpointRouteBuilder MapDownload(this IEndpointRouteBuilder group)
    {
        group.MapGet("/{id:guid}", (Guid id, IGetFileRequestHandler handler) =>
            {
                var file = handler.Handle(id);
                if (file is null)
                    return Results.NotFound(new { error = "file not found" });
                return Results.File(file.Content, "application/octet-stream", file.OriginalName);
            })
            .WithName("DownloadFile");
        return group;
    }

    private static IEndpointRouteBuilder MapMeta(this IEndpointRouteBuilder group)
    {
        group.MapGet("/{id:guid}/meta", (Guid id, IGetFileMetaRequestHandler handler) =>
            {
                var meta = handler.Handle(id);
                return meta is null
                    ? Results.NotFound(new { error = "file not found" })
                    : Results.Ok(meta);
            })
            .WithName("GetFileMeta");
        return group;
    }
}
