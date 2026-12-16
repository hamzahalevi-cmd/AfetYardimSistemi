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
    public class TaleplerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<RiskHub> _hub;

        public TaleplerController(
            AppDbContext context,
            IHubContext<RiskHub> hub)
        {
            _context = context;
            _hub = hub;
        }

        [HttpGet("/Talepler")]
        public IActionResult IndexPage(string? sehir, string? ihtiyacTuru, string? durum)
        {
            var talepler = _context.Talepler.AsQueryable();

            if (!string.IsNullOrWhiteSpace(sehir))
            {
                talepler = talepler.Where(t => t.Sehir != null && t.Sehir.Contains(sehir));
            }

            if (!string.IsNullOrWhiteSpace(ihtiyacTuru))
            {
                talepler = talepler.Where(t => t.IhtiyacTuru != null && t.IhtiyacTuru.Contains(ihtiyacTuru));
            }

            if (!string.IsNullOrWhiteSpace(durum))
            {
                talepler = talepler.Where(t => t.Durum == durum);
            }

            return View(
                "~/Views/Talepler/Index.cshtml",
                talepler.ToList()
            );
        }

        [HttpGet("/Talepler/Ekle")]
        public IActionResult Ekle()
        {
            return View(
                "~/Views/Talepler/Ekle.cshtml"
            );
        }

        [HttpPost("/Talepler/Ekle")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EklePost(
            [FromForm] TalepDto dto)
        {
            var talep = new Talep
            {
                Sehir = dto.Sehir,
                IhtiyacTuru = dto.IhtiyacTuru,
                Miktar = dto.Miktar,
                AciliyetSeviyesi = dto.AciliyetSeviyesi,
                Aciklama = dto.Aciklama,
                Durum = "Bekliyor"
            };

            _context.Talepler.Add(talep);

            _context.SaveChanges();

            TempData["Success"] = "Talep başarıyla eklendi.";

            await _hub.Clients.All
                .SendAsync("RefreshRiskPage");

            return Redirect("/Talepler");
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(
                _context.Talepler.ToList()
            );
        }

        [HttpPost("/Talepler/Sil/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            if (HttpContext.Session.GetString("Admin") != "true")
            {
                TempData["Error"] = "Bu işlem sadece yönetici tarafından yapılabilir. Lütfen sistem yöneticisi ile iletişime geçin.";
                return Redirect("/Talepler");
            }

            var talep = _context.Talepler.Find(id);

            if (talep == null)
            {
                return NotFound();
            }

            _context.Talepler.Remove(talep);

            _context.SaveChanges();

            TempData["Success"] = "Talep başarıyla silindi.";

            await _hub.Clients.All
                .SendAsync("RefreshRiskPage");

            return Redirect("/Talepler");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTalep(TalepDto dto)
        {
            var talep = new Talep
            {
                Sehir = dto.Sehir,
                IhtiyacTuru = dto.IhtiyacTuru,
                Miktar = dto.Miktar,
                AciliyetSeviyesi = dto.AciliyetSeviyesi,
                Aciklama = dto.Aciklama,
                Durum = "Bekliyor"
            };

            _context.Talepler.Add(talep);

            _context.SaveChanges();

            await _hub.Clients.All
                .SendAsync("RefreshRiskPage");

            return Ok(talep);
        }
    }
}
