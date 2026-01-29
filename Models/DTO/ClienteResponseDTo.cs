namespace GestionClientesCFA.Models.DTO
{
    public class ClienteResponseDTo
    {
        public long ClienteID { get; set; }

        public string TipoDocumento { get; set; }

        public string NumDocumento { get; set; } = string.Empty;

        public string Nombres { get; set; } = string.Empty;
        public string Apellido1 { get; set; } = string.Empty;

        public string Apellido2 { get; set; } = string.Empty;

        public string Genero { get; set; } = string.Empty;

        public DateOnly FechaNacimiento { get; set; }
        
        public string Email { get; set; }

        public List<TelefonoResponseDto> Telefonos { get; set; } = [];
        public List<DireccionResponseDto> Direcciones { get; set; } = [];

    }
}
