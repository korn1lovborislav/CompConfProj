using ComputerConfigurator.Models;
using ComputerConfigurator.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComputerConfigurator.Controllers
{
    public class ConfiguratorController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CompatibilityService _compatibilityService;

        public ConfiguratorController(ApplicationDbContext context, CompatibilityService compatibilityService)
        {
            _context = context;
            _compatibilityService = compatibilityService;
        }

        // Головна сторінка – вибір компонентів
        public async Task<IActionResult> Index()
        {
            var model = new Configuration
            {
                CPUs = await _context.CPUs.ToListAsync(),
                Motherboards = await _context.Motherboards.ToListAsync(),
                GPUs = await _context.GPUs.ToListAsync(),
                RAMs = await _context.RAMs.ToListAsync(),
                Storages = await _context.Storages.ToListAsync(),
                PowerSupplies = await _context.PowerSupplies.ToListAsync(),
                Cases = await _context.Cases.ToListAsync()
            };
            return View(model);
        }

        // Збереження обраної конфігурації
        [HttpPost]
        public async Task<IActionResult> SaveConfiguration(int cpuId, int mbId, int gpuId, int ramId, int storageId, int psuId, int caseId)
        {
            var config = new Configuration
            {
                CPU = await _context.CPUs.FindAsync(cpuId),
                Motherboard = await _context.Motherboards.FindAsync(mbId),
                GPU = await _context.GPUs.FindAsync(gpuId),
                RAM = await _context.RAMs.FindAsync(ramId),
                Storage = await _context.Storages.FindAsync(storageId),
                PowerSupply = await _context.PowerSupplies.FindAsync(psuId),
                Case = await _context.Cases.FindAsync(caseId),
                CreatedAt = DateTime.Now
            };

            _context.Configurations.Add(config);
            await _context.SaveChangesAsync();

            return RedirectToAction("ViewConfiguration", new { id = config.Id });
        }

        // Перегляд збереженої конфігурації
        public async Task<IActionResult> ViewConfiguration(int id)
        {
            var config = await _context.Configurations
                .Include(c => c.CPU)
                .Include(c => c.Motherboard)
                .Include(c => c.GPU)
                .Include(c => c.RAM)
                .Include(c => c.Storage)
                .Include(c => c.PowerSupply)
                .Include(c => c.Case)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (config == null) return NotFound();

            var errors = _compatibilityService.GetCompatibilityErrors(config);
            ViewBag.Errors = errors;

            return View(config);
        }
    }
}