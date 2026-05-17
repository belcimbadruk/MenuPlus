using System.ComponentModel.DataAnnotations;

namespace MenuPlus.Models
{
    public class Yemek
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; } = string.Empty;

        public string Aciklama { get; set; } = string.Empty;

        [Required]
        public decimal Fiyat { get; set; }

        public string GorselUrl { get; set; } = string.Empty;

        [Required]
        public int KategoriId { get; set; }
        public Kategori? Kategori { get; set; }
    }
}