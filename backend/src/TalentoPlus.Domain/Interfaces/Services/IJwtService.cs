namespace TalentoPlus.Domain.Interfaces.Services
{
    public interface IJwtService
    {
        string GenerateToken(int userId, string email, string role);
        bool ValidateToken(string token);
        int GetUserIdFromToken(string token);
        string GenerateToken(string toString, string empleadoEmail);
    }
}