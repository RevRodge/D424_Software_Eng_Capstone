namespace Capstone.api.Reports
{
    //POLYMORPHISM: Different report gens use the same interface
    // allowing multiple different reports to be produced
    public interface IReportGenerator<T>
    {
        Task<T> GenerateAsync();
    }
}
