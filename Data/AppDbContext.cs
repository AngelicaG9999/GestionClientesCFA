using GestionClientesCFA.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionClientesCFA.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Cliente> Cliente => Set<Cliente>();
        public DbSet<Telefono> Telefono => Set<Telefono>();
        public DbSet<Direccion> Direccion => Set<Direccion>();

        public DbSet<TipoDocumento> TipoDocumento => Set<TipoDocumento>();
        public DbSet<TipoGenero> TipoGenero => Set<TipoGenero>();
        public DbSet<TipoTelefono> TipoTelefono => Set<TipoTelefono>();
        public DbSet<TipoDireccion> TipoDireccion => Set<TipoDireccion>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>()
                .HasOne(c => c.TipoDocumento)
                .WithMany(td => td.Clientes)
                .HasForeignKey(c => c.TipoDocumentoID);

            modelBuilder.Entity<Cliente>()
                .HasOne(c => c.TipoGenero)
                .WithMany(tg => tg.Clientes)
                .HasForeignKey(c => c.GeneroID);

            modelBuilder.Entity<Telefono>()
                .HasOne(t => t.Cliente)
                .WithMany(c => c.Telefonos)
                .HasForeignKey(t => t.ClienteID);

            modelBuilder.Entity<Telefono>()
                .HasOne(t => t.TipoTelefono)
                .WithMany(tt => tt.Telefonos)
                .HasForeignKey(t => t.TipoTelefonoID);

            modelBuilder.Entity<Direccion>()
                .HasOne(d => d.Cliente)
                .WithMany(c => c.Direcciones)
                .HasForeignKey(d => d.ClienteID);

            modelBuilder.Entity<Direccion>()
                .HasOne(d => d.TipoDireccion)
                .WithMany(td => td.Direcciones)
                .HasForeignKey(d => d.TipoDireccionID);
        }
    }

}
