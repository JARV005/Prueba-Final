using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TalentoPlus.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Registra repositorios directamente
builder.Services.AddScoped<TalentoPlus.Infrastructure.Repositories.EmpleadoRepository>();
builder.Services.AddScoped<TalentoPlus.Infrastructure.Repositories.DepartamentoRepository>();
builder.Services.AddScoped<TalentoPlus.Infrastructure.Repositories.CargoRepository>();
builder.Services.AddScoped<TalentoPlus.Infrastructure.Repositories.NivelEducativoRepository>();

// 3. JWT
var jwtKey = builder.Configuration["Jwt:Key"] ?? "DefaultKey123456789012345678901234567890";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true
        };
    });

// 4. Controllers
builder.Services.AddControllers();

// 5. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();