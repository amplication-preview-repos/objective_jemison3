using MiApp.APIs;
using MiApp.APIs.Common;
using MiApp.APIs.Dtos;
using MiApp.APIs.Errors;
using MiApp.APIs.Extensions;
using MiApp.Infrastructure;
using MiApp.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace MiApp.APIs;

public abstract class UsuariosServiceBase : IUsuariosService
{
    protected readonly MiAppDbContext _context;

    public UsuariosServiceBase(MiAppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Create one usuario
    /// </summary>
    public async Task<Usuario> CreateUsuario(UsuarioCreateInput createDto)
    {
        var usuario = new UsuarioDbModel
        {
            CreatedAt = createDto.CreatedAt,
            UpdatedAt = createDto.UpdatedAt
        };

        if (createDto.Id != null)
        {
            usuario.Id = createDto.Id;
        }

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        var result = await _context.FindAsync<UsuarioDbModel>(usuario.Id);

        if (result == null)
        {
            throw new NotFoundException();
        }

        return result.ToDto();
    }

    /// <summary>
    /// Delete one usuario
    /// </summary>
    public async Task DeleteUsuario(UsuarioWhereUniqueInput uniqueId)
    {
        var usuario = await _context.Usuarios.FindAsync(uniqueId.Id);
        if (usuario == null)
        {
            throw new NotFoundException();
        }

        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Find many usuarios
    /// </summary>
    public async Task<List<Usuario>> Usuarios(UsuarioFindManyArgs findManyArgs)
    {
        var usuarios = await _context
            .Usuarios.ApplyWhere(findManyArgs.Where)
            .ApplySkip(findManyArgs.Skip)
            .ApplyTake(findManyArgs.Take)
            .ApplyOrderBy(findManyArgs.SortBy)
            .ToListAsync();
        return usuarios.ConvertAll(usuario => usuario.ToDto());
    }

    /// <summary>
    /// Meta data about usuario records
    /// </summary>
    public async Task<MetadataDto> UsuariosMeta(UsuarioFindManyArgs findManyArgs)
    {
        var count = await _context.Usuarios.ApplyWhere(findManyArgs.Where).CountAsync();

        return new MetadataDto { Count = count };
    }

    /// <summary>
    /// Get one usuario
    /// </summary>
    public async Task<Usuario> Usuario(UsuarioWhereUniqueInput uniqueId)
    {
        var usuarios = await this.Usuarios(
            new UsuarioFindManyArgs { Where = new UsuarioWhereInput { Id = uniqueId.Id } }
        );
        var usuario = usuarios.FirstOrDefault();
        if (usuario == null)
        {
            throw new NotFoundException();
        }

        return usuario;
    }

    /// <summary>
    /// Update one usuario
    /// </summary>
    public async Task UpdateUsuario(UsuarioWhereUniqueInput uniqueId, UsuarioUpdateInput updateDto)
    {
        var usuario = updateDto.ToModel(uniqueId);

        _context.Entry(usuario).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Usuarios.Any(e => e.Id == usuario.Id))
            {
                throw new NotFoundException();
            }
            else
            {
                throw;
            }
        }
    }
}
