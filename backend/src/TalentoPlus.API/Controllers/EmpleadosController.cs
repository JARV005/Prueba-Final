using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TalentoPlus.Infrastructure.Data;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmpleadosController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public EmpleadosController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var empleados = await _context.Empleados
            .Include(e => e.Departamento)
            .Include(e => e.Cargo)
            .Include(e => e.NivelEducativo)
            .Where(e => e.EstaActivo)
            .Select(e => new
            {
                e.Id,
                e.NumeroDocumento,
                e.Nombres,
                e.Apellidos,
                e.Email,
                e.Telefono,
                Departamento = e.Departamento.Nombre,
                Cargo = e.Cargo.Nombre,
                e.Salario,
                e.Estado,
                e.FechaIngreso
            })
            .ToListAsync();

        return Ok(empleados);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var empleado = await _context.Empleados
            .Include(e => e.Departamento)
            .Include(e => e.Cargo)
            .Include(e => e.NivelEducativo)
            .FirstOrDefaultAsync(e => e.Id == id && e.EstaActivo);

        if (empleado == null) return NotFound();

        return Ok(new
        {
            empleado.Id,
            empleado.NumeroDocumento,
            empleado.Nombres,
            empleado.Apellidos,
            empleado.Email,
            empleado.Telefono,
            empleado.Direccion,
            empleado.Salario,
            empleado.Estado,
            Departamento = empleado.Departamento?.Nombre,
            Cargo = empleado.Cargo?.Nombre,
            NivelEducativo = empleado.NivelEducativo?.Nombre
        });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetCurrent()
    {
        var userId = User.FindFirst("sub")?.Value;
        if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int empleadoId))
            return Unauthorized();

        var empleado = await _context.Empleados
            .FirstOrDefaultAsync(e => e.Id == empleadoId && e.EstaActivo);

        if (empleado == null) return NotFound();

        return Ok(new
        {
            empleado.Id,
            empleado.Nombres,
            empleado.Apellidos,
            empleado.Email,
            empleado.Telefono,
            empleado.Estado
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEmpleadoRequest request)
    {
        var empleado = new TalentoPlus.Domain.Entities.Empleado
        {
            NumeroDocumento = request.NumeroDocumento,
            TipoDocumento = request.TipoDocumento,
            Nombres = request.Nombres,
            Apellidos = request.Apellidos,
            Email = request.Email,
            Telefono = request.Telefono,
            Direccion = request.Direccion,
            CodigoEmpleado = request.CodigoEmpleado,
            FechaIngreso = request.FechaIngreso,
            Salario = request.Salario,
            TipoContrato = request.TipoContrato,
            DepartamentoId = request.DepartamentoId,
            CargoId = request.CargoId,
            NivelEducativoId = request.NivelEducativoId,
            Estado = request.Estado,
            Activo = true,
            EstaActivo = true,
            FechaCreacion = DateTime.UtcNow,
            CreadoPor = "Admin"
        };

        _context.Empleados.Add(empleado);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = empleado.Id }, empleado);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEmpleadoRequest request)
    {
        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado == null) return NotFound();

        empleado.Nombres = request.Nombres ?? empleado.Nombres;
        empleado.Apellidos = request.Apellidos ?? empleado.Apellidos;
        empleado.Email = request.Email ?? empleado.Email;
        empleado.Telefono = request.Telefono ?? empleado.Telefono;
        empleado.Direccion = request.Direccion ?? empleado.Direccion;
        empleado.Salario = request.Salario ?? empleado.Salario;
        empleado.Estado = request.Estado ?? empleado.Estado;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var empleado = await _context.Empleados.FindAsync(id);
        if (empleado == null) return NotFound();

        empleado.EstaActivo = false;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public class CreateEmpleadoRequest
{
    public string NumeroDocumento { get; set; }
    public string TipoDocumento { get; set; }
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public string Email { get; set; }
    public string Telefono { get; set; }
    public string Direccion { get; set; }
    public string CodigoEmpleado { get; set; }
    public DateTime FechaIngreso { get; set; }
    public decimal Salario { get; set; }
    public string TipoContrato { get; set; }
    public int DepartamentoId { get; set; }
    public int CargoId { get; set; }
    public int NivelEducativoId { get; set; }
    public string Estado { get; set; }
}

public class UpdateEmpleadoRequest
{
    public string? Nombres { get; set; }
    public string? Apellidos { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }
    public decimal? Salario { get; set; }
    public string? Estado { get; set; }
}