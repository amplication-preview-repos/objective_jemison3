using MiApp.APIs.Dtos;
using MiApp.Infrastructure.Models;

namespace MiApp.APIs.Extensions;

public static class UsuariosExtensions
{
    public static Usuario ToDto(this UsuarioDbModel model)
    {
        return new Usuario
        {
            CreatedAt = model.CreatedAt,
            Id = model.Id,
            UpdatedAt = model.UpdatedAt,
        };
    }

    public static UsuarioDbModel ToModel(
        this UsuarioUpdateInput updateDto,
        UsuarioWhereUniqueInput uniqueId
    )
    {
        var usuario = new UsuarioDbModel { Id = uniqueId.Id };

        if (updateDto.CreatedAt != null)
        {
            usuario.CreatedAt = updateDto.CreatedAt.Value;
        }
        if (updateDto.UpdatedAt != null)
        {
            usuario.UpdatedAt = updateDto.UpdatedAt.Value;
        }

        return usuario;
    }
}
