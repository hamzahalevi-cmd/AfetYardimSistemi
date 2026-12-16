using Microsoft.AspNetCore.Mvc;
using AfetYardimSistemi.Data;

namespace AfetYardimSistemi.Controllers
{
    public class RiskController : Controller
    {
        private readonly AppDbContext _context;

        public RiskController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("/Risk")]
        public IActionResult Index()
        {
            var talepler = _context.Talepler.ToList();
            var kaynaklar = _context.Kaynaklar.ToList();

            long toplamTalep = talepler.Sum(t => (long)t.Miktar);
            long toplamKaynak = kaynaklar.Sum(k => (long)k.Miktar);

            ViewBag.ToplamTalep = toplamTalep;
            ViewBag.ToplamKaynak = toplamKaynak;

            long fark = toplamTalep - toplamKaynak;

            if (fark > 500)
            {
                ViewBag.RiskDurumu = "High Risk";
                ViewBag.Oneri = "Acil yeni kaynak gönderilmeli.";
            }
            else if (fark > 0)
            {
                ViewBag.RiskDurumu = "Medium Risk";
                ViewBag.Oneri = "Kaynak desteği öneriliyor.";
            }
            else
            {
                ViewBag.RiskDurumu = "Safe";
                ViewBag.Oneri = "Kaynaklar yeterli.";
            }

            var sehirAnalizi = talepler
                .GroupBy(t => t.Sehir)
                .Select(g => new
                {
                    Sehir = g.Key,
                    ToplamTalep = g.Sum(t => (long)t.Miktar),
                    ToplamKaynak = kaynaklar
                        .Where(k => k.Sehir == g.Key)
                        .Sum(k => (long)k.Miktar)
                })
                .Select(x => new
                {
                    x.Sehir,
                    x.ToplamTalep,
                    x.ToplamKaynak,
                    Risk = x.ToplamTalep > x.ToplamKaynak ? "Riskli" : "Güvenli"
                })
                .ToList();

            ViewBag.SehirAnalizi = sehirAnalizi;

            ViewBag.Sehirler = sehirAnalizi.Select(x => x.Sehir).ToList();
            ViewBag.SehirTalepler = sehirAnalizi.Select(x => x.ToplamTalep).ToList();
            ViewBag.SehirKaynaklar = sehirAnalizi.Select(x => x.ToplamKaynak).ToList();

            ViewBag.RiskliSehirler = sehirAnalizi
                .Where(x => x.ToplamTalep > x.ToplamKaynak)
                .Select(x => x.Sehir)
                .ToList();

            ViewBag.Bildirimler = sehirAnalizi
                .Where(x => x.ToplamTalep > x.ToplamKaynak)
                .Select(x => $"🚨 {x.Sehir} şehrinde kritik kaynak ihtiyacı var!")
                .ToList();

            var oneriler = new List<string>();

            var riskliSehirler = sehirAnalizi
                .Where(x => x.ToplamTalep > x.ToplamKaynak)
                .ToList();

            var fazlaKaynakliSehirler = sehirAnalizi
                .Where(x => x.ToplamKaynak > x.ToplamTalep)
                .ToList();

            foreach (var riskli in riskliSehirler)
            {
                long eksikMiktar = riskli.ToplamTalep - riskli.ToplamKaynak;

                foreach (var fazla in fazlaKaynakliSehirler)
                {
                    long fazlaMiktar = fazla.ToplamKaynak - fazla.ToplamTalep;

                    if (fazlaMiktar > 0)
                    {
                        oneriler.Add(
                            $"{fazla.Sehir} şehrindeki fazla kaynaklardan {riskli.Sehir} şehrine yaklaşık {Math.Min(eksikMiktar, fazlaMiktar)} birim gönderilebilir."
                        );
                    }
                }
            }

            ViewBag.AkilliOneriler = oneriler;

            return View();
        }
    }
}