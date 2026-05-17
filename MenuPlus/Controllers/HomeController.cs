using MenuPlus.Data;
using MenuPlus.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MenuPlus.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Müşterinin Menüyü ve Masaları Gördüğü Ana Sayfa
        public async Task<IActionResult> Index()
        {
            // Veritabanındaki tüm yemekleri kategorileriyle birlikte çekiyoruz
            var yemekler = await _context.Yemekler.Include(y => y.Kategori).ToListAsync();

            // Boş/Dolu masaları listelemek için çekiyoruz
            ViewBag.Masalar = await _context.Masalar.ToListAsync();

            // Müşteri bir masa seçtiyse, seçtiği masanın ID'sini arayüze gönderiyoruz
            ViewBag.SeciliMasaId = HttpContext.Session.GetInt32("SeciliMasaId");

            return View(yemekler);
        }

        // 2. Müşterinin Masa Seçmesini Sağlayan Aksiyon
        [HttpPost]
        public IActionResult MasaSec(int masaId)
        {
            // Seçilen masayı hafızaya (Session) kaydediyoruz
            HttpContext.Session.SetInt32("SeciliMasaId", masaId);
            return RedirectToAction(nameof(Index));
        }

        // 3. Siparişi Tamamla (Sepeti Veritabanına Kaydetme)
        [HttpPost]
        public async Task<IActionResult> SiparisVer(int yemekId, int adet)
        {
            int? masaId = HttpContext.Session.GetInt32("SeciliMasaId");

            // Eğer müşteri masa seçmeden sipariş vermeye çalışırsa uyaracağız
            if (masaId == null)
            {
                TempData["Hata"] = "Lütfen sipariş vermeden önce bulunduğunuz masa numarasını seçiniz!";
                return RedirectToAction(nameof(Index));
            }

            // Sipariş edilen yemeğin fiyatını buluyoruz
            var yemek = await _context.Yemekler.FindAsync(yemekId);
            if (yemek == null) return RedirectToAction(nameof(Index));

            // Taptaze Sipariş nesnemizi oluşturuyoruz
            var yeniSiparis = new Siparis
            {
                MasaId = masaId.Value,
                YemekId = yemekId,
                Adet = adet,
                ToplamTutar = yemek.Fiyat * adet,
                Durum = "Yeni" // Mutfak paneline "Yeni" olarak düşecek
            };

            // Masayı dolu olarak işaretleyelim
            var masa = await _context.Masalar.FindAsync(masaId);
            if (masa != null) masa.DoluMu = true;

            _context.Siparisler.Add(yeniSiparis);
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Siparişiniz başarıyla mutfağa iletildi! 🍽️";
            return RedirectToAction(nameof(Index));
        }
    }
}