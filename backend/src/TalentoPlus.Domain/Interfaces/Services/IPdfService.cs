namespace TalentoPlus.Domain.Interfaces.Services
{
    public interface IPdfService
    {
        Task<byte[]> GenerateEmployeePdfAsync(int employeeId);
        Task<byte[]> GenerateEmployeeResumeAsync(int employeeId);
    }
}