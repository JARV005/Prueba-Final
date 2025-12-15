using System.Threading.Tasks;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Domain.Interfaces.Services;

namespace TalentoPlus.Infrastructure.Services
{
    public class PdfService : IPdfService
    {
        public PdfService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public async Task<byte[]> GenerateEmployeePdfAsync(Empleado empleado)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    
                    page.Header()
                        .Text("HOJA DE VIDA")
                        .SemiBold().FontSize(20);
                    
                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(col =>
                        {
                            col.Item().Text($"Nombre: {empleado.Nombres} {empleado.Apellidos}");
                            col.Item().Text($"Email: {empleado.Email}");
                            col.Item().Text($"Teléfono: {empleado.Telefono}");
                            col.Item().Text($"Estado: {empleado.Estado}");
                        });
                });
            });

            return await Task.FromResult(document.GeneratePdf());
        }

        public Task<byte[]> GenerateEmployeePdfAsync(int employeeId)
        {
            throw new System.NotImplementedException();
        }

        public Task<byte[]> GenerateEmployeeResumeAsync(int employeeId)
        {
            throw new System.NotImplementedException();
        }
    }
}