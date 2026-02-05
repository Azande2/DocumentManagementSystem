using System.Threading.Tasks;

namespace DocumentManagementSystem.Services
{
    public interface IExportService
    {
        Task<byte[]> ExportDataAsync();
    }
}