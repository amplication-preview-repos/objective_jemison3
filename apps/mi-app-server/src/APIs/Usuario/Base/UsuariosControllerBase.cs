using MiApp.APIs;
using MiApp.APIs.Common;
using MiApp.APIs.Dtos;
using MiApp.APIs.Errors;
using Microsoft.AspNetCore.Mvc;

namespace MiApp.APIs;

[Route("api/[controller]")]
[ApiController()]
public abstract class UsuariosControllerBase : ControllerBase
{
    protected readonly IUsuariosService _service;

    public UsuariosControllerBase(IUsuariosService service)
    {
        _service = service;
    }

    /// <summary>
    /// Create one usuario
    /// </summary>
    [HttpPost()]
    public async Task<ActionResult<Usuario>> CreateUsuario(UsuarioCreateInput input)
    {
        var usuario = await _service.CreateUsuario(input);

        return CreatedAtAction(nameof(Usuario), new { id = usuario.Id }, usuario);
    }

    /// <summary>
    /// Delete one usuario
    /// </summary>
    [HttpDelete("{Id}")]
    public async Task<ActionResult> DeleteUsuario([FromRoute()] UsuarioWhereUniqueInput uniqueId)
    {
        try
        {
            await _service.DeleteUsuario(uniqueId);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }

        return NoContent();
    }

    /// <summary>
    /// Find many usuarios
    /// </summary>
    [HttpGet()]
    public async Task<ActionResult<List<Usuario>>> Usuarios(
        [FromQuery()] UsuarioFindManyArgs filter
    )
    {
        return Ok(await _service.Usuarios(filter));
    }

    /// <summary>
    /// Meta data about usuario records
    /// </summary>
    [HttpPost("meta")]
    public async Task<ActionResult<MetadataDto>> UsuariosMeta(
        [FromQuery()] UsuarioFindManyArgs filter
    )
    {
        return Ok(await _service.UsuariosMeta(filter));
    }

    /// <summary>
    /// Get one usuario
    /// </summary>
    [HttpGet("{Id}")]
    public async Task<ActionResult<Usuario>> Usuario([FromRoute()] UsuarioWhereUniqueInput uniqueId)
    {
        try
        {
            return await _service.Usuario(uniqueId);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
    }

    /// <summary>
    /// Update one usuario
    /// </summary>
    [HttpPatch("{Id}")]
    public async Task<ActionResult> UpdateUsuario(
        [FromRoute()] UsuarioWhereUniqueInput uniqueId,
        [FromQuery()] UsuarioUpdateInput usuarioUpdateDto
    )
    {
        try
        {
            await _service.UpdateUsuario(uniqueId, usuarioUpdateDto);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }

        return NoContent();
    }
}
