using System;
using System.ComponentModel.DataAnnotations;

namespace MenuPlus.Models
{
    public class Siparis
    {
        public int Id { get; set; }

        [Required]
        public int MasaId { get; set; }
        public Masa? Masa { get; set; } // Hangi masa sipariş verdi?

        [Required]
        public int YemekId { get; set; }
        public Yemek? Yemek { get; set; } // Hangi ürünü sipariş verdi?

        [Required]
        public int Adet { get; set; }

        [Required]
        public decimal ToplamTutar { get; set; }

        public DateTime SiparisTarihi { get; set; } = DateTime.Now;

        // Sipariş Durumu: "Yeni", "Hazırlanıyor", "Teslim Edildi"
        public string Durum { get; set; } = "Yeni";
    }
}
