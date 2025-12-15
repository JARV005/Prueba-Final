using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces.Repositories;
using TalentoPlus.Infrastructure.Data;

namespace TalentoPlus.Infrastructure.Repositories
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly ApplicationDbContext _context;

        public EmpleadoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. CRUD básico
        public async Task<Empleado> GetByIdAsync(int id)
        {
            return await _context.Empleados
                .Include(e => e.Departamento)
                .Include(e => e.Cargo)
                .Include(e => e.NivelEducativo)
                .FirstOrDefaultAsync(e => e.Id == id && e.EstaActivo);
        }

        public async Task<IEnumerable<Empleado>> GetAllAsync()
        {
            return await _context.Empleados
                .Include(e => e.Departamento)
                .Include(e => e.Cargo)
                .Include(e => e.NivelEducativo)
                .Where(e => e.EstaActivo)
                .OrderBy(e => e.Apellidos)
                .ThenBy(e => e.Nombres)
                .ToListAsync();
        }

        public async Task<Empleado> AddAsync(Empleado empleado)
        {
            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();
            return empleado;
        }

        public async Task UpdateAsync(Empleado empleado)
        {
            _context.Empleados.Update(empleado);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado != null)
            {
                empleado.EstaActivo = false;
                empleado.Activo = false;
                await _context.SaveChangesAsync();
            }
        }

        // 2. Métodos de búsqueda
        public async Task<Empleado?> GetByDocumentoAndEmailAsync(string numeroDocumento, string email)
        {
            return await _context.Empleados
                .FirstOrDefaultAsync(e => e.NumeroDocumento == numeroDocumento 
                    && e.Email == email 
                    && e.EstaActivo);
        }

        public async Task<bool> ExistsAsync(string numeroDocumento, string email)
        {
            return await _context.Empleados
                .AnyAsync(e => (e.NumeroDocumento == numeroDocumento || e.Email == email) 
                    && e.EstaActivo);
        }

        // 3. Métodos para Dashboard
        public async Task<int> CountAsync()
        {
            return await _context.Empleados
                .Where(e => e.EstaActivo)
                .CountAsync();
        }

        public async Task<IEnumerable<Empleado>> GetByDepartamentoIdAsync(int departamentoId)
        {
            return await _context.Empleados
                .Include(e => e.Departamento)
                .Where(e => e.DepartamentoId == departamentoId && e.EstaActivo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Empleado>> GetByEstadoAsync(string estado)
        {
            return await _context.Empleados
                .Include(e => e.Departamento)
                .Where(e => e.Estado.ToString() == estado && e.EstaActivo)
                .ToListAsync();
        }

        // 4. Métodos adicionales
        public async Task<IEnumerable<Empleado>> GetActivosAsync()
        {
            return await _context.Empleados
                .Include(e => e.Departamento)
                .Include(e => e.Cargo)
                .Where(e => e.EstaActivo && e.Activo)
                .ToListAsync();
        }

        public async Task<IEnumerable<Empleado>> GetByCargoIdAsync(int cargoId)
        {
            return await _context.Empleados
                .Include(e => e.Departamento)
                .Where(e => e.CargoId == cargoId && e.EstaActivo)
                .ToListAsync();
        }

        public async Task<decimal> GetSalarioPromedioAsync()
        {
            var promedio = await _context.Empleados
                .Where(e => e.EstaActivo)
                .AverageAsync(e => (double?)e.Salario);
            
            return (decimal)(promedio ?? 0);
        }

        public async Task<int> CountByDepartamentoAsync(int departamentoId)
        {
            return await _context.Empleados
                .Where(e => e.DepartamentoId == departamentoId && e.EstaActivo)
                .CountAsync();
        }
    }
}