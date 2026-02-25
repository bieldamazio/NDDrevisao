using Microsoft.EntityFrameworkCore;
using NDD.Models;

namespace NDD.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Gestor> Gestores { get; set; }

        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<TerceiroSetor> TerceirosSetor { get; set; }

        public DbSet<DocumentoTemporario> DocumentosTemporarios { get; set; }
        public DbSet<DocumentoDefinitivo> DocumentosDefinitivos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<Entidade>().ToTable("Entidades");
            modelBuilder.Entity<Documento>().ToTable("Documentos");
        }
    }
}