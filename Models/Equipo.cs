using System.ComponentModel.DataAnnotations.Schema;

namespace LabControl.Api.Models
{
    public class Equipo
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string NombreEquipo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? Serie { get; set; }
        public string? NumeroActivo { get; set; }
        public DateTime? FechaCompra { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorEstimado { get; set; }
        public string? FotoUrl { get; set; }
        public string? Observaciones { get; set; }
        public bool Activo { get; set; } = true;

        public int IdCategoria { get; set; }
        public Categoria? Categoria { get; set; }

        public int IdUbicacion { get; set; }
        public Ubicacion? Ubicacion { get; set; }

        public int IdEstadoEquipo { get; set; }
        public EstadoEquipo? EstadoEquipo { get; set; }

        public ICollection<Prestamo>? Prestamos { get; set; }
    }
}
