using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TalentoPlus.Domain.Interfaces.Repositories;
using TalentoPlus.Domain.Interfaces.Services;
using TalentoPlus.Infrastructure.Data;
using TalentoPlus.Infrastructure.Repositories;
using TalentoPlus.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace TalentoPlus.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, 
            IConfiguration configuration)
        {
            // Database
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            // Repositories
            services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
            services.AddScoped<IDepartamentoRepository, DepartamentoRepository>();
            services.AddScoped<ICargoRepository, CargoRepository>();
            services.AddScoped<INivelEducativoRepository, NivelEducativoRepository>();

            // Services
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IPdfService, PdfService>();
            // services.AddScoped<IExcelService, ExcelService>();
            services.AddScoped<IAiService, AiService>();

            return services;
        }
    }
}