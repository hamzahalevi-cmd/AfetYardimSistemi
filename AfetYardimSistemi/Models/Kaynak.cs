namespace AfetYardimSistemi.Models
{
    public class Kaynak
    {
        public int Id { get; set; }
        public string? Ad { get; set; }
        public string? Tip { get; set; }
        public string? Sehir { get; set; }
        public int Miktar { get; set; }
        public bool KullanildiMi { get; set; }
    }
}