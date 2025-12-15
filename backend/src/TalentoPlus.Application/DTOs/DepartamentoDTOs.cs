namespace TalentoPlus.Application.DTOs
{
    public class DepartamentoDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int NumeroEmpleados { get; set; }
    }
}