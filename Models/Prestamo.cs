namespace LabControl.Api.Models
{
    public class Prestamo
    {
        public int Id { get; set; }

        public int IdEquipo { get; set; }
        public Equipo? Equipo { get; set; }

        public int IdResponsable { get; set; }
        public Responsable? Responsable { get; set; }

        public DateTime FechaPrestamo { get; set; } = DateTime.Now;
        public DateTime FechaEsperadaDevolucion { get; set; }
        public DateTime? FechaRealDevolucion { get; set; }

        public string? Observaciones { get; set; }
        public string UsuarioRegistra { get; set; } = string.Empty;
        public string? UsuarioRecibe { get; set; }

        public bool Devuelto { get; set; } = false;
    }
}
