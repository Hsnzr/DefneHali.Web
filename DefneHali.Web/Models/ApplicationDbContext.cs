using Microsoft.AspNet.Identity.EntityFramework;
using System.Data.Entity;

namespace DefneHali.Web.Models
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext() : base("DefaultConnection", throwIfV1Schema: false) { }

        // Çekirdek
        public DbSet<SiteSetting> SiteSettings { get; set; }
        public DbSet<Teklif> Teklifler { get; set; }
        public DbSet<IletisimMesaji> IletisimMesajlari { get; set; }
        public DbSet<LogKaydi> LogKayitlari { get; set; }
        public DbSet<Izin> Izinler { get; set; }
        public DbSet<RolIzin> RolIzinleri { get; set; }

        // İçerik yönetimi
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<UrunResim> UrunResimleri { get; set; }
        public DbSet<Referans> Referanslar { get; set; }
        public DbSet<KurumsalReferans> KurumsalReferanslar { get; set; }
        public DbSet<MusteriYorumu> MusteriYorumlari { get; set; }
        public DbSet<SayfaIcerik> SayfaIcerikleri { get; set; }
        public DbSet<Bayi> Bayiler { get; set; }
        public DbSet<Slider> Sliderlar { get; set; }
        public DbSet<EmailLog> EmailLoglari { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RolIzin>()
                .HasRequired(r => r.Izin)
                .WithMany(i => i.RolIzinleri)
                .HasForeignKey(r => r.IzinId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Urun>()
                .HasRequired(u => u.Kategori)
                .WithMany(k => k.Urunler)
                .HasForeignKey(u => u.KategoriId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<UrunResim>()
                .HasRequired(r => r.Urun)
                .WithMany(u => u.Resimler)
                .HasForeignKey(r => r.UrunId)
                .WillCascadeOnDelete(true);
        }

        public static ApplicationDbContext Create() => new ApplicationDbContext();
    }
}