namespace Capstone.api.Reports
{
    // Common interface for report generation.Multiple implementations use the same contract,
    // which demonstrates polymorphism in the report generation layer
    public interface IReportGenerator<T>
    {
        Task<T> GenerateAsync();
    }
}
