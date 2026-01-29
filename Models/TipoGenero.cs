using System.ComponentModel.DataAnnotations;

namespace GestionClientesCFA.Models
{
    public class TipoGenero
    {
        [Key]
        public long GeneroID { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;

        public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
    }
}
