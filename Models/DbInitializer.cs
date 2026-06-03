using System.Linq;
using ComputerConfigurator.Models;

namespace ComputerConfigurator.Models
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Перевіряємо, чи база даних вже створена
            context.Database.EnsureCreated();

            // ========== ПРОЦЕСОРИ ==========
            if (!context.CPUs.Any())
            {
                context.CPUs.AddRange(
                    new CPU { Name = "Intel Core i5-12400F", Socket = "LGA1700", Cores = 6, Price = 5200 },
                    new CPU { Name = "Intel Core i7-12700K", Socket = "LGA1700", Cores = 12, Price = 9500 },
                    new CPU { Name = "AMD Ryzen 5 5600X", Socket = "AM4", Cores = 6, Price = 4800 },
                    new CPU { Name = "AMD Ryzen 7 5800X", Socket = "AM4", Cores = 8, Price = 7800 },
                    new CPU { Name = "Intel Core i9-13900K", Socket = "LGA1700", Cores = 24, Price = 22500 },
                    new CPU { Name = "AMD Ryzen 9 7950X", Socket = "AM5", Cores = 16, Price = 23500 }
                );
            }

            // ========== МАТЕРИНСЬКІ ПЛАТИ ==========
            if (!context.Motherboards.Any())
            {
                context.Motherboards.AddRange(
                    new Motherboard { Name = "ASUS PRIME B660M-A", Socket = "LGA1700", FormFactor = "Micro-ATX", Price = 3200 },
                    new Motherboard { Name = "MSI PRO Z690-A", Socket = "LGA1700", FormFactor = "ATX", Price = 4800 },
                    new Motherboard { Name = "Gigabyte B550 AORUS", Socket = "AM4", FormFactor = "ATX", Price = 4200 },
                    new Motherboard { Name = "ASRock B550M Pro4", Socket = "AM4", FormFactor = "Micro-ATX", Price = 2800 },
                    new Motherboard { Name = "ASUS ROG STRIX Z790", Socket = "LGA1700", FormFactor = "ATX", Price = 8500 },
                    new Motherboard { Name = "MSI MAG B650 TOMAHAWK", Socket = "AM5", FormFactor = "ATX", Price = 6200 }
                );
            }

            // ========== ВІДЕОКАРТИ ==========
            if (!context.GPUs.Any())
            {
                context.GPUs.AddRange(
                    new GPU { Name = "NVIDIA RTX 3060", VRAM = 12, Price = 12500 },
                    new GPU { Name = "NVIDIA RTX 4070", VRAM = 12, Price = 22500 },
                    new GPU { Name = "AMD RX 6700 XT", VRAM = 12, Price = 13500 },
                    new GPU { Name = "NVIDIA RTX 4090", VRAM = 24, Price = 65000 },
                    new GPU { Name = "AMD RX 7900 XTX", VRAM = 24, Price = 52000 }
                );
            }

            // ========== ОПЕРАТИВНА ПАМ'ЯТЬ ==========
            if (!context.RAMs.Any())
            {
                context.RAMs.AddRange(
                    new RAM { Name = "Kingston 16GB DDR4", Capacity = 16, Type = "DDR4", Price = 1800 },
                    new RAM { Name = "Corsair 32GB DDR4", Capacity = 32, Type = "DDR4", Price = 3500 },
                    new RAM { Name = "Kingston 16GB DDR5", Capacity = 16, Type = "DDR5", Price = 2400 },
                    new RAM { Name = "Corsair 32GB DDR5", Capacity = 32, Type = "DDR5", Price = 4800 },
                    new RAM { Name = "G.Skill 64GB DDR5", Capacity = 64, Type = "DDR5", Price = 8500 }
                );
            }

            // ========== НАКОПИЧУВАЧІ ==========
            if (!context.Storages.Any())
            {
                context.Storages.AddRange(
                    new Storage { Name = "Samsung 980 1TB NVMe", Capacity = 1024, Type = "SSD", Price = 2800 },
                    new Storage { Name = "WD Blue 500GB SSD", Capacity = 512, Type = "SSD", Price = 1500 },
                    new Storage { Name = "Kingston 2TB NVMe", Capacity = 2048, Type = "SSD", Price = 5200 }
                );
            }

            // ========== БЛОКИ ЖИВЛЕННЯ ==========
            if (!context.PowerSupplies.Any())
            {
                context.PowerSupplies.AddRange(
                    new PowerSupply { Name = "Corsair 650W", Wattage = 650, Efficiency = "Bronze", Price = 2100 },
                    new PowerSupply { Name = "Seasonic 750W", Wattage = 750, Efficiency = "Gold", Price = 4200 },
                    new PowerSupply { Name = "Be Quiet 850W", Wattage = 850, Efficiency = "Gold", Price = 5800 },
                    new PowerSupply { Name = "Corsair 1000W", Wattage = 1000, Efficiency = "Platinum", Price = 9500 }
                );
            }

            // ========== КОРПУСИ ==========
            if (!context.Cases.Any())
            {
                context.Cases.AddRange(
                    new Case { Name = "Deepcool MATREXX 40", FormFactor = "Micro-ATX", Price = 1200 },
                    new Case { Name = "Fractal Design Meshify C", FormFactor = "ATX", Price = 3200 },
                    new Case { Name = "Corsair 4000D", FormFactor = "ATX", Price = 2800 },
                    new Case { Name = "NZXT H510", FormFactor = "ATX", Price = 3500 }
                );
            }

            context.SaveChanges();
        }
    }
}