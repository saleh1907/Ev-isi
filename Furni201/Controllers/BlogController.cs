using Furni201.Contexts;
using Furni201.Models;
using Microsoft.AspNetCore.Mvc;

namespace Furni201.Controllers
{
    public class BlogController : Controller
    {
        private readonly DataContext _context;

        public BlogController(DataContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<BLog> blogs = _context.bLogs.ToList();

            return View(blogs);
        }
    }
}
