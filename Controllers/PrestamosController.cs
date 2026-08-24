using LabControl.Api.Data;
using LabControl.Api.DTOs;
using LabControl.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabControl.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrestamosController : ControllerBase
    {
        private readonly LabControlContext _context;
        public PrestamosController(LabControlContext context) => _context = context;

        // GET api/Prestamos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrestamoDto>>> Get()
        {
            var lista = await _context.Prestamos
                .Include(p => p.Equipo)
                .Include(p => p.Responsable)
                .Select(p => MapToDto(p))
                .ToListAsync();

            return Ok(lista);
        }

        // GET api/Prestamos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PrestamoDto>> Get(int id)
        {
            var p = await _context.Prestamos
                .Include(p => p.Equipo)
                .Include(p => p.Responsable)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (p == null) return NotFound(new { mensaje = "Préstamo no encontrado." });
            return Ok(MapToDto(p));
        }

        // POST api/Prestamos -> registrar préstamo
        [HttpPost]
        public async Task<ActionResult<PrestamoDto>> Post(PrestamoCreateDto dto)
        {
            if (dto.IdEquipo <= 0) return BadRequest(new { mensaje = "Debe seleccionar un equipo." });
            if (dto.IdResponsable <= 0) return BadRequest(new { mensaje = "Debe seleccionar un responsable." });
            if (dto.FechaEsperadaDevolucion == default || dto.FechaEsperadaDevolucion < DateTime.Now.Date)
                return BadRequest(new { mensaje = "La fecha esperada de devolución no es válida." });
            if (string.IsNullOrWhiteSpace(dto.UsuarioRegistra))
                return BadRequest(new { mensaje = "Falta el usuario que registra el préstamo." });

            var equipo = await _context.Equipos.FindAsync(dto.IdEquipo);
            if (equipo == null) return BadRequest(new { mensaje = "El equipo no existe." });

            var equipoPrestado = await _context.Prestamos.AnyAsync(p => p.IdEquipo == dto.IdEquipo && !p.Devuelto);
            if (equipoPrestado) return BadRequest(new { mensaje = "El equipo ya se encuentra prestado." });

            var responsable = await _context.Responsables.FindAsync(dto.IdResponsable);
            if (responsable == null || !responsable.Activo)
                return BadRequest(new { mensaje = "El responsable no existe o no está activo." });

            var estadoPrestado = await _context.EstadosEquipo.FirstOrDefaultAsync(e => e.Nombre == "Prestado");

            var prestamo = new Prestamo
            {
                IdEquipo = dto.IdEquipo,
                IdResponsable = dto.IdResponsable,
                FechaPrestamo = DateTime.Now,
                FechaEsperadaDevolucion = dto.FechaEsperadaDevolucion,
                Observaciones = dto.Observaciones,
                UsuarioRegistra = dto.UsuarioRegistra,
                Devuelto = false
            };

            _context.Prestamos.Add(prestamo);

            if (estadoPrestado != null)
            {
                equipo.IdEstadoEquipo = estadoPrestado.Id;
            }

            await _context.SaveChangesAsync();

            await _context.Entry(prestamo).Reference(p => p.Equipo).LoadAsync();
            await _context.Entry(prestamo).Reference(p => p.Responsable).LoadAsync();

            return CreatedAtAction(nameof(Get), new { id = prestamo.Id }, MapToDto(prestamo));
        }

        // PUT api/Prestamos/5/devolver
        [HttpPut("{id}/devolver")]
        public async Task<IActionResult> Devolver(int id, PrestamoDevolverDto dto)
        {
            var prestamo = await _context.Prestamos.Include(p => p.Equipo).FirstOrDefaultAsync(p => p.Id == id);
            if (prestamo == null) return NotFound(new { mensaje = "Préstamo no encontrado." });

            if (prestamo.Devuelto) return BadRequest(new { mensaje = "Este préstamo ya fue devuelto." });
            if (dto.FechaRealDevolucion == default) return BadRequest(new { mensaje = "La fecha real de devolución no es válida." });

            prestamo.FechaRealDevolucion = dto.FechaRealDevolucion;
            prestamo.Observaciones = dto.Observaciones ?? prestamo.Observaciones;
            prestamo.UsuarioRecibe = dto.UsuarioRecibe;
            prestamo.Devuelto = true;

            var estadoDisponible = await _context.EstadosEquipo.FirstOrDefaultAsync(e => e.Nombre == "Disponible");
            if (estadoDisponible != null && prestamo.Equipo != null)
            {
                prestamo.Equipo.IdEstadoEquipo = estadoDisponible.Id;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static PrestamoDto MapToDto(Prestamo p) => new()
        {
            Id = p.Id,
            IdEquipo = p.IdEquipo,
            NombreEquipo = p.Equipo?.NombreEquipo,
            CodigoEquipo = p.Equipo?.Codigo,
            IdResponsable = p.IdResponsable,
            NombreResponsable = p.Responsable != null ? $"{p.Responsable.Nombre} {p.Responsable.PrimerApellido}" : null,
            FechaPrestamo = p.FechaPrestamo,
            FechaEsperadaDevolucion = p.FechaEsperadaDevolucion,
            FechaRealDevolucion = p.FechaRealDevolucion,
            Observaciones = p.Observaciones,
            UsuarioRegistra = p.UsuarioRegistra,
            UsuarioRecibe = p.UsuarioRecibe,
            Devuelto = p.Devuelto
        };
    }
}
