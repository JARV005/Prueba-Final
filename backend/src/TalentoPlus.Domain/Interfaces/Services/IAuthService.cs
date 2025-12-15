namespace TalentoPlus.Domain.Interfaces.Services
{
    public interface IAuthService
    {
        Task<string> GenerateJwtTokenAsync(int empleadoId, string email);
        Task<bool> ValidateCredentialsAsync(string numeroDocumento, string email);
    }
}