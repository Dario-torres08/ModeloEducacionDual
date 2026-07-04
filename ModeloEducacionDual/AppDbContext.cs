using Microsoft.EntityFrameworkCore;
using ModeloEducacionDual.Models;

namespace ModeloEducacionDual.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Vacante> Vacantes { get; set; }
        public DbSet<Postulacion> Postulaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // vacante -> empresa (muchas vacantes pertenecen a una empresa)
            modelBuilder.Entity<Vacante>()
            .HasOne(v => v.Empresa)
            .WithMany(e => e.Vacantes)
            .HasForeignKey(v => v.IdEmpresa)
            .OnDelete(DeleteBehavior.Cascade);

            //postulacion -> vacante (muchas postulaciones pertenecen a una vacante)
            modelBuilder.Entity<Postulacion>()
            .HasOne(p => p.Vacante)
            .WithMany(v => v.Postulaciones)
            .HasForeignKey(p => p.IdVacante)
            .OnDelete(DeleteBehavior.Cascade);

            //postulacion -> estudiante (muchas postulaciones pertenecen a un estudiante)
            modelBuilder.Entity<Postulacion>()
            .HasOne(p => p.Estudiante)
            .WithMany(e => e.Postulaciones)
            .HasForeignKey(p => p.NumControl)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}