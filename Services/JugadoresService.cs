using LigaDeJugadoresAPI.Data;
using LigaDeJugadoresAPI.DTOs.Jugadores;
using LigaDeJugadoresAPI.Interfaces;
using LigaDeJugadoresAPI.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using LigaDeJugadoresAPI.Enums;

namespace LigaDeJugadoresAPI.Services;

public class JugadoresService : IJugadoresService
{
    private readonly LigaDbContext _context;
    private readonly IWebHostEnvironment _environment;
    public JugadoresService(LigaDbContext context,  IWebHostEnvironment environment)
    {
        _context = context;
         _environment = environment;
    }

    public async Task<List<JugadorDto>> ObtenerTodosAsync()
    {
        var jugadores = await _context.Jugadors
            .AsNoTracking()
            .Include(j => j.IdCategoriaNavigation)
            .OrderBy(j => j.Apellido)
            .ThenBy(j => j.Nombre)
            .ToListAsync();

        return jugadores.Select(MapearDto).ToList();
    }

    public async Task<JugadorDto?> ObtenerPorIdAsync(int id)
    {
        var jugador = await _context.Jugadors
            .AsNoTracking()
            .Include(j => j.IdCategoriaNavigation)
            .FirstOrDefaultAsync(j => j.Id == id);

        return jugador == null ? null : MapearDto(jugador);
    }

    public async Task<List<JugadorDto>> ObtenerPorDniAsync(string dni)
    {
        var jugadores = await _context.Jugadors
            .AsNoTracking()
            .Include(j => j.IdCategoriaNavigation)
            .Where(j => j.Dni == dni)
            .ToListAsync();


        return jugadores.Select(MapearDto).ToList();
    }

    public async Task<List<JugadorDto>> ObtenerPorClubAsync(int idClub)
    {
        var jugadores = await _context.Jugadors
            .AsNoTracking()
            .Include(j => j.IdCategoriaNavigation)
            .Where(j => j.IdClub == idClub)
            .ToListAsync();

        return jugadores.Select(MapearDto).ToList();
    }

    public async Task<List<JugadorDto>> ObtenerPorCategoriaAsync(int idCategoria)
    {
        var jugadores = await _context.Jugadors
            .AsNoTracking()
            .Include(j => j.IdCategoriaNavigation)
            .Where(j => j.IdCategoria == idCategoria)
            .ToListAsync();
        return jugadores.Select(MapearDto).ToList();
    }

    public async Task<JugadorDto> CrearAsync(CrearJugadorDto dto)
    {
        await ValidarDatosAsync(
            dto.Nombre,
            dto.Apellido,
            dto.FechaNac,
            dto.Dni,
            dto.IdClub,
            dto.IdCategoria
        );

        var jugador = new Jugador
        {
            Nombre = dto.Nombre.Trim(),
            Apellido = dto.Apellido.Trim(),
            FechaNac = dto.FechaNac,
            Dni = string.IsNullOrWhiteSpace(dto.Dni)
                ? null
                : dto.Dni.Trim(),
            IdClub = dto.IdClub,
            IdCategoria = dto.IdCategoria,
            DispPase = "No",
            Estado = "Activo",
            ImagenPerfil = null
        };

        _context.Jugadors.Add(jugador);
        await _context.SaveChangesAsync();

        return MapearDto(jugador);
    }

    public async Task<JugadorDto?> ActualizarAsync(
        int id,
        ActualizarJugadorDto dto)
    {
        var jugador = await _context.Jugadors
            .FirstOrDefaultAsync(j => j.Id == id);

        if (jugador == null)
            return null;

        await ValidarDatosAsync(
            dto.Nombre,
            dto.Apellido,
            dto.FechaNac,
            dto.Dni,
            dto.IdClub,
            dto.IdCategoria,
            id
        );

        jugador.Nombre = dto.Nombre.Trim();
        jugador.Apellido = dto.Apellido.Trim();
        jugador.FechaNac = dto.FechaNac;
        jugador.Dni = string.IsNullOrWhiteSpace(dto.Dni)
            ? null
            : dto.Dni.Trim();
        jugador.IdClub = dto.IdClub;
        jugador.IdCategoria = dto.IdCategoria;

        await _context.SaveChangesAsync();

        return MapearDto(jugador);
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var jugador = await _context.Jugadors.FindAsync(id);

        if (jugador == null)
            return false;

        _context.Jugadors.Remove(jugador);
        await _context.SaveChangesAsync();

        return true;
    }

