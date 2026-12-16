using System.ComponentModel.DataAnnotations;

namespace AfetYardimSistemi.DTOs
{
    public class KaynakDto
    {
        [Required]
        public string? Ad { get; set; }

        [Required]
        public string? Tip { get; set; }

        [Required]
        public string? Sehir { get; set; }

        [Range(1, int.MaxValue)]
        public int Miktar { get; set; }
    }
}