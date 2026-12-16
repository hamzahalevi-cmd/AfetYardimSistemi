using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using AfetYardimSistemi.Data;
using AfetYardimSistemi.Models;
using AfetYardimSistemi.DTOs;
using AfetYardimSistemi.Hubs;

namespace AfetYardimSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KaynaklarController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<RiskHub> _hub;

        public KaynaklarController(AppDbContext context, IHubContext<RiskHub> hub)
        {
            _context = context;
            _hub = hub;
        }

        [HttpGet("/Kaynaklar")]
        public IActionResult IndexPage()
        {
            var kaynaklar = _context.Kaynaklar.ToList();

            return View("~/Views/Kaynaklar/Index.cshtml", kaynaklar);
        }

        [HttpGet("/Kaynaklar/Ekle")]
        public IActionResult Ekle()
        {
            return View("~/Views/Kaynaklar/Ekle.cshtml");
        }

        [HttpPost("/Kaynaklar/Ekle")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EklePost([FromForm] KaynakDto dto)
        {
            var kaynak = new Kaynak
            {
                Ad = dto.Ad,
                Tip = dto.Tip,
                Sehir = dto.Sehir,
                Miktar = dto.Miktar,
                KullanildiMi = false
            };

            _context.Kaynaklar.Add(kaynak);
            _context.SaveChanges();

            TempData["Success"] = "Kaynak başarıyla eklendi.";

            await _hub.Clients.All
                .SendAsync("RefreshRiskPage");

            return Redirect("/Kaynaklar");
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.Kaynaklar.ToList());
        }

        [HttpPost("/Kaynaklar/Sil/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            if (HttpContext.Session.GetString("Admin") != "true")
            {
                TempData["Error"] = "Bu işlem sadece yönetici tarafından yapılabilir. Lütfen sistem yöneticisi ile iletişime geçin.";
                return Redirect("/Kaynaklar");
            }

            var kaynak = _context.Kaynaklar.Find(id);

            if (kaynak == null)
            {
                return NotFound();
            }

            _context.Kaynaklar.Remove(kaynak);
            _context.SaveChanges();

            TempData["Success"] = "Kaynak başarıyla silindi.";

            await _hub.Clients.All
                .SendAsync("RefreshRiskPage");

            return Redirect("/Kaynaklar");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddKaynak(KaynakDto dto)
        {
            var kaynak = new Kaynak
            {
                Ad = dto.Ad,
                Tip = dto.Tip,
                Sehir = dto.Sehir,
                Miktar = dto.Miktar,
                KullanildiMi = false
            };

            _context.Kaynaklar.Add(kaynak);
            _context.SaveChanges();

            await _hub.Clients.All
                .SendAsync("RefreshRiskPage");

            return Ok(kaynak);
        }
    }
}
