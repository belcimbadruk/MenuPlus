using MenuPlus.Data;
using MenuPlus.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace MenuPlus.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Yönetim Paneli Ana Sayfası (Mutfak Sipariş Takip Ekranı)
        public async Task<IActionResult> Index()
        {
            // 🔒 GÜVENLİK KİLİDİ: Giriş yapmayanları kapıdan çeviriyoruz
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciRol")) || HttpContext.Session.GetString("KullaniciRol") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            // Gelen siparişleri, hangi masa ve hangi yemek olduğunu içerecek şekilde veritabanından çekiyoruz
            var siparisler = await _context.Siparisler
                .Include(s => s.Masa)
                .Include(s => s.Yemek)
                .OrderByDescending(s => s.SiparisTarihi) // En yeni gelen sipariş en üstte görünsün
                .ToListAsync();

            return View(siparisler);
        }

        // 2. Sipariş Durumunu Güncelleyen Sihirli Metot
        [HttpPost]
        public async Task<IActionResult> DurumGuncelle(int siparisId, string yeniDurum)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciRol")) || HttpContext.Session.GetString("KullaniciRol") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var siparis = await _context.Siparisler.FindAsync(siparisId);
            if (siparis != null)
            {
                siparis.Durum = yeniDurum;

                // Eğer sipariş "Teslim Edildi" yapıldıysa, masayı otomatik olarak tekrar Boş (False) yapalım
                if (yeniDurum == "Teslim Edildi")
                {
                    var masa = await _context.Masalar.FindAsync(siparis.MasaId);
                    if (masa != null) masa.DoluMu = false;
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Kategori Ekleme Sayfası (Ekran)
        public IActionResult KategoriEkle()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciRol")) || HttpContext.Session.GetString("KullaniciRol") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        // Kategori Ekleme İşlemi (Veritabanı)
        [HttpPost]
        public async Task<IActionResult> KategoriEkle(Kategori kategori)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciRol")) || HttpContext.Session.GetString("KullaniciRol") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                _context.Kategoriler.Add(kategori);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(YemekEkle));
            }
            return View(kategori);
        }

        // Yemek Ekleme Sayfası (Ekran)
        public async Task<IActionResult> YemekEkle()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciRol")) || HttpContext.Session.GetString("KullaniciRol") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Kategoriler = await _context.Kategoriler.ToListAsync();
            return View();
        }

        // Yemek Ekleme İşlemi (Veritabanı)
        [HttpPost]
        public async Task<IActionResult> YemekEkle(Yemek yemek)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("KullaniciRol")) || HttpContext.Session.GetString("KullaniciRol") != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            if (ModelState.IsValid)
            {
                _context.Yemekler.Add(yemek);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Kategoriler = await _context.Kategoriler.ToListAsync();
            return View(yemek);
        }
    }
}