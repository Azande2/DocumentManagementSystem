using System.Threading.Tasks;

namespace DocumentManagementSystem.Services
{
    public class ExportService : IExportService
    {
        public async Task<byte[]> ExportDataAsync()
        {
            // Example: Export data to CSV
            await Task.Delay(100); // Simulate async work
            return System.Text.Encoding.UTF8.GetBytes("Sample CSV Data");
        }
    }
}