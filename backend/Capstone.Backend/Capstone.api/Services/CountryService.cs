using Capstone.api.Data;
using Capstone.api.Dtos;
using Capstone.api.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;

namespace Capstone.api.Services
{
    // CountryService encapsulates all business logic and db operations related to Country entities.
    // Controllers interact with this service instead of directly accessing the database.
    // keeps all my validation rules and data manipulation centralized and easier to maintain
    public class CountryService
    {
        // ef core db context used for all country data operations
        private readonly AppDbContext _db;

        public CountryService(AppDbContext db)
        {
            _db = db;
        }
        // retrieves all countries ordered by name for display in the dashboard
        public async Task<List<Country>> GetAllAsync()
        {
            return await _db.Countries
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
        //retrieves a single country by its ISO-style code
        public async Task<Country?> GetByCodeAsync(string code)
        {
            var cleaned = code.Trim().ToUpperInvariant();

            return await _db.Countries
                .FirstOrDefaultAsync(c => c.Code == cleaned);
        }
        // handles updates to country profiles, including validating input 
        public async Task<(bool Success, string? Error, Country? Country)> UpdateAsync(string code, UpdateCountryRequest request)
        {
            var cleaned = code.Trim().ToUpperInvariant();

            var country = await _db.Countries
                .FirstOrDefaultAsync(c => c.Code == cleaned);
            
            if (country == null)
                return (false, "Country not found.", null);

            if (request.ReadinessScore < 0 || request.ReadinessScore > 100)
                return (false, "Readiness score must be between 0 and 100.", null);

            var allowedRiskLevels = new[] { "Low", "Medium", "High" };
            if (!allowedRiskLevels.Contains(request.RiskLevel))
                return (false, "Risk level must be Low, Medium, or High.", null);

            var allowedStatuses = new[] { "Researching", "Shortlisted", "Approved", "OnHold" };
            if (!allowedStatuses.Contains(request.Status))
                return (false, "Status must be Researching, Shortlisted, Approved, or OnHold.", null);

            if (request.Notes.Length > 1000)
                return (false, "Notes must be 1000 characters or fewer.", null);

            country.ReadinessScore = request.ReadinessScore;
            country.RiskLevel = request.RiskLevel;
            country.Status = request.Status;
            country.Notes = request.Notes;
            country.LastReviewedUtc = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            return (true, null, country);
        }

        // Removes Country record from the db if it exists
        //handles the lookup and deletion to keep controller logic minimal
        public async Task<(bool Success, string? Error)> DeleteAsync(string code)
        {
            var cleaned = code.Trim().ToUpperInvariant();

            var country = await _db.Countries
                .FirstOrDefaultAsync(c => c.Code == cleaned);

            if (country == null)
                return (false, "Country not found.");

            _db.Countries.Remove(country);
            await _db.SaveChangesAsync();

            return (true, null);
        }
        //creates new country in db after validating the incoming request,
        // enforces business rules like unique country code and valid score ranges
        // before allowing in to the database
        public async Task<(bool Success, string? Error, Country? Country)> CreateAsync(CreateCountryRequest request)
        {
            var code = request.Code.Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(code) || code.Length < 2 || code.Length > 3)
                return (false, "Country code must be 2–3 characters.", null);

            var exists = await _db.Countries.AnyAsync(c => c.Code == code);
            if (exists)
                return (false, "Country with this code already exists.", null);

            if (request.ReadinessScore < 0 || request.ReadinessScore > 100)
                return (false, "Readiness score must be between 0 and 100.", null);

            var allowedRiskLevels = new[] { "Low", "Medium", "High" };
            if (!allowedRiskLevels.Contains(request.RiskLevel))
                return (false, "Risk level must be Low, Medium, or High.", null);

            var allowedStatuses = new[] { "Researching", "Shortlisted", "Approved", "OnHold" };
            if (!allowedStatuses.Contains(request.Status))
                return (false, "Status must be Researching, Shortlisted, Approved, or OnHold.", null);

            var country = new Country
            {
                Code = code,
                Name = request.Name,
                Region = request.Region,
                Population = request.Population,
                Gdp = request.Gdp,
                ReadinessScore = request.ReadinessScore,
                RiskLevel = request.RiskLevel,
                Status = request.Status,
                Notes = request.Notes,
                LastReviewedUtc = DateTime.UtcNow
            };

            _db.Countries.Add(country);
            await _db.SaveChangesAsync();

            return (true, null, country);
        }
    }
}
