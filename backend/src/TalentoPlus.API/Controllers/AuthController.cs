using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TalentoPlus.Infrastructure.Data;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var empleado = await _context.Empleados
            .FirstOrDefaultAsync(e => e.NumeroDocumento == request.NumeroDocumento 
                                   && e.Email == request.Email);

        if (empleado == null || !empleado.Activo)
            return Unauthorized("Credenciales inválidas");

        var token = GenerateJwtToken(empleado);
        return Ok(new { 
            Token = token, 
            EmpleadoId = empleado.Id,
            Email = empleado.Email,
            NombreCompleto = $"{empleado.Nombres} {empleado.Apellidos}"
        });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var existe = await _context.Empleados
            .AnyAsync(e => e.NumeroDocumento == request.NumeroDocumento 
                        || e.Email == request.Email);

        if (existe) return BadRequest("Ya existe un empleado");

        var empleado = new TalentoPlus.Domain.Entities.Empleado
        {
            NumeroDocumento = request.NumeroDocumento,
            TipoDocumento = request.TipoDocumento,
            Nombres = request.Nombres,
            Apellidos = request.Apellidos,
            Email = request.Email,
            Telefono = request.Telefono,
            DepartamentoId = request.DepartamentoId,
            CargoId = request.CargoId,
            NivelEducativoId = request.NivelEducativoId,
            Estado = "Inactivo",
            Activo = false,
            EstaActivo = true,
            FechaCreacion = DateTime.UtcNow,
            CreadoPor = "System"
        };

        _context.Empleados.Add(empleado);
        await _context.SaveChangesAsync();

        return Ok(new { Success = true, Message = "Registro exitoso" });
    }

    private string GenerateJwtToken(TalentoPlus.Domain.Entities.Empleado empleado)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            _configuration["Jwt:Key"] ?? "DefaultKey"));
        
        var token = new JwtSecurityToken(
            claims: new[]
            {
                new Claim("sub", empleado.Id.ToString()),
                new Claim("email", empleado.Email)
            },
            expires: DateTime.UtcNow.AddHours(24),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public class LoginRequest
{
    public string NumeroDocumento { get; set; }
    public string Email { get; set; }
}

public class RegisterRequest
{
    public string NumeroDocumento { get; set; }
    public string TipoDocumento { get; set; }
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public string Email { get; set; }
    public string Telefono { get; set; }
    public int DepartamentoId { get; set; }
    public int CargoId { get; set; }
    public int NivelEducativoId { get; set; }
}