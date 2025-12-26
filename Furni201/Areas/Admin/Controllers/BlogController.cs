using Furni201.Contexts;
using Furni201.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Furni201.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BlogController(DataContext _context) : Controller
    {

        public IActionResult Index()
        {
            var blogs = _context.bLogs.ToList();
            return View(blogs);
        }


        [HttpGet]
        public IActionResult Create()
        {


            return View();
        }


        [HttpPost]
        public IActionResult Create(BLog blog)
        {
            if (!ModelState.IsValid)
            {
                return View();

            }

            _context.bLogs.Add(blog);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));


        }
    }
}
