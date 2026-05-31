using HomeSimulation4.DAL;
using HomeSimulation4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HomeSimulation4.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
           List<Employee> employees = await _context.Employees.ToListAsync();
            return View(employees);
        }
    }
}
