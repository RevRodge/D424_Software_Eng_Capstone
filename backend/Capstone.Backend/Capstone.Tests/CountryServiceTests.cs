using Capstone.api.Dtos;
using Capstone.api.Services;
using Xunit;

namespace Capstone.Tests;
// UNIT TESTS: tests for CountryService business logic/validation rules
public class CountryServiceTests
{
    [Fact]
    public async Task CreateAsync_ShouldSucceed_WhenRequestIsValid()
    {
        var db = TestDbFactory.Create();
        var service = new CountryService(db);

        var request = new CreateCountryRequest
        {
            Code = "US",
            Name = "United States",
            Region = "North America",
            Population = 331000000,
            Gdp = 27000000000000,
            ReadinessScore = 85,
            RiskLevel = "Low",
            Status = "Shortlisted",
            Notes = "Strong baseline market."
        };

        var result = await service.CreateAsync(request);

        Assert.True(result.Success);
        Assert.NotNull(result.Country);
        Assert.Equal("US", result.Country!.Code);
    }

    [Fact]
    public async Task CreateAsync_ShouldFail_WhenCodeAlreadyExists()
    {
        var db = TestDbFactory.Create();
        var service = new CountryService(db);

        await service.CreateAsync(new CreateCountryRequest
        {
            Code = "US",
            Name = "United States",
            Region = "North America",
            Population = 331000000,
            Gdp = 27000000000000,
            ReadinessScore = 85,
            RiskLevel = "Low",
            Status = "Shortlisted",
            Notes = "Seed record"
        });

        var duplicate = await service.CreateAsync(new CreateCountryRequest
        {
            Code = "US",
            Name = "United States Duplicate",
            Region = "North America",
            Population = 331000000,
            Gdp = 27000000000000,
            ReadinessScore = 80,
            RiskLevel = "Low",
            Status = "Researching",
            Notes = "Duplicate"
        });

        Assert.False(duplicate.Success);
        Assert.Equal("Country with this code already exists.", duplicate.Error);
    }

    [Fact]
    public async Task UpdateAsync_ShouldFail_WhenReadinessScoreIsInvalid()
    {
        var db = TestDbFactory.Create();
        var service = new CountryService(db);

        await service.CreateAsync(new CreateCountryRequest
        {
            Code = "CA",
            Name = "Canada",
            Region = "North America",
            Population = 40000000,
            Gdp = 2100000000000,
            ReadinessScore = 82,
            RiskLevel = "Low",
            Status = "Shortlisted",
            Notes = "Initial"
        });

        var result = await service.UpdateAsync("CA", new UpdateCountryRequest
        {
            ReadinessScore = 150,
            RiskLevel = "Low",
            Status = "Approved",
            Notes = "Invalid score test"
        });

        Assert.False(result.Success);
        Assert.Equal("Readiness score must be between 0 and 100.", result.Error);
    }
}
