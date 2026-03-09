using Capstone.api.Data;
using Capstone.api.Reports.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone.api.Reports
{
    // Encapsulates the business logic required to generate the Market Readiness Report
    public class MarketReadinessReportGenerator : IReportGenerator<ReportResult<MarketReadinessReportRow>>
    {
        private readonly AppDbContext _db;

        public MarketReadinessReportGenerator(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ReportResult<MarketReadinessReportRow>> GenerateAsync()
        {
            var rows = await _db.Countries
                .OrderByDescending(c => c.ReadinessScore)
                .Select(c => new MarketReadinessReportRow
                {
                    Code = c.Code,
                    Name = c.Name,
                    Region = c.Region,
                    ReadinessScore = c.ReadinessScore,
                    RiskLevel = c.RiskLevel,
                    Status = c.Status,
                    LastReviewedUtc = c.LastReviewedUtc
                })
                .ToListAsync();

            return new ReportResult<MarketReadinessReportRow>
            {
                Title = "Market Readiness Report",
                GeneratedAtUtc = DateTime.UtcNow,
                Rows = rows
            };
        }
    }
}
