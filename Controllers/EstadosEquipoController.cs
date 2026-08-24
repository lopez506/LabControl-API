using LabControl.Api.Data;
using LabControl.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LabControl.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstadosEquipoController : ControllerBase
    {
        private readonly LabControlContext _context;
        public EstadosEquipoController(LabControlContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EstadoEquipoDto>>> Get()
        {
            var lista = await _context.EstadosEquipo
                .Select(s => new EstadoEquipoDto { Id = s.Id, Nombre = s.Nombre })
                .ToListAsync();
            return Ok(lista);
        }
    }
}
