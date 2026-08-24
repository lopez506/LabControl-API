using LabControl.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LabControl.Api.Data
{
    public class LabControlContext : DbContext
    {
        public LabControlContext(DbContextOptions<LabControlContext> options) : base(options)
        {
        }

        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Ubicacion> Ubicaciones => Set<Ubicacion>();
        public DbSet<EstadoEquipo> EstadosEquipo => Set<EstadoEquipo>();
        public DbSet<Equipo> Equipos => Set<Equipo>();
        public DbSet<Responsable> Responsables => Set<Responsable>();
        public DbSet<Prestamo> Prestamos => Set<Prestamo>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Equipo>()
                .HasOne(e => e.Categoria)
                .WithMany(c => c.Equipos)
                .HasForeignKey(e => e.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Equipo>()
                .HasOne(e => e.Ubicacion)
                .WithMany(u => u.Equipos)
                .HasForeignKey(e => e.IdUbicacion)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Equipo>()
                .HasOne(e => e.EstadoEquipo)
                .WithMany(s => s.Equipos)
                .HasForeignKey(e => e.IdEstadoEquipo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Prestamo>()
                .HasOne(p => p.Equipo)
                .WithMany(e => e.Prestamos)
                .HasForeignKey(p => p.IdEquipo)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Prestamo>()
                .HasOne(p => p.Responsable)
                .WithMany(r => r.Prestamos)
                .HasForeignKey(p => p.IdResponsable)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Datos semilla (Requerimiento 5 del enunciado) ----------
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Computadoras" },
                new Categoria { Id = 2, Nombre = "Proyectores" },
                new Categoria { Id = 3, Nombre = "Redes" }
            );

            modelBuilder.Entity<Ubicacion>().HasData(
                new Ubicacion { Id = 1, Nombre = "Laboratorio 1" },
                new Ubicacion { Id = 2, Nombre = "Laboratorio 2" },
                new Ubicacion { Id = 3, Nombre = "Bodega" }
            );

            modelBuilder.Entity<EstadoEquipo>().HasData(
                new EstadoEquipo { Id = 1, Nombre = "Disponible" },
                new EstadoEquipo { Id = 2, Nombre = "Prestado" },
                new EstadoEquipo { Id = 3, Nombre = "Mantenimiento" },
                new EstadoEquipo { Id = 4, Nombre = "Dañado" },
                new EstadoEquipo { Id = 5, Nombre = "Fuera de servicio" }
            );

            modelBuilder.Entity<Responsable>().HasData(
                new Responsable
                {
                    Id = 1,
                    Identificacion = "1-1111-1111",
                    Nombre = "Fabian",
                    PrimerApellido = "Estudiante",
                    SegundoApellido = "Prueba",
                    Telefono = "8888-8888",
                    Correo = "fabian@ejemplo.com",
                    TipoResponsable = TipoResponsable.Estudiante,
                    Activo = true
                }
            );

            modelBuilder.Entity<Equipo>().HasData(
                new Equipo
                {
                    Id = 1,
                    Codigo = "EQ-001",
                    NombreEquipo = "Computadora Dell",
                    Descripcion = "Computadora del laboratorio",
                    Marca = "Dell",
                    Modelo = "OptiPlex 7080",
                    Serie = "SER-001",
                    NumeroActivo = "ACT-001",
                    FechaCompra = new DateTime(2026, 8, 1),
                    ValorEstimado = 450000,
                    FotoUrl = "",
                    Observaciones = "Equipo en buen estado",
                    Activo = true,
                    IdCategoria = 1,
                    IdUbicacion = 1,
                    IdEstadoEquipo = 1
                }
            );
        }
    }
}
