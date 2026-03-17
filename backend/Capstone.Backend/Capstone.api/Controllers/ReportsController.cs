using Capstone.api.Reports;
using Capstone.api.Reports.Models;
using Microsoft.AspNetCore.Mvc;

namespace Capstone.api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportGenerator<ReportResult<MarketReadinessReportRow>> _marketReadinessReportGenerator;
        private readonly IReportGenerator<ReportResult<HighRiskMarketsReportRow>> _highRiskMarketsReportGenerator;
        //both reports call a shared interface
        public ReportsController(
            IReportGenerator<ReportResult<MarketReadinessReportRow>> marketReadinessReportGenerator,
            IReportGenerator<ReportResult<HighRiskMarketsReportRow>> highRiskMarketsReportGenerator)
        {
            _marketReadinessReportGenerator = marketReadinessReportGenerator;
            _highRiskMarketsReportGenerator = highRiskMarketsReportGenerator;
        }
        //REPORTS: Generates report sorted from highest Market readiness to lowest
        [HttpGet("market-readiness")]
        public async Task<ActionResult<ReportResult<MarketReadinessReportRow>>> GetMarketReadinessReport()
        {
            var report = await _marketReadinessReportGenerator.GenerateAsync();
            return Ok(report);
        }
        //REPORTS: generates report using all countries where risk level is "High", sorted by alpha
        [HttpGet("high-risk")]
        public async Task<ActionResult<ReportResult<HighRiskMarketsReportRow>>> GetHighRiskMarketsReport()
        {
            var report = await _highRiskMarketsReportGenerator.GenerateAsync();
            return Ok(report);
        }
    }
}
