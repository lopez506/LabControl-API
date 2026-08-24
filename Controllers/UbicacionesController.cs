using LabControl.Api.Data;
using LabControl.Api.DTOs;
using LabControl.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabControl.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UbicacionesController : ControllerBase
    {
        private readonly LabControlContext _context;
        public UbicacionesController(LabControlContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UbicacionDto>>> Get()
        {
            var lista = await _context.Ubicaciones
                .Select(u => new UbicacionDto { Id = u.Id, Nombre = u.Nombre })
                .ToListAsync();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UbicacionDto>> Get(int id)
        {
            var u = await _context.Ubicaciones.FindAsync(id);
            if (u == null) return NotFound(new { mensaje = "Ubicación no encontrada." });
            return Ok(new UbicacionDto { Id = u.Id, Nombre = u.Nombre });
        }

        [HttpPost]
        public async Task<ActionResult<UbicacionDto>> Post(UbicacionCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return BadRequest(new { mensaje = "El nombre es obligatorio." });

            var ubicacion = new Ubicacion { Nombre = dto.Nombre };
            _context.Ubicaciones.Add(ubicacion);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = ubicacion.Id }, new UbicacionDto { Id = ubicacion.Id, Nombre = ubicacion.Nombre });
        }
    }
}
