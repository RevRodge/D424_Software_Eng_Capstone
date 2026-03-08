using Capstone.api.Data;
using Capstone.api.Dtos;
using Capstone.api.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone.api.Services
{
    public class CountryService
    {
        private readonly AppDbContext _db;

        public CountryService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Country>> GetAllAsync()
        {
            return await _db.Countries
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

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

        // handles country deletes from db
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
    }
}
