using Altamarina.Repositories;
using Altamarina.Services;
using Microsoft.AspNetCore.Mvc;

namespace Altamarina.Controllers
{
    [ApiController]
    [Route("api/reportes")]
    public class ReportesController : ControllerBase
    {
        private readonly IReporteRepository _service;

        public ReportesController(IReporteRepository service) =>_service = service;
        
        [HttpGet("mttr")]
        public async Task<IActionResult> GetMttr()
        {
            var result = await _service.GetMttrAsync();
            return Ok(result);
        }


        [HttpGet("top3-aplicaciones")]
        public async Task<IActionResult> GetTopApplications()
        {
            var result = await _service.GetTopApplicationsAsync();
            return Ok(result);
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var result = await _service.GetDashboardAsync();
            return Ok(result);
        }
    }
}
