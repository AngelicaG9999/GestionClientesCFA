namespace GestionClientesCFA.Models.DTO
{
    public class ClienteRequestDto
    {
        public long TipoDocumentoID { get; set; }
        public long GeneroID { get; set; }

        public int NumDocumento { get; set; }
        public string Nombres { get; set; } = string.Empty;
        public string Apellido1 { get; set; } = string.Empty;
        public string Apellido2 { get; set; } = string.Empty;

        public DateOnly FechaNacimiento { get; set; }
        public string Email { get; set; } = string.Empty;

        public List<TelefonoRequestDto> Telefonos { get; set; } = [];
        public List<DireccionRequestDto> Direcciones { get; set; } = [];

    }
}
