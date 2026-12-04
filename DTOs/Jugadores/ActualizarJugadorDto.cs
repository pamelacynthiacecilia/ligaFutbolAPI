using System.ComponentModel.DataAnnotations;

namespace LigaDeJugadoresAPI.DTOs.Jugadores;

public class ActualizarJugadorDto
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(100)]
    public string Apellido { get; set; } = string.Empty;

    public DateOnly FechaNac { get; set; }

    [StringLength(20)]
    public string? Dni { get; set; }

    [Range(1, int.MaxValue)]
    public int IdClub { get; set; }

    [Range(1, int.MaxValue)]
    public int IdCategoria { get; set; }
}