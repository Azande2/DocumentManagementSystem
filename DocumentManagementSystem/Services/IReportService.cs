using System.Threading.Tasks;

namespace DocumentManagementSystem.Services
{
    public interface IReportService
    {
        Task<byte[]> GenerateReportAsync();
    }
}