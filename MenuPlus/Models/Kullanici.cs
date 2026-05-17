namespace MenuPlus.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string Eposta { get; set; }
        public string Sifre { get; set; }
        public string Rol { get; set; } // Hoca "Admin" veya "Standart" kontrolünü görsün diye
    }
}
