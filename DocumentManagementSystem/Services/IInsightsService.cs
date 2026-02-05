using System.Threading.Tasks;

namespace DocumentManagementSystem.Services
{
    public interface IInsightsService
    {
        Task<string> GenerateInsightsAsync();
    }
}