using GestionClientesCFA.Data;
using GestionClientesCFA.Models;
using GestionClientesCFA.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace GestionClientesCFA.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clientes = await _context.Cliente
               .Select(c => new ClienteResponseDTo
               {
                   ClienteID = c.ClienteID,
                   TipoDocumento = c.TipoDocumento.Nombre,
                   NumDocumento = c.NumDocumento.ToString(),
                   Nombres = c.Nombres,
                   Apellido1 = c.Apellido1,
                   Apellido2 = c.Apellido2,
                   Genero = c.TipoGenero.Nombre,
                   FechaNacimiento = c.FechaNacimiento,
                   Email = c.Email,

                   Telefonos = c.Telefonos
                    .Select(t => new TelefonoResponseDto {
                        TelefonoID = t.TelefonoID,
                        NumTelefono = t.NumTelefono,
                        TipoTelefono = new TipoTelefonoDto
                        {
                            TipoTelefonoID = t.TipoTelefono.TipoTelefonoID,
                            Descripcion = t.TipoTelefono.Descripcion
                        }
                    })
                    .ToList(),

                   Direcciones = c.Direcciones
                    .Select(d => new DireccionResponseDto {
                        DireccionID = d.DireccionID,
                        DireccionFisica = d.DireccionFisica,
                        TipoDireccion = new TipoDireccionDto
                        {
                            TipoDireccionID = d.TipoDireccion.TipoDireccionID,
                            Descripcion = d.TipoDireccion.Descripcion
                        }
                    })
                    .ToList()
               })
               .ToListAsync();

            return Ok(clientes);
        }


        [HttpGet("porNombre")]
        public async Task<IActionResult> BuscarPorNombre([FromQuery] string nombre)
        {
            var clientes = await _context.Cliente
                .Where(c =>
                    (c.Nombres + " " + c.Apellido1 + " " + (c.Apellido2 ?? ""))
                    .Contains(nombre)
                )
                .OrderBy(c => c.Nombres)
                .Select(c => new
                {
                    ClienteID = c.ClienteID,
                    NombreCompleto = $"{c.Nombres} {c.Apellido1} {c.Apellido2}",
                    Documento = c.NumDocumento
                })
                .ToListAsync();

            return Ok(clientes);
        }

        [HttpGet("porDocumento")]
        public async Task<IActionResult> BuscarPorDocumento([FromQuery] string numDocumento)
        {
            var clientes = await _context.Cliente
                .Where(c => c.NumDocumento.ToString().Contains(numDocumento))
                .OrderByDescending(c => c.NumDocumento)
                .Select(c => new
                {
                    ClienteID = c.ClienteID,
                    c.NumDocumento,
                    NombreCompleto = $"{c.Nombres} {c.Apellido1} {c.Apellido2}"
                })
                .ToListAsync();

            return Ok(clientes);
        }

        [HttpGet("porRangoFechaNacimiento")]
        public async Task<IActionResult> BuscarPorFechaNacimiento(
            [FromQuery] DateOnly fechaInicio,
            [FromQuery] DateOnly fechaFin)
        {
            var clientes = await _context.Cliente
                .Where(c =>
                    c.FechaNacimiento >= fechaInicio &&
                    c.FechaNacimiento <= fechaFin
                )
                .OrderBy(c => c.FechaNacimiento)
                .ThenBy(c => c.Nombres)
                .Select(c => new
                {
                    ClienteID = c.ClienteID,
                    c.FechaNacimiento,
                    NombreCompleto = $"{c.Nombres} {c.Apellido1} {c.Apellido2}"
                })
                .ToListAsync();

            return Ok(clientes);
        }

        [HttpGet("masDeUnTelefono")]
        public async Task<IActionResult> ClientesConMasDeUnTelefono()
        {
            var clientes = await _context.Cliente
                .Where(c => c.Telefonos.Count > 1)
                .Select(c => new
                {
                    NombreCompleto = $"{c.Nombres} {c.Apellido1} {c.Apellido2}",
                    CantidadTelefonos = c.Telefonos.Count
                })
                .ToListAsync();

            return Ok(clientes);
        }

        [HttpGet("masDeUnaDireccion")]
        public async Task<IActionResult> ClientesConMasDeUnaDireccion()
        {
            var clientes = await _context.Cliente
                .Where(c => c.Direcciones.Count > 1)
                .Select(c => new
                {
                    ClienteID = c.ClienteID,
                    NombreCompleto = $"{c.Nombres} {c.Apellido1} {c.Apellido2}",
                    PrimeraDireccion = c.Direcciones
                        .OrderBy(d => d.DireccionID)
                        .Select(d => d.DireccionFisica)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return Ok(clientes);
        }

        [HttpGet("{clienteID}")]
        public async Task<IActionResult> GetById(long clienteID)
        {
            var result = await _context.Cliente
                .Include(c => c.TipoDocumento)
                .Include(c => c.TipoGenero)
                .Include(c => c.Telefonos)
                    .ThenInclude(t => t.TipoTelefono)
                .Include(c => c.Direcciones)
                    .ThenInclude(d => d.TipoDireccion)
                .FirstOrDefaultAsync(c => c.ClienteID == clienteID);

            var dto = new ClienteResponseDTo
            {
                ClienteID = result.ClienteID,
                TipoDocumento = result.TipoDocumento.Descripcion,
                NumDocumento = result.NumDocumento.ToString(),
                Nombres = result.Nombres,
                Apellido1 = result.Apellido1,
                Apellido2 = result.Apellido2,
                Genero = result.TipoGenero.Descripcion,
                FechaNacimiento = result.FechaNacimiento,
                Email = result.Email,

                Telefonos = result.Telefonos.Select(t => new TelefonoResponseDto
                {
                    TelefonoID = t.TelefonoID,
                    NumTelefono = t.NumTelefono,
                    TipoTelefono = new TipoTelefonoDto
                    {
                        TipoTelefonoID = t.TipoTelefono.TipoTelefonoID,
                        Descripcion = t.TipoTelefono.Descripcion
                    }
                }).ToList(),

                Direcciones = result.Direcciones.Select(d => new DireccionResponseDto
                {
                    DireccionID = d.DireccionID,
                    DireccionFisica = d.DireccionFisica,
                    TipoDireccion = new TipoDireccionDto
                    {
                        TipoDireccionID = d.TipoDireccion.TipoDireccionID,
                        Descripcion = d.TipoDireccion.Descripcion
                    }
                }).ToList()
            };

            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClienteRequestDto dto)
        {

            if (!EmailValido(dto.Email))
            {
                return BadRequest("El correo electrónico no tiene un formato válido.");
            }

            var fechaActual = DateOnly.FromDateTime(DateTime.Now);
            var edad = fechaActual.Year - dto.FechaNacimiento.Year;

            if (edad < 7 && dto.TipoDocumentoID != 3)
            {
                return BadRequest("Para menores de 7 años solo se permite Registro Civil (RC).");
            }

            if (edad >= 8 && edad <= 17 && dto.TipoDocumentoID != 2)
            {
                return BadRequest("Para edades entre 8 y 17 solo se permite Tarjeta de Identidad (TI).");
            }

            if (edad > 18 && dto.TipoDocumentoID != 1)
            {
                return BadRequest("Para mayores de edad solo se permite Cedula de Ciudadanía (CC).");
            }

            var clienteExiste = await _context.Cliente
                .FirstOrDefaultAsync(c =>
                    c.NumDocumento == dto.NumDocumento &&
                    c.TipoDocumentoID == dto.TipoDocumentoID
                );

            if (clienteExiste != null)
            {
                return BadRequest("Ya existe un cliente con ese tipo y número de documento.");
            }

            var cliente = new Cliente
            {
                TipoDocumentoID = dto.TipoDocumentoID,
                GeneroID = dto.GeneroID,
                NumDocumento = dto.NumDocumento,
                Nombres = dto.Nombres,
                Apellido1 = dto.Apellido1,
                Apellido2 = dto.Apellido2,
                FechaNacimiento = dto.FechaNacimiento,
                Email = dto.Email,
                Telefonos = dto.Telefonos.Select(t => new Telefono
                {
                    TipoTelefonoID = t.TipoTelefonoID,
                    NumTelefono = t.NumTelefono
                }).ToList(),
                Direcciones = dto.Direcciones.Select(d => new Direccion
                {
                    TipoDireccionID = d.TipoDireccionID,
                    DireccionFisica = d.DireccionFisica
                }).ToList()
            };

            _context.Cliente.Add(cliente);
            await _context.SaveChangesAsync();

            return Ok(new { clienteID = cliente.ClienteID });
        }

        [HttpPut("{ClienteID:long}")]
        public async Task<IActionResult> Update(long ClienteID, [FromBody] ClienteUpdateDto updatedCliente)
        {
            var parameters = new[] {
                new SqlParameter("@ClienteID", ClienteID),
                new SqlParameter("@TipoDocumentoID", updatedCliente.TipoDocumentoID),
                new SqlParameter("@NumDocumento", updatedCliente.NumDocumento),
                new SqlParameter("@FechaNacimiento", updatedCliente.FechaNacimiento)
            };

            await _context.Database
                .ExecuteSqlRawAsync("EXEC uspClienteActualizar @ClienteID, @TipoDocumentoID, @NumDocumento, @FechaNacimiento", parameters);

            return NoContent();

        }

        [HttpDelete("{clienteID:long}")]
        public async Task<IActionResult> Delete(long clienteID)
        {
            var parameter = new SqlParameter("@ClienteID", clienteID);
            await _context.Database
                .ExecuteSqlRawAsync("EXEC uspEliminarCliente @ClienteID", parameter);

            return NoContent();
        }

        bool EmailValido(string email)
        {
            return Regex.IsMatch(email, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");
        }
    }
}
