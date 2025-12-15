using TalentoPlus.Domain.Common;

namespace TalentoPlus.Domain.Entities
{
    public class Cargo : BaseAuditableEntity
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal SalarioBase { get; set; }
        public decimal SalarioMaximo { get; set; }
        
        public ICollection<Empleado> Empleados { get; set; } = new List<Empleado>();
    }
}