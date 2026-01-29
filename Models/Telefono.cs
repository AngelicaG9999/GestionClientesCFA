using System.ComponentModel.DataAnnotations;

namespace GestionClientesCFA.Models
{
    public class Telefono
    {
        [Key]
        public long TelefonoID { get; set; }
        public long ClienteID { get; set; }
        public long TipoTelefonoID { get; set; }
        public string NumTelefono { get; set; } = string.Empty;


        public Cliente Cliente { get; set; } = null!;
        public TipoTelefono TipoTelefono { get; set; } = null!;
    }
}
