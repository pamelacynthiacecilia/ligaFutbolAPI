namespace LigaDeJugadoresAPI.DTOs.Jugadores;

public class JugadorDto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Apellido { get; set; } = string.Empty;

    public DateOnly FechaNac { get; set; }

    public string? Dni { get; set; }

    public string DispPase { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;

    public int IdClub { get; set; }

    public int IdCategoria { get; set; }

    public string? ImagenPerfil { get; set; }
}