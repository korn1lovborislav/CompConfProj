namespace ComputerConfigurator.Models
{
    public class PowerSupply
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Wattage { get; set; }
        public string Efficiency { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}