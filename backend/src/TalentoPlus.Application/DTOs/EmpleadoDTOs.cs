namespace TalentoPlus.Application.DTOs
{
    public class EmpleadoDto
    {
        public int Id { get; set; }
        public string NumeroDocumento { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string DepartamentoNombre { get; set; } = string.Empty;
        public string CargoNombre { get; set; } = string.Empty;
        public string NivelEducativoNombre { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public decimal Salario { get; set; }
        public DateTime FechaIngreso { get; set; }
    }

    public class CreateEmpleadoDto
    {
        public string NumeroDocumento { get; set; } = string.Empty;
        public string TipoDocumento { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Genero { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string CodigoEmpleado { get; set; } = string.Empty;
        public decimal Salario { get; set; }
        public string TipoContrato { get; set; } = string.Empty;
        public int DepartamentoId { get; set; }
        public int CargoId { get; set; }
        public int NivelEducativoId { get; set; }
        public string PerfilProfesional { get; set; } = string.Empty;
        public string Habilidades { get; set; } = string.Empty;
        public string Experiencia { get; set; } = string.Empty;
    }

    public class UpdateEmpleadoDto
    {
        public string Telefono { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public int DepartamentoId { get; set; }
        public int CargoId { get; set; }
        public int NivelEducativoId { get; set; }
        public decimal Salario { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}