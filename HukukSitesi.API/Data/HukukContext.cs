using HukukSitesi.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace HukukSitesi.API.Data
{
    public class HukukContext : DbContext
    {
        public HukukContext(DbContextOptions<HukukContext> options) : base(options)
        {
        }

        public DbSet<Makale> Makaleler { get; set; }
        public DbSet<Avukat> Avukatlar { get; set; }
        public DbSet<Hizmet> Hizmetler { get; set; }
        public DbSet<IletisimMesaji> IletisimMesajlari { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<SiteAyarlari> SiteAyarlari { get; set; }
        public DbSet<ZiyaretciIstatistigi> ZiyaretciIstatistikleri { get; set; }

    }
}