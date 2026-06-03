using System;
using System.Collections.Generic;

namespace ComputerConfigurator.Models
{
    public class Configuration
    {
        public int Id { get; set; }

        // IDs вибраних компонентів
        public int? CPUId { get; set; }
        public int? MotherboardId { get; set; }
        public int? GPUId { get; set; }
        public int? RAMId { get; set; }
        public int? StorageId { get; set; }
        public int? PowerSupplyId { get; set; }
        public int? CaseId { get; set; }

        // Навігаційні властивості (для Entity Framework)
        public CPU? CPU { get; set; }
        public Motherboard? Motherboard { get; set; }
        public GPU? GPU { get; set; }
        public RAM? RAM { get; set; }
        public Storage? Storage { get; set; }
        public PowerSupply? PowerSupply { get; set; }
        public Case? Case { get; set; }

        // СПИСКИ для відображення у формах (додай ці рядки!)
        public List<CPU> CPUs { get; set; } = new();
        public List<Motherboard> Motherboards { get; set; } = new();
        public List<GPU> GPUs { get; set; } = new();
        public List<RAM> RAMs { get; set; } = new();
        public List<Storage> Storages { get; set; } = new();
        public List<PowerSupply> PowerSupplies { get; set; } = new();
        public List<Case> Cases { get; set; } = new();

        // Загальна вартість
        public decimal TotalPrice => (CPU?.Price ?? 0) +
                                     (Motherboard?.Price ?? 0) +
                                     (GPU?.Price ?? 0) +
                                     (RAM?.Price ?? 0) +
                                     (Storage?.Price ?? 0) +
                                     (PowerSupply?.Price ?? 0) +
                                     (Case?.Price ?? 0);

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}