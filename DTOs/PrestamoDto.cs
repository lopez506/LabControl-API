namespace LabControl.Api.DTOs
{
    public class PrestamoDto
    {
        public int Id { get; set; }
        public int IdEquipo { get; set; }
        public string? NombreEquipo { get; set; }
        public string? CodigoEquipo { get; set; }
        public int IdResponsable { get; set; }
        public string? NombreResponsable { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaEsperadaDevolucion { get; set; }
        public DateTime? FechaRealDevolucion { get; set; }
        public string? Observaciones { get; set; }
        public string UsuarioRegistra { get; set; } = string.Empty;
        public string? UsuarioRecibe { get; set; }
        public bool Devuelto { get; set; }
    }

    public class PrestamoCreateDto
    {
        public int IdEquipo { get; set; }
        public int IdResponsable { get; set; }
        public DateTime FechaEsperadaDevolucion { get; set; }
        public string? Observaciones { get; set; }
        public string UsuarioRegistra { get; set; } = string.Empty;
    }

    public class PrestamoDevolverDto
    {
        public DateTime FechaRealDevolucion { get; set; }
        public string? Observaciones { get; set; }
        public string? UsuarioRecibe { get; set; }
    }
}
