using System.ComponentModel.DataAnnotations;

namespace AfetYardimSistemi.DTOs
{
    public class TalepDto
    {
        [Required]
        public string? Sehir { get; set; }

        [Required]
        public string? IhtiyacTuru { get; set; }

        [Range(1, int.MaxValue)]
        public int Miktar { get; set; }

        [Required]
        public string? AciliyetSeviyesi { get; set; }

        [Required]
        public string? Aciklama { get; set; }
    }
}