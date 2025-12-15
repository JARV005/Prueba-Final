using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Interfaces.Repositories
{
    public interface IDepartamentoRepository
    {
        Task<IEnumerable<Departamento>> GetAllAsync();
        Task<Departamento?> GetByIdAsync(int id);
    }
}