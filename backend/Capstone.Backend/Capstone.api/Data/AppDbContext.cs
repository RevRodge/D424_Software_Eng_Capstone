using Capstone.api.Models;
using Microsoft.EntityFrameworkCore;

namespace Capstone.api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        // Stores country records in the database
        public DbSet<Country> Countries { get; set; }

        // Configures model constraints and migration-based seed data.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Country>()
                .HasIndex(c => c.Code)
                .IsUnique();

            modelBuilder.Entity<Country>().HasData(
                new Country { Id = 1, Code = "US", Name = "United States", Region = "North America", Population = 331000000, Gdp = 27000000000000m, ReadinessScore = 85, RiskLevel = "Low", Status = "Shortlisted", Notes = "Large established market with strong purchasing power.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 2, Code = "CA", Name = "Canada", Region = "North America", Population = 40000000, Gdp = 2100000000000m, ReadinessScore = 82, RiskLevel = "Low", Status = "Shortlisted", Notes = "Stable regulatory environment and strong trade ties.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 3, Code = "MX", Name = "Mexico", Region = "North America", Population = 129000000, Gdp = 1600000000000m, ReadinessScore = 70, RiskLevel = "Medium", Status = "Researching", Notes = "Large consumer base but regulatory complexity.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 4, Code = "GB", Name = "United Kingdom", Region = "Europe", Population = 67000000, Gdp = 3200000000000m, ReadinessScore = 88, RiskLevel = "Low", Status = "Shortlisted", Notes = "High GDP and established distribution infrastructure.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 5, Code = "DE", Name = "Germany", Region = "Europe", Population = 83000000, Gdp = 4500000000000m, ReadinessScore = 90, RiskLevel = "Low", Status = "Approved", Notes = "Strong industrial sector and logistics networks.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 6, Code = "FR", Name = "France", Region = "Europe", Population = 65000000, Gdp = 3000000000000m, ReadinessScore = 84, RiskLevel = "Low", Status = "Shortlisted", Notes = "High purchasing power and developed market.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 7, Code = "ES", Name = "Spain", Region = "Europe", Population = 48000000, Gdp = 1500000000000m, ReadinessScore = 78, RiskLevel = "Low", Status = "Researching", Notes = "Growing consumer demand in several sectors.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 8, Code = "IT", Name = "Italy", Region = "Europe", Population = 59000000, Gdp = 2200000000000m, ReadinessScore = 76, RiskLevel = "Medium", Status = "Researching", Notes = "Large economy but regional regulatory variation.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 9, Code = "NL", Name = "Netherlands", Region = "Europe", Population = 17500000, Gdp = 1000000000000m, ReadinessScore = 91, RiskLevel = "Low", Status = "Approved", Notes = "Major European logistics hub.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 10, Code = "SE", Name = "Sweden", Region = "Europe", Population = 10500000, Gdp = 600000000000m, ReadinessScore = 87, RiskLevel = "Low", Status = "Shortlisted", Notes = "Strong innovation economy and infrastructure.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 11, Code = "JP", Name = "Japan", Region = "Asia", Population = 123000000, Gdp = 4200000000000m, ReadinessScore = 92, RiskLevel = "Low", Status = "Approved", Notes = "Advanced economy and strong technology adoption.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 12, Code = "KR", Name = "South Korea", Region = "Asia", Population = 52000000, Gdp = 1700000000000m, ReadinessScore = 89, RiskLevel = "Low", Status = "Shortlisted", Notes = "Highly connected market with strong infrastructure.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 13, Code = "IN", Name = "India", Region = "Asia", Population = 1420000000, Gdp = 3500000000000m, ReadinessScore = 75, RiskLevel = "Medium", Status = "Researching", Notes = "Massive population but regulatory hurdles.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 14, Code = "SG", Name = "Singapore", Region = "Asia", Population = 5900000, Gdp = 460000000000m, ReadinessScore = 95, RiskLevel = "Low", Status = "Approved", Notes = "Extremely business-friendly regulatory environment.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 15, Code = "AU", Name = "Australia", Region = "Oceania", Population = 26000000, Gdp = 1700000000000m, ReadinessScore = 83, RiskLevel = "Low", Status = "Shortlisted", Notes = "Stable economy and favorable regulatory climate.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 16, Code = "BR", Name = "Brazil", Region = "South America", Population = 203000000, Gdp = 2100000000000m, ReadinessScore = 72, RiskLevel = "Medium", Status = "Researching", Notes = "Large consumer base with economic volatility.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 17, Code = "AR", Name = "Argentina", Region = "South America", Population = 45000000, Gdp = 600000000000m, ReadinessScore = 65, RiskLevel = "High", Status = "OnHold", Notes = "Economic instability increases investment risk.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 18, Code = "CL", Name = "Chile", Region = "South America", Population = 19000000, Gdp = 300000000000m, ReadinessScore = 80, RiskLevel = "Low", Status = "Shortlisted", Notes = "Stable economy with strong trade partnerships.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 19, Code = "ZA", Name = "South Africa", Region = "Africa", Population = 60000000, Gdp = 400000000000m, ReadinessScore = 68, RiskLevel = "Medium", Status = "Researching", Notes = "Gateway market for the African region.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Country { Id = 20, Code = "EG", Name = "Egypt", Region = "Africa", Population = 110000000, Gdp = 470000000000m, ReadinessScore = 66, RiskLevel = "Medium", Status = "Researching", Notes = "Large population but infrastructure challenges.", LastReviewedUtc = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc) }
            );
        }
    }

}
