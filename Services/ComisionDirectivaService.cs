
using LigaDeJugadoresAPI.Data;
using LigaDeJugadoresAPI.DTOs.ComisionDirectiva;
using LigaDeJugadoresAPI.Interfaces;
using LigaDeJugadoresAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LigaDeJugadoresAPI.Services;

public class ComisionDirectivaService : IComisionDirectivaService
{
    private readonly LigaDbContext _context;

    public ComisionDirectivaService(LigaDbContext context)
    {
        _context = context;
    }

    public async Task<List<ComisionDirectivaDto>> ObtenerTodosAsync()
    {
        var integrantes = await _context.Set<Comisiondirectiva>()
            .AsNoTracking()
            .OrderBy(c => c.IdClub)
            .ThenBy(c => c.Puesto)
            .ToListAsync();

        return integrantes.Select(MapearDto).ToList();
    }

    public async Task<ComisionDirectivaDto?> ObtenerPorIdAsync(int id)
    {
        var integrante = await _context.Set<Comisiondirectiva>()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return integrante == null ? null : MapearDto(integrante);
    }

    public async Task<List<ComisionDirectivaDto>> ObtenerPorClubAsync(
        int idClub)
    {
        var integrantes = await _context.Set<Comisiondirectiva>()
            .AsNoTracking()
            .Where(c => c.IdClub == idClub)
            .OrderBy(c => c.Puesto)
            .ToListAsync();

        return integrantes.Select(MapearDto).ToList();
    }

    public async Task<ComisionDirectivaDto> CrearAsync(
        CrearComisionDirectivaDto dto)
    {
        await ValidarAsync(
            dto.Puesto, dto.Nombre, dto.Apellido,
            dto.IdClub, dto.IdUsuario);

        var integrante = new Comisiondirectiva
        {
            Puesto = NormalizarPuesto(dto.Puesto),
            Nombre = dto.Nombre.Trim(),
            Apellido = dto.Apellido.Trim(),
            Telefono = dto.Telefono?.Trim(),
            Dni = dto.Dni?.Trim(),
            IdClub = dto.IdClub,
            IdUsuario = dto.IdUsuario
        };

        _context.Set<Comisiondirectiva>().Add(integrante);
        await _context.SaveChangesAsync();

        return MapearDto(integrante);
    }

    public async Task<ComisionDirectivaDto?> ActualizarAsync(
        int id, ActualizarComisionDirectivaDto dto)
    {
        var integrante = await _context.Set<Comisiondirectiva>()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (integrante == null)
            return null;

        await ValidarAsync(
            dto.Puesto, dto.Nombre, dto.Apellido,
            dto.IdClub, dto.IdUsuario, id);

        integrante.Puesto = NormalizarPuesto(dto.Puesto);
        integrante.Nombre = dto.Nombre.Trim();
        integrante.Apellido = dto.Apellido.Trim();
        integrante.Telefono = dto.Telefono?.Trim();
        integrante.Dni = dto.Dni?.Trim();
        integrante.IdClub = dto.IdClub;
        integrante.IdUsuario = dto.IdUsuario;

        await _context.SaveChangesAsync();

        return MapearDto(integrante);
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var integrante = await _context.Set<Comisiondirectiva>()
            .FindAsync(id);

        if (integrante == null)
            return false;

        _context.Set<Comisiondirectiva>().Remove(integrante);
        await _context.SaveChangesAsync();

        return true;
    }

    private async Task ValidarAsync(
        string puesto,
        string nombre,
        string apellido,
        int idClub,
        int? idUsuario,
        int? idActual = null)
    {
        if (string.IsNullOrWhiteSpace(puesto) ||
            string.IsNullOrWhiteSpace(nombre) ||
            string.IsNullOrWhiteSpace(apellido))
        {
            throw new ArgumentException(
                "Puesto, nombre y apellido son obligatorios.");
        }

        var clubExiste = await _context.Set<Clubfutbol>()
            .AnyAsync(c => c.Id == idClub);

        if (!clubExiste)
            throw new ArgumentException("El club no existe.");

        var puestoNormalizado = NormalizarPuesto(puesto);

        bool requiereUsuario =
            puestoNormalizado == "Presidente" ||
            puestoNormalizado == "Secretario";

        if (requiereUsuario)
        {
            var puestoOcupado = await _context.Set<Comisiondirectiva>()
                .AnyAsync(c =>
                    c.IdClub == idClub &&
                    c.Puesto.ToLower() == puestoNormalizado.ToLower() &&
                    (!idActual.HasValue || c.Id != idActual.Value));

            if (puestoOcupado)
                throw new InvalidOperationException(
                    $"El club ya tiene un {puestoNormalizado}.");

            if (!idUsuario.HasValue)
                throw new ArgumentException(
                    $"El {puestoNormalizado} debe tener una cuenta de usuario.");
        }
        else if (idUsuario.HasValue)
        {
            throw new ArgumentException(
                "Solo Presidente y Secretario pueden asociarse a una cuenta.");
        }

        if (idUsuario.HasValue)
        {
            var usuario = await _context.Set<Usuario>()
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == idUsuario.Value);

            if (usuario == null)
                throw new ArgumentException("El usuario no existe.");

            if (!usuario.Activo)
                throw new ArgumentException("El usuario está inactivo.");

            if (!string.Equals(
                usuario.Rol, puestoNormalizado,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    $"El usuario debe tener el rol {puestoNormalizado}.");
            }

            var usuarioAsignado = await _context.Set<Comisiondirectiva>()
                .AnyAsync(c =>
                    c.IdUsuario == idUsuario.Value &&
                    (!idActual.HasValue || c.Id != idActual.Value));

            if (usuarioAsignado)
                throw new InvalidOperationException(
                    "El usuario ya pertenece a otra comisión directiva.");
        }
    }

    private static string NormalizarPuesto(string puesto)
    {
        var valor = puesto.Trim();

        if (valor.Equals("Presidente", StringComparison.OrdinalIgnoreCase))
            return "Presidente";

        if (valor.Equals("Secretario", StringComparison.OrdinalIgnoreCase))
            return "Secretario";

        return valor;
    }

    private static ComisionDirectivaDto MapearDto(
        Comisiondirectiva integrante)
    {
        return new ComisionDirectivaDto
        {
            Id = integrante.Id,
            Puesto = integrante.Puesto,
            Nombre = integrante.Nombre,
            Apellido = integrante.Apellido,
            Telefono = integrante.Telefono,
            Dni = integrante.Dni,
            IdClub = integrante.IdClub,
            IdUsuario = integrante.IdUsuario
        };
    }
}
