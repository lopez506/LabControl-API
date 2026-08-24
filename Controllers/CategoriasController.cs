using LabControl.Api.Data;
using LabControl.Api.DTOs;
using LabControl.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabControl.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly LabControlContext _context;
        public CategoriasController(LabControlContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaDto>>> Get()
        {
            var lista = await _context.Categorias
                .Select(c => new CategoriaDto { Id = c.Id, Nombre = c.Nombre })
                .ToListAsync();
            return Ok(lista);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaDto>> Get(int id)
        {
            var c = await _context.Categorias.FindAsync(id);
            if (c == null) return NotFound(new { mensaje = "Categoría no encontrada." });
            return Ok(new CategoriaDto { Id = c.Id, Nombre = c.Nombre });
        }

        [HttpPost]
        public async Task<ActionResult<CategoriaDto>> Post(CategoriaCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return BadRequest(new { mensaje = "El nombre es obligatorio." });

            var categoria = new Categoria { Nombre = dto.Nombre };
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = categoria.Id }, new CategoriaDto { Id = categoria.Id, Nombre = categoria.Nombre });
        }
    }
}
