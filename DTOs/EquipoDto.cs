namespace LabControl.Api.DTOs
{
    // Lo que la API devuelve al consultar (incluye nombres, no solo ids)
    public class EquipoDto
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
        public decimal? ValorEstimado { get; set; }
        public string? FotoUrl { get; set; }
        public string? Observaciones { get; set; }
        public bool Activo { get; set; }

        public int IdCategoria { get; set; }
        public string? NombreCategoria { get; set; }

        public int IdUbicacion { get; set; }
        public string? NombreUbicacion { get; set; }

        public int IdEstadoEquipo { get; set; }
        public string? NombreEstadoEquipo { get; set; }
    }

    // Lo que Ionic envía para crear un equipo (coincide con el ejemplo del enunciado, punto 8)
    public class EquipoCreateDto
    {
        public string Codigo { get; set; } = string.Empty;
        public string NombreEquipo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string? Marca { get; set; }
        public string? Modelo { get; set; }
        public string? Serie { get; set; }
        public string? NumeroActivo { get; set; }
        public DateTime? FechaCompra { get; set; }
        public decimal? ValorEstimado { get; set; }
        public string? FotoUrl { get; set; }
        public string? Observaciones { get; set; }
        public bool Activo { get; set; } = true;
        public int IdCategoria { get; set; }
        public int IdUbicacion { get; set; }
        public int IdEstadoEquipo { get; set; }
    }

    public class EquipoUpdateDto : EquipoCreateDto
    {
    }
}
