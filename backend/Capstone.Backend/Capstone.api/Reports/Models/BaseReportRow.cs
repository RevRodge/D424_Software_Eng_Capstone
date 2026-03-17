namespace Capstone.api.Reports.Models
{
    // INHERITANCE: Base report row model shared by multiple report types.
    // Specific report row models then share these common properties
    public abstract class BaseReportRow
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
    }
}
