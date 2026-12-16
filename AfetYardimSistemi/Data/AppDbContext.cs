using AfetYardimSistemi.Models; // Models klasöründeki sınıfları kullan
using Microsoft.EntityFrameworkCore;

namespace AfetYardimSistemi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Talep> Talepler { get; set; }
        public DbSet<Kaynak> Kaynaklar { get; set; }
        public DbSet<Eslesme> Eslesmeler { get; set; }
    }
}