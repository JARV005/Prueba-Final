using TalentoPlus.Domain.Common;

namespace TalentoPlus.Domain.Entities
{
    public class NivelEducativo : BaseAuditableEntity
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        
        public ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
    }
}