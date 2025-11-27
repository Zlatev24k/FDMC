using System.Diagnostics;
using FDMC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FDMC.Controllers
{
    public class CatsController : Controller
    {
        private readonly ILogger<CatsController> _logger;
        private readonly FDMCDbContext _context;

        public CatsController(ILogger<CatsController> logger, FDMCDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            List<Cat> catsList = _context.Cats.ToList();
            return View(catsList);
        }

        public IActionResult CatDetails(int id)
        {
            Cat selectedCat = _context.Cats.FirstOrDefault(c => c.Id == id);
            return View(selectedCat);
        }

        public IActionResult AddCat()
        {
            return View(new Cat());
        }
        public IActionResult AddCatForm(Cat cat)
        {
            _context.Cats.Add(cat);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
