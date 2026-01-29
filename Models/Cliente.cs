using System.ComponentModel.DataAnnotations;

namespace GestionClientesCFA.Models
{
    public class Cliente
    {
        [Key]
        public long ClienteID { get; set; }

        public long TipoDocumentoID { get; set; }

        public long GeneroID { get; set; }

        public int NumDocumento { get; set; }

        public string Nombres { get; set; } = string.Empty;

        public string Apellido1 { get; set; } = string.Empty;

        public string Apellido2 { get; set; } = string.Empty;

        public DateOnly FechaNacimiento { get; set; }

        public string Email { get; set; } = string.Empty;

        public TipoDocumento TipoDocumento { get; set; } = null!;
        public TipoGenero TipoGenero { get; set; } = null!;

        public ICollection<Telefono> Telefonos { get; set; } = new List<Telefono>();
        public ICollection<Direccion> Direcciones { get; set; } = new List<Direccion>();


    }
}
