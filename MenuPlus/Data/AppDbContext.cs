using MenuPlus.Models;
using Microsoft.EntityFrameworkCore;

namespace MenuPlus.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Masa> Masalar { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Yemek> Yemekler { get; set; }
        public DbSet<Siparis> Siparisler { get; set; }
    }
}