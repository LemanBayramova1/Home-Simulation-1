using Home_Simulation_1.Areas.Admin.ViewModels.Employee;
using Home_Simulation_1.DAL;
using Home_Simulation_1.Models;
using Home_Simulation_1.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Home_Simulation_1.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        public EmployeeController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<Employee> employees = await _context.Employees
                .Include(e => e.Position)
                .ToListAsync();
            return View(employees);
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Positions = await _context.Positions.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateEmployeeVm employeeVM)
        {
            ViewBag.Positions = await _context.Positions.ToListAsync();

            if (employeeVM.ImageFile is null)
            {
                ModelState.AddModelError("ImageFile", "Please correct the errors and try again");
                return View();
            }
            else
            {
                if (!employeeVM.ImageFile.ContentType.Contains("image/"))
                {
                    ModelState.AddModelError("ImageFile", "ImageFile must be an image");
                    return View();
                }
                if (employeeVM.ImageFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile", "ImageFile size must be 2MB");
                    return View();
                }
            }
            if (!ModelState.IsValid)
            {
                return View();
            }

            Employee employee = new Employee()
            {
                Name = employeeVM.Name,
                Surname = employeeVM.Surname,
                PositionId = employeeVM.PositionId,
                ImageUrl = employeeVM.ImageFile.SaveImage(_env, "uploads/employee"),
            };

            await _context.AddAsync(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            Employee employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            employee.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public async Task<IActionResult> Restore(int? id)
        {
            if (id == null) return NotFound();
            Employee employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();
            employee.IsDeleted = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {
            ViewBag.Positions = await _context.Positions.ToListAsync();


            if (id == null) return NotFound();

            Employee employee = await _context.Employees.FindAsync(id);

            if (employee == null) return NotFound();

            UpdateEmployeeVm employeeVM = new UpdateEmployeeVm()
            {
                Name = employee.Name,
                Surname = employee.Surname,
                PositionId = employee.PositionId,
                ImageUrl = employee.ImageUrl,
            };

            return View(employeeVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateEmployeeVm employeeVM)
        {
            ViewBag.Positions = await _context.Positions.ToListAsync();


            if (employeeVM.Id == null) return NotFound();

            Employee employee = await _context.Employees.FindAsync(employeeVM.Id);

            if (employee == null) return NotFound();

            employee.Name = employeeVM.Name;
            employee.Surname = employeeVM.Surname;
            employee.PositionId = employeeVM.PositionId;
            if (employeeVM.ImageFile is not null)
            {
                employee.ImageUrl = employeeVM.ImageFile.SaveImage(_env, "uploads/employee");
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
