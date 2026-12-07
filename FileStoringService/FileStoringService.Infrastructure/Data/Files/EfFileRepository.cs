using FileStoringService.Entities.Models;
using FileStoringService.UseCases.GetFile;
using FileStoringService.UseCases.GetFileMeta;
using FileStoringService.UseCases.SaveFile;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace FileStoringService.Infrastructure.Data.Files;

internal sealed class EfFileRepository(FileStoringDbContext db, IConfiguration configuration)
    : ISaveFileRepository, IGetFileRepository, IGetFileMetaRepository
{
    private readonly string _dir = configuration["DataDir"] ?? "/data";

    public void Save(StoredFile file, byte[] content)
    {
        Directory.CreateDirectory(_dir);
        File.WriteAllBytes(Path.Combine(_dir, file.Id.ToString()), content);
        db.Files.Add(file.ToDto());
        db.SaveChanges();
    }

    public GetFileResponse? Get(Guid id)
    {
        var meta = Find(id);
        if (meta is null) return null;
        var path = Path.Combine(_dir, id.ToString());
        if (!File.Exists(path)) return null;
        return new GetFileResponse(meta.Id, meta.OriginalName, File.ReadAllBytes(path));
    }

    public StoredFile? GetMeta(Guid id) => Find(id);

    private StoredFile? Find(Guid id)
    {
        var dto = db.Files.AsNoTracking().SingleOrDefault(x => x.Id == id);
        return dto?.ToEntity();
    }
}
