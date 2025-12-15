using Microsoft.Extensions.DependencyInjection;

namespace TalentoPlus.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // // SOLO registra lo que SÍ tienes y funciona
            //
            // // Auth - estos SÍ los tienes
            // services.AddScoped<TalentoPlus.Application.UseCases.Auth.LoginUseCase>();
            // services.AddScoped<TalentoPlus.Application.UseCases.Auth.RegisterEmpleadoUseCase>();
            //
            // // Dashboard - estos SÍ los tienes
            // services.AddScoped<TalentoPlus.Application.UseCases.Dashboard.GetDashboardStatsUseCase>();
            // services.AddScoped<TalentoPlus.Application.UseCases.Dashboard.ProcessAiQueryUseCase>();
            //
            // // Empleados - estos SÍ los tienes
            // services.AddScoped<TalentoPlus.Application.UseCases.Empleados.GetAllEmpleadosUseCase>();
            // services.AddScoped<TalentoPlus.Application.UseCases.Empleados.GetEmpleadoByIdUseCase>();
            // services.AddScoped<TalentoPlus.Application.UseCases.Empleados.CreateEmpleadoUseCase>();
            // services.AddScoped<TalentoPlus.Application.UseCases.Empleados.GetCurrentEmpleadoUseCase>();
            //
            // COMENTA lo que causa errores:
            // services.AddScoped<TalentoPlus.Application.UseCases.Empleados.UpdateEmpleadoUseCase>();
            // services.AddScoped<TalentoPlus.Application.UseCases.Empleados.DeleteEmpleadoUseCase>();
            // services.AddScoped<TalentoPlus.Application.UseCases.Excel.ImportEmployeesFromExcelUseCase>();
            // services.AddScoped<TalentoPlus.Application.UseCases.Pdf.GenerateEmployeePdfUseCase>();

            return services;
        }
    }
}