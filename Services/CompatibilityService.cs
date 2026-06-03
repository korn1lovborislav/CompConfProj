using ComputerConfigurator.Models;

namespace ComputerConfigurator.Services
{
    public class CompatibilityService
    {
        public bool IsCompatible(CPU cpu, Motherboard mb)
        {
            if (cpu == null || mb == null) return false;
            return cpu.Socket == mb.Socket;
        }

        public bool IsCompatible(Motherboard mb, Case computerCase)
        {
            if (mb == null || computerCase == null) return false;
            return mb.FormFactor == computerCase.FormFactor;
        }

        public List<string> GetCompatibilityErrors(Configuration config)
        {
            var errors = new List<string>();

            if (config.CPU != null && config.Motherboard != null)
            {
                if (!IsCompatible(config.CPU, config.Motherboard))
                    errors.Add($"Процесор {config.CPU.Name} не сумісний з материнською платою {config.Motherboard.Name}");
            }

            if (config.Motherboard != null && config.Case != null)
            {
                if (!IsCompatible(config.Motherboard, config.Case))
                    errors.Add($"Материнська плата {config.Motherboard.Name} не сумісна з корпусом {config.Case.Name}");
            }

            return errors;
        }

        public bool IsFullyCompatible(Configuration config)
        {
            return GetCompatibilityErrors(config).Count == 0;
        }
    }
}