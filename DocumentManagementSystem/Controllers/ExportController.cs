using Microsoft.AspNetCore.Mvc;
using DocumentManagementSystem.Services;
using System.Threading.Tasks;

namespace DocumentManagementSystem.Controllers
{
    public class ExportsController : Controller
    {
        private readonly IExportService _exportService;

        public ExportsController(IExportService exportService)
        {
            _exportService = exportService;
        }

        [HttpGet]
        public async Task<IActionResult> ExportData()
        {
            var exportBytes = await _exportService.ExportDataAsync();
            return File(exportBytes, "text/csv", "Export.csv");
        }
    }
}