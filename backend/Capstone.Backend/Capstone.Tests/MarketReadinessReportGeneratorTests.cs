using Capstone.api.Models;
using Capstone.api.Reports;
using Xunit;

namespace Capstone.Tests;
// UNIT TESTS: test for backend report generation logic
public class MarketReadinessReportGeneratorTests
{
    [Fact]
    public async Task GenerateAsync_ShouldReturnRowsAndTitle()
    {
        var db = TestDbFactory.Create();

        db.Countries.Add(new Country
        {
            Code = "DE",
            Name = "Germany",
            Region = "Europe",
            Population = 83000000,
            Gdp = 4500000000000,
            ReadinessScore = 90,
            RiskLevel = "Low",
            Status = "Approved",
            Notes = "Strong market",
            LastReviewedUtc = DateTime.UtcNow
        });

        await db.SaveChangesAsync();

        var generator = new MarketReadinessReportGenerator(db);
        var report = await generator.GenerateAsync();

        Assert.Equal("Market Readiness Report", report.Title);
        Assert.NotEmpty(report.Rows);
        Assert.Equal("DE", report.Rows[0].Code);
    }
}
