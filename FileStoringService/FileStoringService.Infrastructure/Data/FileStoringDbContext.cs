using FileStoringService.Infrastructure.Data.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FileStoringService.Infrastructure.Data;

internal sealed class FileStoringDbContext(DbContextOptions<FileStoringDbContext> options) : DbContext(options)
{
    public DbSet<StoredFileDto> Files => Set<StoredFileDto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StoredFileDto>(b =>
        {
            b.HasKey(x => x.Id);
            b.ToTable("files");
            b.Property(x => x.StudentName).IsRequired();
            b.Property(x => x.AssignmentId).IsRequired();
            b.Property(x => x.OriginalName).IsRequired();
        });
    }
}
