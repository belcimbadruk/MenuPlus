using System.ComponentModel.DataAnnotations;

namespace MenuPlus.Models
{
    public class Masa
    {
        public int Id { get; set; }

        [Required]
        public string MasaNo { get; set; } = string.Empty; // Örn: "Masa 1"

        public bool DoluMu { get; set; } = false;
    }
}
