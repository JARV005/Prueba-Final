using TalentoPlus.Domain.Common;
using TalentoPlus.Domain.Enums;

namespace TalentoPlus.Domain.Entities
{
    public class Empleado : BaseAuditableEntity
    {
        // Datos personales
        public string NumeroDocumento { get; set; } = string.Empty;
        public string TipoDocumento { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Genero { get; set; } = string.Empty;
        
        // Información de contacto
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        
        // Información laboral
        public string CodigoEmpleado { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public decimal Salario { get; set; }
        public string TipoContrato { get; set; } = string.Empty;
        
        // Relaciones (FKs)
        public int DepartamentoId { get; set; }
        public Departamento Departamento { get; set; } = null!;
        
        public int CargoId { get; set; }
        public Cargo Cargo { get; set; } = null!;
        
        public int NivelEducativoId { get; set; }
        public NivelEducativo NivelEducativo { get; set; } = null!;
        
        // Enums
        public string Estado { get; set; }
        
        // Perfil profesional
        public string PerfilProfesional { get; set; } = string.Empty;
        public string Habilidades { get; set; } = string.Empty;
        public string Experiencia { get; set; } = string.Empty;
        
        // Autenticación
        public string PasswordHash { get; set; } = string.Empty;
        public string PasswordSalt { get; set; } = string.Empty;
        public bool Activo { get; set; } = false;
        public DateTime? FechaActivacion { get; set; }
        
        // Auditoría adicional
        public string UsuarioCreacion { get; set; } = "System";
        public DateTime? FechaTerminacion { get; set; }
    }
}