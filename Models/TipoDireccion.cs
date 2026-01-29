using System.ComponentModel.DataAnnotations;

namespace GestionClientesCFA.Models
{
    public class TipoDireccion
    {
        [Key]
        public long TipoDireccionID { get; set; }
        public string Descripcion { get; set; } = string.Empty;

        public ICollection<Direccion> Direcciones { get; set; } = new List<Direccion>();
    }
}
