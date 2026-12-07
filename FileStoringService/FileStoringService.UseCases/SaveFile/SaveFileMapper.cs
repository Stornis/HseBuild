using FileStoringService.Entities.Models;
using Riok.Mapperly.Abstractions;

namespace FileStoringService.UseCases.SaveFile;

[Mapper]
internal static partial class SaveFileMapper
{
    public static partial SaveFileResponse ToDto(this StoredFile file);
}
