namespace GestionClientesCFA.Models.DTO
{
    public class DireccionRequestDto
    {
        public long ClienteID { get; set; }
        public long TipoDireccionID { get; set; }
        public string DireccionFisica { get; set; } = string.Empty;
    }
}
