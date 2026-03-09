namespace Capstone.api.Reports.Models
{
    // Base report row model shared by multiple report types. Specific report row models inherit
    // these common properties, demonstrating inheritance
    public abstract class BaseReportRow
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
    }
}
