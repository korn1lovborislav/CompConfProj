namespace ComputerConfigurator.Models
{
    public class CPU
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Socket { get; set; } = string.Empty;
        public int Cores { get; set; }
        public decimal Price { get; set; }
    }
}