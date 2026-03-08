namespace Capstone.api.Dtos
{
    public class CreateCountryRequest
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;

        public long Population { get; set; }
        public decimal Gdp { get; set; }

        public int ReadinessScore { get; set; }
        public string RiskLevel { get; set; } = "Low";
        public string Status { get; set; } = "Researching";

        public string Notes { get; set; } = string.Empty;
    }
}
