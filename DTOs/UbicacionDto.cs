namespace LabControl.Api.DTOs
{
    public class UbicacionDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public class UbicacionCreateDto
    {
        public string Nombre { get; set; } = string.Empty;
    }
}
