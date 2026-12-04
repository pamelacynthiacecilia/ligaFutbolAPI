using LigaDeJugadoresAPI.DTOs.Jugadores;
using Microsoft.AspNetCore.Http;
using LigaDeJugadoresAPI.Enums;
namespace LigaDeJugadoresAPI.Interfaces;

public interface IJugadoresService
{
    Task<List<JugadorDto>> ObtenerTodosAsync();
    Task<JugadorDto?> ObtenerPorIdAsync(int id);
    Task<List<JugadorDto>> ObtenerPorDniAsync(string dni);
    Task<List<JugadorDto>> ObtenerPorClubAsync(int idClub);
    Task<List<JugadorDto>> ObtenerPorCategoriaAsync(int idCategoria);

    Task<JugadorDto> CrearAsync(CrearJugadorDto dto);
    Task<JugadorDto?> ActualizarAsync(int id, ActualizarJugadorDto dto);
    Task<bool> EliminarAsync(int id);
    Task<JugadorDto?> SubirImagenPerfilAsync(int id, IFormFile archivo);
    Task<ResultadoCambioPase> ActualizarDispPaseAsync(
    int idJugador,
    int idUsuario,
    string? dispPase);
   
}