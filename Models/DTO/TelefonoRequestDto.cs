namespace GestionClientesCFA.Models.DTO
{
    public class TelefonoRequestDto
    {
        public long ClienteID { get; set; }
        public long TipoTelefonoID { get; set; }
        public string NumTelefono { get; set; } = string.Empty;
    }
}
