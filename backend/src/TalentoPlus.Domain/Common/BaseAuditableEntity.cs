namespace TalentoPlus.Domain.Common
{
    public abstract class BaseAuditableEntity
    {
        public int Id { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string CreadoPor { get; set; }
        public DateTime? FechaModificacion { get; set; }
        public string? ModificadoPor { get; set; }
        public bool EstaActivo { get; set; } = true;
    }
}