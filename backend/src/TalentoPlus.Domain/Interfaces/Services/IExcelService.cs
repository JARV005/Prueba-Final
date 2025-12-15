namespace TalentoPlus.Domain.Interfaces.Services
{
    public interface IExcelService
    {
        Task<IEnumerable<Entities.Empleado>> ProcessEmployeesExcelAsync(Stream fileStream);
        Task<byte[]> GenerateEmployeesExcelTemplateAsync();
    }
}