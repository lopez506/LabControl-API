using LabControl.Api.Models;

namespace LabControl.Api.DTOs
{
    public class ResponsableDto
    {
        public int Id { get; set; }
        public string Identificacion { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string PrimerApellido { get; set; } = string.Empty;
        public string? SegundoApellido { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public string TipoResponsable { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }

    public class ResponsableCreateDto
    {
        public string Identificacion { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string PrimerApellido { get; set; } = string.Empty;
        public string? SegundoApellido { get; set; }
        public string? Telefono { get; set; }
        public string? Correo { get; set; }
        public TipoResponsable TipoResponsable { get; set; }
        public bool Activo { get; set; } = true;
    }

    public class ResponsableUpdateDto : ResponsableCreateDto
    {
    }
}
