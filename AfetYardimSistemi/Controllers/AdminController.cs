using System.Security.Cryptography;
using System.Text;
using AfetYardimSistemi.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AfetYardimSistemi.Controllers
{
    public class AdminController : Controller
    {
        private const string AdminSessionKey = "Admin";

        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public AdminController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string? username, string? password)
        {
            var expectedUsername = _configuration["Admin:Username"];
            var expectedPassword = _configuration["Admin:Password"];

            if (string.IsNullOrWhiteSpace(expectedUsername) || string.IsNullOrWhiteSpace(expectedPassword))
            {
                HttpContext.Session.Remove(AdminSessionKey);
                Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                ViewBag.Hata = "Yönetici girişi yapılandırılmamış. README dosyasındaki yerel ayarları uygulayın.";
                return View();
            }

            if (FixedTimeEquals(username, expectedUsername) && FixedTimeEquals(password, expectedPassword))
            {
                HttpContext.Session.SetString(AdminSessionKey, "true");
                return RedirectToAction("Index", "Home");
            }

            HttpContext.Session.Remove(AdminSessionKey);
            ViewBag.Hata = "Kullanıcı adı veya şifre yanlış";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Index()
        {
            var talepler = _context.Talepler.ToList();
            return View(talepler);
        }

        public IActionResult Kaynaklar()
        {
            var kaynaklar = _context.Kaynaklar.ToList();
            return View(kaynaklar);
        }

        private static bool FixedTimeEquals(string? candidate, string expected)
        {
            if (candidate is null)
            {
                return false;
            }

            var candidateBytes = Encoding.UTF8.GetBytes(candidate);
            var expectedBytes = Encoding.UTF8.GetBytes(expected);

            return candidateBytes.Length == expectedBytes.Length
                && CryptographicOperations.FixedTimeEquals(candidateBytes, expectedBytes);
        }
    }
}
