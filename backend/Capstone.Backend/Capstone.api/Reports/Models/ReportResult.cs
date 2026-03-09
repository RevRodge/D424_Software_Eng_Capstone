namespace Capstone.api.Reports.Models
{
    public class ReportResult<T>
    {
        public string Title { get; set; } = string.Empty;
        public DateTime GeneratedAtUtc { get; set; }
        public List<T> Rows { get; set; } = new();
    }
}
