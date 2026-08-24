using LabControl.Api.Data;
using LabControl.Api.DTOs;
using LabControl.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace LabControl.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResponsablesController : ControllerBase
    {
        private readonly LabControlContext _context;
        public ResponsablesController(LabControlContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResponsableDto>>> Get()
        {
            var lista = await _context.Responsables.Select(r => MapToDto(r)).ToListAsync();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ResponsableDto>> Get(int id)
        {
            var r = await _context.Responsables.FindAsync(id);
            if (r == null) return NotFound(new { mensaje = "Responsable no encontrado." });
            return Ok(MapToDto(r));
        }

        [HttpPost]
        public async Task<ActionResult<ResponsableDto>> Post(ResponsableCreateDto dto)
        {
            var error = Validar(dto);
            if (error != null) return BadRequest(new { mensaje = error });

            var existe = await _context.Responsables.AnyAsync(r => r.Identificacion == dto.Identificacion);
            if (existe) return BadRequest(new { mensaje = "Ya existe un responsable con esa identificación." });

            var responsable = new Responsable
            {
                Identificacion = dto.Identificacion,
                Nombre = dto.Nombre,
                PrimerApellido = dto.PrimerApellido,
                SegundoApellido = dto.SegundoApellido,
                Telefono = dto.Telefono,
                Correo = dto.Correo,
                TipoResponsable = dto.TipoResponsable,
                Activo = dto.Activo
            };

            _context.Responsables.Add(responsable);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = responsable.Id }, MapToDto(responsable));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, ResponsableUpdateDto dto)
        {
            var responsable = await _context.Responsables.FindAsync(id);
            if (responsable == null) return NotFound(new { mensaje = "Responsable no encontrado." });

            var error = Validar(dto);
            if (error != null) return BadRequest(new { mensaje = error });

            responsable.Identificacion = dto.Identificacion;
            responsable.Nombre = dto.Nombre;
            responsable.PrimerApellido = dto.PrimerApellido;
            responsable.SegundoApellido = dto.SegundoApellido;
            responsable.Telefono = dto.Telefono;
            responsable.Correo = dto.Correo;
            responsable.TipoResponsable = dto.TipoResponsable;
            responsable.Activo = dto.Activo;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var responsable = await _context.Responsables.FindAsync(id);
            if (responsable == null) return NotFound(new { mensaje = "Responsable no encontrado." });

            var tienePrestamos = await _context.Prestamos.AnyAsync(p => p.IdResponsable == id);
            if (tienePrestamos)
                return BadRequest(new { mensaje = "No se puede eliminar: el responsable tiene préstamos asociados." });

            _context.Responsables.Remove(responsable);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static string? Validar(ResponsableCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Identificacion) || string.IsNullOrWhiteSpace(dto.Nombre) || string.IsNullOrWhiteSpace(dto.PrimerApellido))
                return "Identificación, nombre y primer apellido son obligatorios.";

            if (!string.IsNullOrWhiteSpace(dto.Correo) && !Regex.IsMatch(dto.Correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                return "El correo no tiene un formato válido.";

            return null;
        }

        private static ResponsableDto MapToDto(Responsable r) => new()
        {
            Id = r.Id,
            Identificacion = r.Identificacion,
            Nombre = r.Nombre,
            PrimerApellido = r.PrimerApellido,
            SegundoApellido = r.SegundoApellido,
            Telefono = r.Telefono,
            Correo = r.Correo,
            TipoResponsable = r.TipoResponsable.ToString(),
            Activo = r.Activo
        };
    }
}
