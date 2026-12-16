using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using AfetYardimSistemi.Data;

namespace AfetYardimSistemi.Controllers
{
    public class EslesmelerController : Controller
    {
        private readonly AppDbContext _context;

        public EslesmelerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("/Eslesmeler")]
        public IActionResult Index()
        {
            var eslesmeler = _context.Eslesmeler
            .Include(e => e.Talep)
            .Include(e => e.Kaynak)
            .ToList();

            return View("~/Views/Eslesmeler/Index.cshtml", eslesmeler);
        }
    }
}