using GestionClientesCFA.Data;
using GestionClientesCFA.Models;
using GestionClientesCFA.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionClientesCFA.Controllers
{
    [ApiController]
    [Route("api/telefonos")]
    public class TelefonosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TelefonosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{clienteID:int}")]
        public async Task<IActionResult> GetByCliente(int clienteID)
        {
            var telefonos = await _context.Telefono
                .Where(t => t.ClienteID == clienteID)
                .Select(t => new TelefonoResponseDto
                {
                    TelefonoID = t.TelefonoID,
                    NumTelefono = t.NumTelefono,
                    TipoTelefono = new TipoTelefonoDto
                    {
                        TipoTelefonoID = t.TipoTelefonoID,
                        Descripcion = t.TipoTelefono.Descripcion
                    }
                })
                .ToListAsync();

            return Ok(telefonos);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TelefonoRequestDto dto)
        {
            var telefono = new Telefono
            {
                ClienteID = dto.ClienteID,
                TipoTelefonoID = dto.TipoTelefonoID,
                NumTelefono = dto.NumTelefono
            };

            _context.Telefono.Add(telefono);
            await _context.SaveChangesAsync();

            return Ok(telefono);
        }

        [HttpDelete("{telefonoID:long}")]
        public async Task<IActionResult> Delete(long telefonoID)
        {
            var telefono = await _context.Telefono.FindAsync(telefonoID);

            if (telefono == null)
            {
                return NotFound();
            }

            _context.Telefono.Remove(telefono);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
