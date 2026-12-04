using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace LigaDeJugadoresAPI.DTOs.Jugadores;

public class SubirImagenPerfilDto
{
    [Required(ErrorMessage = "La imagen es obligatoria.")]
    public IFormFile Archivo { get; set; } = null!;
}