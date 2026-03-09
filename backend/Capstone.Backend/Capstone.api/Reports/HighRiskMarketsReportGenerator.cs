using Capstone.api.Data;
using Capstone.api.Reports.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone.api.Reports
{
    // Encapsulates the business logic required to generate the High Risk Markets Report.
    public class HighRiskMarketsReportGenerator : IReportGenerator<ReportResult<HighRiskMarketsReportRow>>
    {
        private readonly AppDbContext _db;

        public HighRiskMarketsReportGenerator(AppDbContext db)
        {
            _db = db;
        }

        public async Task<ReportResult<HighRiskMarketsReportRow>> GenerateAsync()
        {
            var rows = await _db.Countries
                .Where(c => c.RiskLevel == "High")
                .OrderBy(c => c.Name)
                .Select(c => new HighRiskMarketsReportRow
                {
                    Code = c.Code,
                    Name = c.Name,
                    Region = c.Region,
                    RiskLevel = c.RiskLevel,
                    Status = c.Status,
                    Notes = c.Notes,
                    LastReviewedUtc = c.LastReviewedUtc
                })
                .ToListAsync();

            return new ReportResult<HighRiskMarketsReportRow>
            {
                Title = "High Risk Markets Report",
                GeneratedAtUtc = DateTime.UtcNow,
                Rows = rows
            };
        }
    }
}