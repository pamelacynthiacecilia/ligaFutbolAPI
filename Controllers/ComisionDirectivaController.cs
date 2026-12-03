
using LigaDeJugadoresAPI.DTOs.ComisionDirectiva;
using LigaDeJugadoresAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LigaDeJugadoresAPI.Controllers;

[ApiController]
[Authorize]
[Route("api/comisionDirectiva")]
public class ComisionDirectivaController : ControllerBase
{
    private readonly IComisionDirectivaService _service;

    public ComisionDirectivaController(
        IComisionDirectivaService service)
    {
        _service = service;
    }

    [HttpGet("obtenerTodos")]
    public async Task<ActionResult<List<ComisionDirectivaDto>>>
        ObtenerTodos()
    {
        return Ok(await _service.ObtenerTodosAsync());
    }

    [HttpGet("obtener/{id:int}")]
    public async Task<ActionResult<ComisionDirectivaDto>>
        ObtenerPorId(int id)
    {
        var integrante = await _service.ObtenerPorIdAsync(id);

        return integrante == null
            ? NotFound("El integrante no existe.")
            : Ok(integrante);
    }

    [HttpGet("club/{idClub:int}")]
    public async Task<ActionResult<List<ComisionDirectivaDto>>>
        ObtenerPorClub(int idClub)
    {
        return Ok(await _service.ObtenerPorClubAsync(idClub));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("crear")]
    public async Task<ActionResult<ComisionDirectivaDto>>
        Crear([FromBody] CrearComisionDirectivaDto dto)
    {
        try
        {
            var integrante = await _service.CrearAsync(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = integrante.Id },
                integrante);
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
    public async Task<ActionResult<ComisionDirectivaDto>>
        Actualizar(
            int id,
            [FromBody] ActualizarComisionDirectivaDto dto)
    {
        try
        {
            var integrante = await _service.ActualizarAsync(id, dto);

            return integrante == null
                ? NotFound("El integrante no existe.")
                : Ok(integrante);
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
        var eliminado = await _service.EliminarAsync(id);

        return eliminado
            ? NoContent()
            : NotFound("El integrante no existe.");
    }
}
