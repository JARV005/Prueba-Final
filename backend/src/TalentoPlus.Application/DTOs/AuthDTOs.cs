namespace TalentoPlus.Application.DTOs
{
    public class LoginRequestDto
    {
        public string NumeroDocumento { get; set; }
        public string Email { get; set; }
    }

    public class RegisterRequestDto
    {
        public string NumeroDocumento { get; set; }
        public string TipoDocumento { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public int DepartamentoId { get; set; }
        public int CargoId { get; set; }
        public int NivelEducativoId { get; set; }
    }

    public class AuthResponseDto
    {
        public string Token { get; set; }
        public int EmpleadoId { get; set; }
        public string Email { get; set; }
        public string NombresCompletos { get; set; }
        public string Expiracion {get; set;}
    }

    public class RegisterResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int EmpleadoId { get; set; }
    }
}