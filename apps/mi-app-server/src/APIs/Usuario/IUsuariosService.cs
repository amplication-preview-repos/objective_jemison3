using MiApp.APIs.Common;
using MiApp.APIs.Dtos;

namespace MiApp.APIs;

public interface IUsuariosService
{
    /// <summary>
    /// Create one usuario
    /// </summary>
    public Task<Usuario> CreateUsuario(UsuarioCreateInput usuario);

    /// <summary>
    /// Delete one usuario
    /// </summary>
    public Task DeleteUsuario(UsuarioWhereUniqueInput uniqueId);

    /// <summary>
    /// Find many usuarios
    /// </summary>
    public Task<List<Usuario>> Usuarios(UsuarioFindManyArgs findManyArgs);

    /// <summary>
    /// Meta data about usuario records
    /// </summary>
    public Task<MetadataDto> UsuariosMeta(UsuarioFindManyArgs findManyArgs);

    /// <summary>
    /// Get one usuario
    /// </summary>
    public Task<Usuario> Usuario(UsuarioWhereUniqueInput uniqueId);

    /// <summary>
    /// Update one usuario
    /// </summary>
    public Task UpdateUsuario(UsuarioWhereUniqueInput uniqueId, UsuarioUpdateInput updateDto);
}
