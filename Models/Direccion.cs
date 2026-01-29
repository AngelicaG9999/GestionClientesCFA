using System.ComponentModel.DataAnnotations;

namespace GestionClientesCFA.Models
{
    public class Direccion
    {
        [Key]
        public long DireccionID { get; set; }
        public long ClienteID { get; set; }
        public long TipoDireccionID { get; set; }
        public string DireccionFisica { get; set; } = string.Empty;

        public Cliente Cliente { get; set; } = null!;
        public TipoDireccion TipoDireccion { get; set; } = null!;
    }
}
