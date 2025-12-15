namespace TalentoPlus.Domain.Interfaces.Services
{
    public interface IAiService
    {
        Task<string> ProcessNaturalLanguageQueryAsync(string query);
        Task<string> GetDashboardInsightsAsync();
    }
}