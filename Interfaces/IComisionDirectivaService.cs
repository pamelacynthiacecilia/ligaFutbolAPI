
using LigaDeJugadoresAPI.DTOs.ComisionDirectiva;

namespace LigaDeJugadoresAPI.Interfaces;

public interface IComisionDirectivaService
{
    Task<List<ComisionDirectivaDto>> ObtenerTodosAsync();
    Task<ComisionDirectivaDto?> ObtenerPorIdAsync(int id);
    Task<List<ComisionDirectivaDto>> ObtenerPorClubAsync(int idClub);
    Task<ComisionDirectivaDto> CrearAsync(CrearComisionDirectivaDto dto);
    Task<ComisionDirectivaDto?> ActualizarAsync(
        int id, ActualizarComisionDirectivaDto dto);
    Task<bool> EliminarAsync(int id);
}
