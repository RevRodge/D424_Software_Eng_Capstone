namespace Capstone.api.Models
{
    public class Country
    {
        // TODO: specify attributes better
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;

        public string Region { get; set; } = string.Empty;

        public long Population { get; set; }

        public decimal Gdp { get; set; }

    }
}
