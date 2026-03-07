namespace Capstone.api.Dtos
{
    // forms update requests for PUT
    public class UpdateCountryRequest
    {
        public int ReadinessScore { get; set; }
        public string RiskLevel { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
    }
}
