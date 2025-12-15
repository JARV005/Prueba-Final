using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Interfaces.Repositories
{
    public interface IEmpleadoRepository
    {
        Task<Empleado> GetByIdAsync(int id);
        Task<IEnumerable<Empleado>> GetAllAsync();
        Task<Empleado> AddAsync(Empleado empleado);
        Task UpdateAsync(Empleado empleado);
        Task DeleteAsync(int id);
        Task<Empleado> GetByDocumentoAndEmailAsync(string numeroDocumento, string email);
        Task<bool> ExistsAsync(string numeroDocumento, string email);
    }
}