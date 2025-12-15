using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Interfaces.Repositories
{
    public interface ICargoRepository
    {
        Task<IEnumerable<Cargo>> GetAllAsync();
        Task<Cargo?> GetByIdAsync(int id);
    }
}