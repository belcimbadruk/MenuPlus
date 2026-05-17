using Microsoft.EntityFrameworkCore;
using MenuPlus.Data; // Eğer hata verirse burayı projenin adına göre (MenuPlus.Data) kontrol edebilirsin

var builder = WebApplication.CreateBuilder(args);

// 1. ADIM: SQL Server Veritabanı Bağlantı Ayarı (localdb için)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. ADIM: MVC ve Session (Oturum) Servislerinin Eklenmesi
builder.Services.AddControllersWithViews();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // 30 dakika oturum süresi
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// 3. ADIM: HTTP İstek Kanalı Ayarları (Middleware)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session'ın projede aktif olarak çalışabilmesi için buraya ekledik
app.UseSession();

app.UseAuthorization();

// 4. ADIM: Varsayılan Rota Ayarı (Controller=Home, Action=Index)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();