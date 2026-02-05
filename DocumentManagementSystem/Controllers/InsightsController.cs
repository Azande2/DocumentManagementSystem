using Microsoft.AspNetCore.Mvc;
using DocumentManagementSystem.Services;
using System.Threading.Tasks;

namespace DocumentManagementSystem.Controllers
{
    public class InsightsController : Controller
    {
        private readonly IInsightsService _insightsService;

        public InsightsController(IInsightsService insightsService)
        {
            _insightsService = insightsService;
        }

        [HttpGet]
        public async Task<IActionResult> ViewInsights()
        {
            var insights = await _insightsService.GenerateInsightsAsync();
            return View("Insights", insights);
        }
    }
}