
using LigaDeJugadoresAPI.DTOs.Jugadores;
using LigaDeJugadoresAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LigaDeJugadoresAPI.Enums;
using System.Security.Claims;

namespace LigaDeJugadoresAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/jugadores")]
public class JugadoresController : ControllerBase
{
    private readonly IJugadoresService _jugadoresService;

    public JugadoresController(IJugadoresService jugadoresService)
    {
        _jugadoresService = jugadoresService;
    }

    [HttpGet("obtenerTodos")]
    public async Task<ActionResult<List<JugadorDto>>> ObtenerTodos()
    {
        return Ok(await _jugadoresService.ObtenerTodosAsync());
    }

    [HttpGet("obtener/{id:int}")]
    public async Task<ActionResult<JugadorDto>> ObtenerPorId(int id)
    {
        var jugador = await _jugadoresService.ObtenerPorIdAsync(id);

        if (jugador == null)
            return NotFound("El jugador no existe.");

        return Ok(jugador);
    }

    [HttpGet("dni/{dni}")]
    public async Task<ActionResult<List<JugadorDto>>> ObtenerPorDni(string dni)
    {
        return Ok(await _jugadoresService.ObtenerPorDniAsync(dni));
    }

    [HttpGet("club/{idClub:int}")]
    public async Task<ActionResult<List<JugadorDto>>> ObtenerPorClub(int idClub)
    {
        return Ok(await _jugadoresService.ObtenerPorClubAsync(idClub));
    }

    [HttpGet("categoria/{idCategoria:int}")]
    public async Task<ActionResult<List<JugadorDto>>> ObtenerPorCategoria(int idCategoria)
    {
        return Ok(await _jugadoresService.ObtenerPorCategoriaAsync(idCategoria));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("crear")]
    public async Task<ActionResult<JugadorDto>> Crear(
        [FromBody] CrearJugadorDto dto)
    {
        try
        {
            var jugador = await _jugadoresService.CrearAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = jugador.Id },
                jugador);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("actualizar/{id:int}")]
    public async Task<ActionResult<JugadorDto>> Actualizar(
        int id,
        [FromBody] ActualizarJugadorDto dto)
    {
        try
        {
            var jugador = await _jugadoresService.ActualizarAsync(id, dto);

            if (jugador == null)
                return NotFound("El jugador no existe.");

            return Ok(jugador);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("eliminar/{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await _jugadoresService.EliminarAsync(id);

        if (!eliminado)
            return NotFound("El jugador no existe.");

        return NoContent();
    }

    
[Authorize(Roles = "Admin")]
[HttpPost("{id:int}/imagenPerfil")]
[Consumes("multipart/form-data")]
public async Task<ActionResult<JugadorDto>> SubirImagenPerfil(
    int id,
    [FromForm] SubirImagenPerfilDto dto)
{
    try
    {
        var jugador = await _jugadoresService.SubirImagenPerfilAsync(
            id, dto.Archivo);

        if (jugador == null)
            return NotFound("El jugador no existe.");

        return Ok(jugador);
    }
    catch (ArgumentException ex)
    {
        return BadRequest(ex.Message);
    }
}

[HttpPut("actualizarDispPase/{id:int}")]
[Authorize(Roles = "Presidente,Secretario")]
public async Task<IActionResult> ActualizarDispPase(
    int id,
    [FromBody] ActualizarDispPaseDto dto)
{
    // Obtener ID del usuario autenticado
   var idTexto = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    if (!int.TryParse(idTexto, out int idUsuario))
        return Unauthorized(
            new { mensaje = "Token sin identificador válido." });

    var resultado = await _jugadoresService
        .ActualizarDispPaseAsync(
            id,
            idUsuario,
            dto.DispPase);

    return resultado switch
    {
        ResultadoCambioPase.Actualizado =>
            Ok(new
            {
                mensaje = "Disponibilidad de pase actualizada."
            }),

        ResultadoCambioPase.NoEncontrado =>
            NotFound(new
            {
                mensaje = "Jugador no encontrado."
            }),

        ResultadoCambioPase.NoAutorizado =>
            StatusCode(403, new
            {
                mensaje = "No tiene permiso para modificar este jugador."
            }),

        ResultadoCambioPase.ValorInvalido =>
            BadRequest(new
            {
                mensaje = "La disponibilidad debe ser Sí o No."
            }),

        _ => StatusCode(500)
    };
}

}


