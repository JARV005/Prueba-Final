namespace TalentoPlus.Domain.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendWelcomeEmailAsync(string toEmail, string employeeName);
        Task SendRegistrationEmailAsync(string toEmail, string employeeName, string temporaryPassword);
    }
}