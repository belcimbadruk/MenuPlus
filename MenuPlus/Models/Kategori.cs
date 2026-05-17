using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MenuPlus.Models
{
    public class Kategori
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; } = string.Empty;

        public List<Yemek> Yemekler { get; set; } = new List<Yemek>();
    }
}
