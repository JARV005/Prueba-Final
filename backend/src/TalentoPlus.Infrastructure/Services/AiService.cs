using System.Threading.Tasks;
using TalentoPlus.Domain.Interfaces.Services;

namespace TalentoPlus.Infrastructure.Services
{
    public class AiService : IAiService
    {
        public async Task<string> ProcessQueryAsync(string query, object context)
        {
            // Para la prueba, respuestas simples
            return await Task.FromResult($"Respuesta para: {query}");
        }

        public Task<string> ProcessNaturalLanguageQueryAsync(string query)
        {
            throw new System.NotImplementedException();
        }

        public Task<string> GetDashboardInsightsAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}