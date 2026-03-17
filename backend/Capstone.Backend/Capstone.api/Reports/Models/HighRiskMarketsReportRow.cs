namespace Capstone.api.Reports.Models
{
    //INHERITANCE: Reuses shared report fields from BaseReportRow and adds table-specific columns
    public class HighRiskMarketsReportRow : BaseReportRow
    {
        public string RiskLevel { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public DateTime LastReviewedUtc { get; set; }
    
    }
}
