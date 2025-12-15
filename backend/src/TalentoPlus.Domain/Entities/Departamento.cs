using TalentoPlus.Domain.Common;

namespace TalentoPlus.Domain.Entities
{
    public class Departamento : BaseAuditableEntity
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int? JefeId { get; set; }
        public Empleado? Jefe { get; set; }
        
        // Relaciones
        public ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
    }
}