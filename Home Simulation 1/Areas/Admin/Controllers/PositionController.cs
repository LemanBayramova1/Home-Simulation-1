using Home_Simulation_1.Areas.Admin.ViewModels.Position;
using Home_Simulation_1.DAL;
using Home_Simulation_1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Home_Simulation_1.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public PositionController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Position> positions = await _context.Positions.ToListAsync();
            return View(positions);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreatePositionVm createVM)
        {
            Position position = new Position()
            {
                Name = createVM.Name,
            };
            if (!ModelState.IsValid) return View(createVM);
            await _context.Positions.AddAsync(position);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int? id)
        {
            Position position = await _context.Positions.FirstOrDefaultAsync(e => e.Id == id);
            UpdatePositionVm updateVM = new UpdatePositionVm()
            {
                Name = position.Name
            };
            return View(updateVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdatePositionVm updateVM)
        {
            if (!ModelState.IsValid) return View(updateVM);
            Position position = await _context.Positions.FindAsync(updateVM.Id);
            position.Name = updateVM.Name;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            Position position = await _context.Positions.FindAsync(id);
            position.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            Position position = await _context.Positions.FindAsync(id);
            position.IsDeleted = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
