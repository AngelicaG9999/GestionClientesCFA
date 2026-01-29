using System.ComponentModel.DataAnnotations;

namespace GestionClientesCFA.Models
{
    public class TipoTelefono
    {
        [Key]
        public long TipoTelefonoID { get; set; }
        public string Descripcion { get; set; } = string.Empty;

        public ICollection<Telefono> Telefonos { get; set; } = new List<Telefono>();
    }
}
