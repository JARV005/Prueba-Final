using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces.Repositories;
using TalentoPlus.Infrastructure.Data;

namespace TalentoPlus.Infrastructure.Repositories
{
    public class NivelEducativoRepository : INivelEducativoRepository
    {
        private readonly ApplicationDbContext _context;

        public NivelEducativoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<NivelEducativo>> GetAllAsync()
        {
            return await _context.NivelesEducativos
                .Where(n => n.EstaActivo)
                .OrderBy(n => n.Nombre)
                .ToListAsync();
        }

        public async Task<NivelEducativo?> GetByIdAsync(int id)
        {
            return await _context.NivelesEducativos
                .FirstOrDefaultAsync(n => n.Id == id && n.EstaActivo);
        }
    }
}