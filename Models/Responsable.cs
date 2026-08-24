namespace LabControl.Api.Models
{
    public enum TipoResponsable
    {
        Estudiante,
        Docente,
        Administrativo
    }

    public class Responsable
    {
        public int Id { get; set; }
        public string Identificacion { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string PrimerApellido { get; set; } = string.Empty;
        public string? SegundoApellido { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public TipoResponsable TipoResponsable { get; set; }
        public bool Activo { get; set; } = true;

        public ICollection<Prestamo>? Prestamos { get; set; }
    }
}
