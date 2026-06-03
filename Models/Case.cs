namespace ComputerConfigurator.Models
{
    public class Case
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string FormFactor { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}