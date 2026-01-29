namespace GestionClientesCFA.Models.DTO
{
    public class DireccionResponseDto
    {
        public long DireccionID { get; set; }
        public string DireccionFisica { get; set; } = string.Empty;

        public TipoDireccionDto TipoDireccion { get; set; } = null!;

    }

    public class TipoDireccionDto
    {
        public long TipoDireccionID { get; set; }
        public string Descripcion { get; set; } = string.Empty;
    }
}
