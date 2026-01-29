using GestionClientesCFA.Data;
using GestionClientesCFA.Models;
using GestionClientesCFA.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionClientesCFA.Controllers
{
    [ApiController]
    [Route("api/direcciones")]
    public class DireccionesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DireccionesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{clienteID:long}")]
        public async Task<IActionResult> GetByCliente(long clienteID)
        {
            var direcciones = await _context.Direccion
                .Where(d => d.ClienteID == clienteID)
                .Select(d => new DireccionResponseDto
                {
                    DireccionID = d.DireccionID,
                    DireccionFisica = d.DireccionFisica,
                    TipoDireccion = new TipoDireccionDto
                    {
                        TipoDireccionID = d.TipoDireccionID,
                        Descripcion = d.TipoDireccion.Descripcion
                    }
                })
                .ToListAsync();

            return Ok(direcciones);
        }

        [HttpPost]
        public async Task<IActionResult> Create(DireccionRequestDto dto)
        {
            var direccion = new Direccion
            {
                ClienteID = dto.ClienteID,
                TipoDireccionID = dto.TipoDireccionID,
                DireccionFisica = dto.DireccionFisica
            };

            _context.Direccion.Add(direccion);
            await _context.SaveChangesAsync();

            return Ok(direccion);
        }

        [HttpDelete("{direccionID:long}")]
        public async Task<IActionResult> Delete(long direccionID)
        {
            var direccion = await _context.Direccion.FindAsync(direccionID);

            if (direccion == null) 
            {
                return NotFound();

            }

            _context.Direccion.Remove(direccion);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
