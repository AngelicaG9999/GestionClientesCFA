namespace GestionClientesCFA.Models.DTO
{
    public class ClienteUpdateDto
    {
        public long TipoDocumentoID { get; set; }
        public string NumDocumento { get; set; } = string.Empty;
        public DateOnly FechaNacimiento { get; set; }
    }

}
