
namespace LigaDeJugadoresAPI.DTOs.ComisionDirectiva;

public class ComisionDirectivaDto
{
    public int Id { get; set; }
    public string Puesto { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Dni { get; set; }
    public int IdClub { get; set; }
    public int? IdUsuario { get; set; }
}
