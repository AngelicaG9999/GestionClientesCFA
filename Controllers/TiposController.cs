using GestionClientesCFA.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionClientesCFA.Controllers
{
    [ApiController]
    [Route("api/tipos")]
    public class TiposController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TiposController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("tipodocumento")]
        public async Task<IActionResult> GetTipoDocumento()
        {
            return Ok(await _context.TipoDocumento.ToListAsync());
        }

        [HttpGet("tipogenero")]
        public async Task<IActionResult> GetTipoGenero()
        {
            return Ok(await _context.TipoGenero.ToListAsync());
        }

        [HttpGet("tipotelefono")]
        public async Task<IActionResult> GetTipoTelefono()
        {
            return Ok(await _context.TipoTelefono.ToListAsync());
        }

        [HttpGet("tipodireccion")]
        public async Task<IActionResult> GetTipoDireccion()
        {
            return Ok(await _context.TipoDireccion.ToListAsync());
        }

    }
}
