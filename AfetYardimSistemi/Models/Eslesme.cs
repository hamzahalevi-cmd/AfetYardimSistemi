namespace AfetYardimSistemi.Models
{
    public class Eslesme
    {
        public int Id { get; set; }

        public int TalepId { get; set; }
        public Talep? Talep { get; set; }

        public int KaynakId { get; set; }
        public Kaynak? Kaynak { get; set; }

        public int VerilenMiktar { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}