using LabControl.Api.Data;
using LabControl.Api.DTOs;
using LabControl.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabControl.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquiposController : ControllerBase
    {
        private readonly LabControlContext _context;

        public EquiposController(LabControlContext context)
        {
            _context = context;
        }

        // GET api/Equipos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EquipoDto>>> GetEquipos()
        {
            var equipos = await _context.Equipos
                .Include(e => e.Categoria)
                .Include(e => e.Ubicacion)
                .Include(e => e.EstadoEquipo)
                .Select(e => MapToDto(e))
                .ToListAsync();

            return Ok(equipos);
        }

        // GET api/Equipos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EquipoDto>> GetEquipo(int id)
        {
            var equipo = await _context.Equipos
                .Include(e => e.Categoria)
                .Include(e => e.Ubicacion)
                .Include(e => e.EstadoEquipo)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipo == null)
            {
                return NotFound(new { mensaje = $"No se encontró el equipo con id {id}." });
            }

            return Ok(MapToDto(equipo));
        }

        // POST api/Equipos
        [HttpPost]
        public async Task<ActionResult<EquipoDto>> PostEquipo(EquipoCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Codigo) || string.IsNullOrWhiteSpace(dto.NombreEquipo))
            {
                return BadRequest(new { mensaje = "El código y el nombre del equipo son obligatorios." });
            }

            var existeCodigo = await _context.Equipos.AnyAsync(e => e.Codigo == dto.Codigo);
            if (existeCodigo)
            {
                return BadRequest(new { mensaje = $"Ya existe un equipo con el código {dto.Codigo}." });
            }

            var categoriaExiste = await _context.Categorias.AnyAsync(c => c.Id == dto.IdCategoria);
            var ubicacionExiste = await _context.Ubicaciones.AnyAsync(u => u.Id == dto.IdUbicacion);
            var estadoExiste = await _context.EstadosEquipo.AnyAsync(s => s.Id == dto.IdEstadoEquipo);

            if (!categoriaExiste || !ubicacionExiste || !estadoExiste)
            {
                return BadRequest(new { mensaje = "La categoría, ubicación o estado indicados no existen." });
            }

            var equipo = new Equipo
            {
                Codigo = dto.Codigo,
                NombreEquipo = dto.NombreEquipo,
                Descripcion = dto.Descripcion,
                Marca = dto.Marca,
                Modelo = dto.Modelo,
                Serie = dto.Serie,
                NumeroActivo = dto.NumeroActivo,
                FechaCompra = dto.FechaCompra,
                ValorEstimado = dto.ValorEstimado ?? 0,
                FotoUrl = dto.FotoUrl,
                Observaciones = dto.Observaciones,
                Activo = dto.Activo,
                IdCategoria = dto.IdCategoria,
                IdUbicacion = dto.IdUbicacion,
                IdEstadoEquipo = dto.IdEstadoEquipo
            };

            _context.Equipos.Add(equipo);
            await _context.SaveChangesAsync();

            await _context.Entry(equipo).Reference(e => e.Categoria).LoadAsync();
            await _context.Entry(equipo).Reference(e => e.Ubicacion).LoadAsync();
            await _context.Entry(equipo).Reference(e => e.EstadoEquipo).LoadAsync();

            return CreatedAtAction(nameof(GetEquipo), new { id = equipo.Id }, MapToDto(equipo));
        }

        // PUT api/Equipos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEquipo(int id, EquipoUpdateDto dto)
        {
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null)
            {
                return NotFound(new { mensaje = $"No se encontró el equipo con id {id}." });
            }

            if (string.IsNullOrWhiteSpace(dto.Codigo) || string.IsNullOrWhiteSpace(dto.NombreEquipo))
            {
                return BadRequest(new { mensaje = "El código y el nombre del equipo son obligatorios." });
            }

            equipo.Codigo = dto.Codigo;
            equipo.NombreEquipo = dto.NombreEquipo;
            equipo.Descripcion = dto.Descripcion;
            equipo.Marca = dto.Marca;
            equipo.Modelo = dto.Modelo;
            equipo.Serie = dto.Serie;
            equipo.NumeroActivo = dto.NumeroActivo;
            equipo.FechaCompra = dto.FechaCompra;
            equipo.ValorEstimado = dto.ValorEstimado ?? 0;
            equipo.FotoUrl = dto.FotoUrl;
            equipo.Observaciones = dto.Observaciones;
            equipo.Activo = dto.Activo;
            equipo.IdCategoria = dto.IdCategoria;
            equipo.IdUbicacion = dto.IdUbicacion;
            equipo.IdEstadoEquipo = dto.IdEstadoEquipo;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE api/Equipos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEquipo(int id)
        {
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo == null)
            {
                return NotFound(new { mensaje = $"No se encontró el equipo con id {id}." });
            }

            var tienePrestamos = await _context.Prestamos.AnyAsync(p => p.IdEquipo == id);
            if (tienePrestamos)
            {
                return BadRequest(new { mensaje = "No se puede eliminar el equipo porque tiene préstamos asociados." });
            }

            _context.Equipos.Remove(equipo);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static EquipoDto MapToDto(Equipo e) => new()
        {
            Id = e.Id,
            Codigo = e.Codigo,
            NombreEquipo = e.NombreEquipo,
            Descripcion = e.Descripcion,
            Marca = e.Marca,
            Modelo = e.Modelo,
            Serie = e.Serie,
            NumeroActivo = e.NumeroActivo,
            FechaCompra = e.FechaCompra,
            ValorEstimado = e.ValorEstimado,
            FotoUrl = e.FotoUrl,
            Observaciones = e.Observaciones,
            Activo = e.Activo,
            IdCategoria = e.IdCategoria,
            NombreCategoria = e.Categoria?.Nombre,
            IdUbicacion = e.IdUbicacion,
            NombreUbicacion = e.Ubicacion?.Nombre,
            IdEstadoEquipo = e.IdEstadoEquipo,
            NombreEstadoEquipo = e.EstadoEquipo?.Nombre
        };
    }
}
