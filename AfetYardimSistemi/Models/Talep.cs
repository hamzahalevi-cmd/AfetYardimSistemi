namespace AfetYardimSistemi.Models
{
    public class Talep
    {
        public int Id { get; set; }
        public string? Sehir { get; set; }
        public string? IhtiyacTuru { get; set; }
        public int Miktar { get; set; }
        public string? AciliyetSeviyesi { get; set; }
        public string? Durum { get; set; }
        public string? Aciklama { get; set; }
    }
}