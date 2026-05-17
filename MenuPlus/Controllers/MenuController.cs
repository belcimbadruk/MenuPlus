using MenuPlus.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MenuPlus.Controllers
{
    public class MenuController : Controller
    {
        private readonly AppDbContext _context;

        public MenuController(AppDbContext context)
        {
            _context = context;
        }

        // Ana Menü Ekranı: Kategorileri ve Yemekleri Listeler
        public async Task<IActionResult> Index(int? kategoriId)
        {
            // Bütün aktif kategorileri getiriyoruz
            var kategoriler = await _context.Kategoriler.ToListAsync();
            ViewBag.Kategoriler = kategoriler;
            ViewBag.SecilenKategoriId = kategoriId;

            // Eğer bir kategoriye tıklandıysa sadece o kategorinin yemeklerini, 
            // tıklanmadıysa bütün yemekleri getiriyoruz
            var yemeklerQuery = _context.Yemekler.AsQueryable();

            if (kategoriId.HasValue)
            {
                yemeklerQuery = yemeklerQuery.Where(y => y.KategoriId == kategoriId.Value);
            }

            var yemekler = await yemeklerQuery.ToListAsync();
            return View(yemekler);
        }
    }
}