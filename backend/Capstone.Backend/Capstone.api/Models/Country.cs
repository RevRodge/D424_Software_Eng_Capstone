namespace Capstone.api.Models
{
    public class Country
    {

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty; //  iso-2 country code

        public string Region { get; set; } = string.Empty;

        public long Population { get; set; }
        public decimal Gdp { get; set; }

        public int ReadinessScore { get; set; }            // value between 0-100
        public string RiskLevel { get; set; } = "Low";     // either Low, Medium, or High
        public string Status { get; set; } = "Researching"; // one of: Researching/Shortlisted/Approved/OnHold

        public string Notes { get; set; } = string.Empty;

        public DateTime LastReviewedUtc { get; set; } = DateTime.UtcNow;

    }
}