    private async Task ValidarDatosAsync(
        string nombre,
        string apellido,
        DateOnly fechaNac,
        string? dni,
        int idClub,
        int idCategoria,
        int? idJugadorActual = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(apellido))
            throw new ArgumentException("El apellido es obligatorio.");

        if (fechaNac == default ||
            fechaNac > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException(
                "La fecha de nacimiento no es válida.");

        if (!string.IsNullOrWhiteSpace(dni))
        {
            var dniNormalizado = dni.Trim();

            var existeDni = await _context.Jugadors
                .AnyAsync(j =>
                    j.Dni == dniNormalizado &&
                    (!idJugadorActual.HasValue ||
                     j.Id != idJugadorActual.Value));

            if (existeDni)
                throw new InvalidOperationException(
                    "Ya existe un jugador registrado con ese DNI.");
        }

        var existeClub = await _context.Clubfutbols
            .AnyAsync(c => c.Id == idClub);

        if (!existeClub)
            throw new ArgumentException("El club seleccionado no existe.");

        var categoria = await _context.Categoria
            .FirstOrDefaultAsync(c => c.Id == idCategoria);

        if (categoria == null)
            throw new ArgumentException(
                "La categoría seleccionada no existe.");

        var hoy = DateOnly.FromDateTime(DateTime.Today);

        int edad = hoy.Year - fechaNac.Year;

        if (fechaNac > hoy.AddYears(-edad))
            edad--;

        if (edad < categoria.EdadMin ||
            edad > categoria.EdadMax)
        {
            throw new ArgumentException(
                $"La edad del jugador ({edad} años) " +
                $"no corresponde a la categoría {categoria.Nombre}. " +
                $"Rango permitido: {categoria.EdadMin} a {categoria.EdadMax} años.");
        }
    }

   
private static JugadorDto MapearDto(Jugador jugador)
{
    return new JugadorDto
    {
        Id = jugador.Id,
        Nombre = jugador.Nombre,
        Apellido = jugador.Apellido,
        FechaNac = jugador.FechaNac,
        Dni = jugador.Dni,
        DispPase = jugador.DispPase,

        // Calculamos el estado según la edad y categoría
        Estado = jugador.IdCategoriaNavigation != null
            ? ObtenerEstadoVigente(
                jugador,
                jugador.IdCategoriaNavigation.EdadMax)
            : jugador.Estado,

        IdClub = jugador.IdClub,
        IdCategoria = jugador.IdCategoria,
        ImagenPerfil = jugador.ImagenPerfil
    };
}


public async Task<JugadorDto?> SubirImagenPerfilAsync(
    int id,
    IFormFile archivo)
{
    // 1. Buscar el jugador
    var jugador = await _context.Jugadors.FindAsync(id);

    if (jugador == null)
        return null;

    // 2. Validar el archivo
    if (archivo == null || archivo.Length == 0)
        throw new ArgumentException("Debe seleccionar una imagen.");

    const long tamañoMaximo = 2 * 1024 * 1024; // 2 MB

    if (archivo.Length > tamañoMaximo)
        throw new ArgumentException("La imagen no puede superar los 2 MB.");

    var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();

    if (extension != ".png" &&
        extension != ".jpg" &&
        extension != ".jpeg")
    {
        throw new ArgumentException(
            "Solo se permiten imágenes PNG o JPG.");
    }

    // 3. Validar la firma del archivo
    byte[] encabezado = new byte[8];

    using (var stream = archivo.OpenReadStream())
    {
        var leidos = await stream.ReadAsync(encabezado.AsMemory());

        if (leidos < 8)
            throw new ArgumentException(
                "El archivo no es una imagen válida.");
    }

    bool esPng = encabezado.SequenceEqual(
        new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });

    bool esJpeg = encabezado[0] == 0xFF &&
                  encabezado[1] == 0xD8 &&
                  encabezado[2] == 0xFF;

    if ((extension == ".png" && !esPng) ||
        ((extension == ".jpg" || extension == ".jpeg") && !esJpeg))
    {
        throw new ArgumentException(
            "El contenido no coincide con el formato de imagen.");
    }

