using Microsoft.AspNetCore.Mvc;
using AfetYardimSistemi.Data;

namespace AfetYardimSistemi.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.ToplamTalep = _context.Talepler.Count();
            ViewBag.ToplamKaynak = _context.Kaynaklar.Count();
            ViewBag.ToplamEslesme = _context.Eslesmeler.Count();
            ViewBag.KarsilananTalep = _context.Talepler.Count(t => t.Durum == "Karşılandı");
            ViewBag.BekleyenTalep = _context.Talepler.Count(t => t.Durum == "Bekliyor");


            return View();
        }
    }
}