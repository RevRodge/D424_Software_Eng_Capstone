namespace Capstone.api.Reports.Models
{
    //INHERITANCE: Reuses shared report fields from BaseReportRow and adds table-specific columns
    public class MarketReadinessReportRow : BaseReportRow
    {
        public int ReadinessScore { get; set; }
        public string RiskLevel { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime LastReviewedUtc { get; set; }

    }
}
