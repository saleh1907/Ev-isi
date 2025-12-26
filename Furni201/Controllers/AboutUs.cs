using Furni201.Contexts;
using Furni201.Models;
using Microsoft.AspNetCore.Mvc;

namespace Furni201.Controllers
{
    public class AboutUs : Controller
    {
        private readonly DataContext _context;

        public AboutUs(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Employee> employees = _context.Employees.ToList();
            return View(employees);
        }
    }
}
