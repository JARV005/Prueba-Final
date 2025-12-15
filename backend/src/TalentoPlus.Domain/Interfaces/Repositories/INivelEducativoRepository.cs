using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Domain.Interfaces.Repositories
{
    public interface INivelEducativoRepository
    {
        Task<IEnumerable<NivelEducativo>> GetAllAsync();
        Task<NivelEducativo?> GetByIdAsync(int id);
    }
}