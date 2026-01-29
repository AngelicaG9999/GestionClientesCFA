namespace GestionClientesCFA.Models.DTO
{
    public class TelefonoResponseDto
    {
        public long TelefonoID { get; set; }
        public string NumTelefono { get; set; } = string.Empty;

        public TipoTelefonoDto TipoTelefono { get; set; } = null!;
    }

    public class TipoTelefonoDto
    {
        public long TipoTelefonoID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }
}
