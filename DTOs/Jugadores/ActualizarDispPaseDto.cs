using System.ComponentModel.DataAnnotations;

namespace LigaDeJugadoresAPI.DTOs.Jugadores;

public class ActualizarDispPaseDto
{
    [Required]
    public string DispPase { get; set; } = string.Empty;
}