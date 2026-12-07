using FileAnalysisService.Infrastructure.Data.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysisService.Infrastructure.Data;

internal sealed class FileAnalysisDbContext(DbContextOptions<FileAnalysisDbContext> options) : DbContext(options)
{
    public DbSet<BuildReportDto> Reports => Set<BuildReportDto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BuildReportDto>(b =>
        {
            b.HasKey(x => x.Id);
            b.ToTable("reports");
            b.Property(x => x.StudentName).IsRequired();
            b.Property(x => x.AssignmentId).IsRequired();
            b.Property(x => x.Status).IsRequired();
            b.Property(x => x.Details).IsRequired();
        });
    }
}
