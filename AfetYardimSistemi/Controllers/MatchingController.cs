using AfetYardimSistemi.Data;
using AfetYardimSistemi.Hubs;
using AfetYardimSistemi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace AfetYardimSistemi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchingController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IHubContext<RiskHub> _hub;

        public MatchingController(AppDbContext context, IHubContext<RiskHub> hub)
        {
            _context = context;
            _hub = hub;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Admin") == "true";
        }

        private List<Kaynak> GetSuitableKaynaklar(Talep talep)
        {
            return _context.Kaynaklar
                .Where(k =>
                    k.Tip == talep.IhtiyacTuru &&
                    k.Miktar > 0 &&
                    (k.KullanildiMi == false || k.Miktar > 0))
                .OrderByDescending(k => k.Sehir == talep.Sehir)
                .ThenByDescending(k => k.Miktar)
                .ToList();
        }

        private IActionResult ManuelEslesView(Talep talep, string? error = null)
        {
            ViewBag.Kaynaklar = GetSuitableKaynaklar(talep);
            ViewBag.Error = error;

            return View("~/Views/Matching/ManuelEsles.cshtml", talep);
        }

        [HttpGet("/Matching/ManuelEsles/{talepId}")]
        public IActionResult ManuelEsles(int talepId)
        {
            if (!IsAdmin())
            {
                return Redirect("/Admin/Login");
            }

            var talep = _context.Talepler.FirstOrDefault(t => t.Id == talepId);

            if (talep == null)
            {
                return NotFound();
            }

            if (talep.Durum == "Karşılandı")
            {
                TempData["Error"] = "Bu talep zaten karşılandı.";
                return Redirect("/Talepler");
            }

            return ManuelEslesView(talep);
        }

        [HttpPost("/Matching/ManuelEsles/{talepId}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManuelEslesPost(
            int talepId,
            [FromForm] int kaynakId,
            [FromForm] int verilenMiktar)
        {
            if (!IsAdmin())
            {
                return Redirect("/Admin/Login");
            }

            var talep = _context.Talepler.FirstOrDefault(t => t.Id == talepId);

            if (talep == null)
            {
                return NotFound();
            }

            if (talep.Durum == "Karşılandı")
            {
                TempData["Error"] = "Bu talep zaten karşılandı.";
                return Redirect("/Talepler");
            }

            var kaynak = _context.Kaynaklar.FirstOrDefault(k => k.Id == kaynakId);

            if (kaynak == null)
            {
                return ManuelEslesView(talep, "Lütfen geçerli bir kaynak seçin.");
            }

            if (kaynak.Tip != talep.IhtiyacTuru || kaynak.Miktar <= 0)
            {
                return ManuelEslesView(talep, "Seçilen kaynak bu talep için uygun değil.");
            }

            if (verilenMiktar <= 0)
            {
                return ManuelEslesView(talep, "Verilen miktar 0'dan büyük olmalıdır.");
            }

            if (verilenMiktar > talep.Miktar)
            {
                return ManuelEslesView(talep, "Verilen miktar talebin kalan miktarından büyük olamaz.");
            }

            if (verilenMiktar > kaynak.Miktar)
            {
                return ManuelEslesView(talep, "Verilen miktar seçilen kaynağın miktarından büyük olamaz.");
            }

            var eslesme = new Eslesme
            {
                TalepId = talep.Id,
                KaynakId = kaynak.Id,
                VerilenMiktar = verilenMiktar,
                Tarih = DateTime.Now
            };

            _context.Eslesmeler.Add(eslesme);

            talep.Miktar -= verilenMiktar;
            kaynak.Miktar -= verilenMiktar;

            if (kaynak.Miktar == 0)
            {
                kaynak.KullanildiMi = true;
            }

            if (talep.Miktar == 0)
            {
                talep.Durum = "Karşılandı";
            }
            else
            {
                talep.Durum = "Kısmen Karşılandı";
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Eşleştirme başarıyla tamamlandı.";

            await _hub.Clients.All
                .SendAsync("RefreshRiskPage");

            return Redirect("/Talepler");
        }

        [HttpPost("/Matching/Esles/{talepId}")]
        [ValidateAntiForgeryToken]
        public IActionResult Esles(int talepId)
        {
            if (!IsAdmin())
            {
                return Redirect("/Admin/Login");
            }

            return Redirect($"/Matching/ManuelEsles/{talepId}");
        }

        [HttpGet("smart-match/{talepId}")]
        public IActionResult SmartMatch(int talepId)
        {
            if (!IsAdmin())
            {
                return Unauthorized("Eşleştirme işlemi sadece yönetici tarafından yapılabilir.");
            }

            return BadRequest("Otomatik eşleştirme kapalı. Lütfen manuel eşleştirme sayfasını kullanın.");
        }
    }
}
