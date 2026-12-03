
using System.ComponentModel.DataAnnotations;

namespace LigaDeJugadoresAPI.DTOs.ComisionDirectiva;

public class ActualizarComisionDirectivaDto
{
    [Required]
    [StringLength(50)]
    public string Puesto { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Apellido { get; set; } = string.Empty;

    [StringLength(20)]
    public string? Telefono { get; set; }

    [StringLength(20)]
    public string? Dni { get; set; }

    [Range(1, int.MaxValue)]
    public int IdClub { get; set; }

    public int? IdUsuario { get; set; }
}
