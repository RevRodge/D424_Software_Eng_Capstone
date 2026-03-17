using Capstone.api.Models;
using Capstone.api.Reports;
using Xunit;

namespace Capstone.Tests;

// UNIT TESTS: tests for backend report generation logic
public class HighRiskMarketsReportGeneratorTests
{
    [Fact]
    public async Task GenerateAsync_ShouldOnlyReturnHighRiskCountries()
    {
        var db = TestDbFactory.Create();

        db.Countries.Add(new Country
        {
            Code = "AR",
            Name = "Argentina",
            Region = "South America",
            Population = 45000000,
            Gdp = 600000000000,
            ReadinessScore = 65,
            RiskLevel = "High",
            Status = "OnHold",
            Notes = "Economic instability",
            LastReviewedUtc = DateTime.UtcNow
        });

        db.Countries.Add(new Country
        {
            Code = "CA",
            Name = "Canada",
            Region = "North America",
            Population = 40000000,
            Gdp = 2100000000000,
            ReadinessScore = 82,
            RiskLevel = "Low",
            Status = "Shortlisted",
            Notes = "Stable market",
            LastReviewedUtc = DateTime.UtcNow
        });

        await db.SaveChangesAsync();

        var generator = new HighRiskMarketsReportGenerator(db);
        var report = await generator.GenerateAsync();

        Assert.Equal("High Risk Markets Report", report.Title);
        Assert.Single(report.Rows);
        Assert.Equal("AR", report.Rows[0].Code);
    }
}