    // 4. Preparar carpeta de destino
    var carpeta = Path.Combine(
        _environment.WebRootPath,
        "Uploads",
        "Jugadores");

    Directory.CreateDirectory(carpeta);

    // 5. Generar nombre único
    var nombreArchivo = $"{Guid.NewGuid():N}{extension}";

    var rutaFisica = Path.Combine(carpeta, nombreArchivo);

    var rutaRelativa = $"/Uploads/Jugadores/{nombreArchivo}";

    // 6. Guardar imagen
    using (var stream = new FileStream(
        rutaFisica, FileMode.CreateNew))
    {
        await archivo.CopyToAsync(stream);
    }

    // 7. Actualizar jugador en MySQL
    var imagenAnterior = jugador.ImagenPerfil;

    jugador.ImagenPerfil = rutaRelativa;

    try
    {
        await _context.SaveChangesAsync();
    }
    catch
    {
        // Si falla MySQL, eliminar la imagen nueva
        File.Delete(rutaFisica);
        throw;
    }

    // 8. Eliminar imagen anterior
    if (!string.IsNullOrWhiteSpace(imagenAnterior) &&
        imagenAnterior.StartsWith(
            "/Uploads/Jugadores/",
            StringComparison.OrdinalIgnoreCase))
    {
        var nombreAnterior = Path.GetFileName(imagenAnterior);

        var rutaAnterior = Path.Combine(
            carpeta,
            nombreAnterior);

        if (File.Exists(rutaAnterior) &&
            rutaAnterior != rutaFisica)
        {
            try
            {
                File.Delete(rutaAnterior);
            }
            catch (IOException)
            {
                // Podrá limpiarse posteriormente
            }
            catch (UnauthorizedAccessException)
            {
                // Podrá limpiarse posteriormente
            }
        }
    }

    // 9. Devolver jugador actualizado
    return MapearDto(jugador);
}

public async Task<ResultadoCambioPase> ActualizarDispPaseAsync(
    int idJugador,
    int idUsuario,
    string? dispPase)
{
    // Validar el valor recibido
    var valor = dispPase?.Trim();

    bool esSi = string.Equals(
        valor, "Sí", StringComparison.OrdinalIgnoreCase)
        || string.Equals(
            valor, "Si", StringComparison.OrdinalIgnoreCase);

    bool esNo = string.Equals(
        valor, "No", StringComparison.OrdinalIgnoreCase);

    if (!esSi && !esNo)
        return ResultadoCambioPase.ValorInvalido;

    // Buscar el jugador
    var jugador = await _context.Set<Jugador>()
        .FirstOrDefaultAsync(j => j.Id == idJugador);

    if (jugador == null)
        return ResultadoCambioPase.NoEncontrado;

    // Verificar que el usuario sea Presidente del club
    bool autorizado = await _context.Set<Comisiondirectiva>()
        .AnyAsync(c =>
            c.IdUsuario == idUsuario &&
            c.IdClub == jugador.IdClub &&
            (c.Puesto == "Presidente" || c.Puesto == "Secretario") &&
            c.IdUsuarioNavigation != null &&
            c.IdUsuarioNavigation.Activo &&
            c.IdUsuarioNavigation.Rol == "Presidente");

    if (!autorizado)
        return ResultadoCambioPase.NoAutorizado;

    // Actualizar únicamente la disponibilidad de pase
    jugador.DispPase = esSi ? "Sí" : "No";

    await _context.SaveChangesAsync();
    return ResultadoCambioPase.Actualizado;
}


private static string ObtenerEstadoVigente(
    Jugador jugador,
    int edadMaxima)
{
    // Respetar los estados que requieren revisión manual.
    if (jugador.Estado != "Activo")
        return jugador.Estado;

    var hoy = DateOnly.FromDateTime(DateTime.Today);

    // Calcular edad cumplida.
    int edad = hoy.Year - jugador.FechaNac.Year;

    if (hoy < jugador.FechaNac.AddYears(edad))
        edad--;

    // Si superó la edad máxima, queda pendiente.
    if (edad > edadMaxima)
        return "Pendiente de revisión";

    return "Activo";
}

}