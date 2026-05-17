using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace MenuPlus.Controllers
{
    public class AccountController : Controller
    {
        // 1. Giriş Sayfasını Ekrana Getiren Metot (Get)
        public IActionResult Login()
        {
            return View();
        }

        // 2. Giriş Butonuna Basıldığında Şifreyi Kontrol Eden Metot (Post)
        [HttpPost]
        public IActionResult Login(string eposta, string sifre)
        {
            // Öğretmenin kolayca test edebilmesi için sabit bir admin hesabı belirliyoruz:
            if (eposta == "admin@menuplus.com" && sifre == "123456")
            {
                // Giriş başarılıysa Session'a "Bu kişi bir Admin'dir" diye not düşüyoruz:
                HttpContext.Session.SetString("KullaniciRol", "Admin");
                HttpContext.Session.SetString("KullaniciEposta", eposta);

                // Başarılı girişten sonra Admin Paneline yönlendiriyoruz:
                return RedirectToAction("Index", "Admin");
            }

            // Eğer bilgiler yanlışsa sayfaya hata mesajı gönderiyoruz:
            ViewBag.Hata = "E-posta veya şifre hatalı!";
            return View();
        }

        // 3. Sistemden Güvenli Çıkış Yapan Metot
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Açık olan tüm oturumları (Session) temizler
            return RedirectToAction("Index", "Home"); // Kullanıcıyı ana sayfaya postalar
        }
    }
}
