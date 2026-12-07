using FileStoringService.Entities.Models;
using FileStoringService.Infrastructure.Data.Dtos;
using Riok.Mapperly.Abstractions;

namespace FileStoringService.Infrastructure.Data;

[Mapper]
internal static partial class DataMapper
{
    public static partial StoredFileDto ToDto(this StoredFile entity);
    public static partial StoredFile ToEntity(this StoredFileDto dto);
}
