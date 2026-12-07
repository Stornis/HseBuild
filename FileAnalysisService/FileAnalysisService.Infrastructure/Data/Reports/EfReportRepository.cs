using FileAnalysisService.Entities.Models;
using FileAnalysisService.Infrastructure.ExternalServices.FileStoring;
using FileAnalysisService.UseCases.Reports.Analyze;
using FileAnalysisService.UseCases.Reports.GetReport;
using FileAnalysisService.UseCases.Reports.ListReports;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysisService.Infrastructure.Data.Reports;

internal sealed class EfReportRepository(FileAnalysisDbContext db, IFileStoringApi fileStoringApi)
    : IAnalyzeRepository, IGetReportRepository, IListReportsRepository
{
    public async Task<(string FileName, byte[] Content)> DownloadAsync(Guid fileId, CancellationToken ct)
    {
        using var response = await fileStoringApi.DownloadAsync(fileId);
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException("store returned " + (int)response.StatusCode);

        var bytes = await response.Content.ReadAsByteArrayAsync(ct);
        var name = response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName
            ?? "file.bin";
        return (name.Trim('"'), bytes);
    }

    public void Save(BuildReport report)
    {
        db.Reports.Add(report.ToDto());
        db.SaveChanges();
    }

    public BuildReport? Get(Guid id)
    {
        var dto = db.Reports.AsNoTracking().SingleOrDefault(x => x.Id == id);
        return dto?.ToEntity();
    }

    public IReadOnlyList<BuildReport> ByAssignment(string assignmentId)
    {
        return db.Reports.AsNoTracking()
            .Where(x => x.AssignmentId == assignmentId)
            .OrderByDescending(x => x.CreatedAt)
            .AsEnumerable()
            .Select(x => x.ToEntity())
            .ToList();
    }
}
