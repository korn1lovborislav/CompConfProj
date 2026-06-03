namespace ComputerConfigurator.Models
{
    public class GPU
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int VRAM { get; set; }
        public decimal Price { get; set; }
    }
}