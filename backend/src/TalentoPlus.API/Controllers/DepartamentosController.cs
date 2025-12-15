using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Infrastructure.Data;

[ApiController]
[Route("api/[controller]")]
public class DepartamentosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DepartamentosController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var departamentos = await _context.Departamentos
            .Where(d => d.EstaActivo)
            .Select(d => new { d.Id, d.Nombre, d.Descripcion })
            .ToListAsync();

        return Ok(departamentos);
    }
}