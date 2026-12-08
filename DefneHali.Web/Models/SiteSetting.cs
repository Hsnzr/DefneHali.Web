// Models/SiteSetting.cs
using System.ComponentModel.DataAnnotations;

namespace DefneHali.Web.Models
{
    public class SiteSetting
    {
        public int Id { get; set; }

        // Genel
        [Display(Name = "Site Başlığı"), StringLength(200)]
        public string SiteBasligi { get; set; }

        [Display(Name = "Site Açıklaması"), StringLength(500)]
        public string SiteAciklamasi { get; set; }

        // Meta / SEO
        [Display(Name = "Meta Açıklama"), StringLength(500)]
        public string MetaAciklama { get; set; }

        [Display(Name = "Meta Anahtar Kelimeler"), StringLength(500)]
        public string MetaAnahtarKelimeler { get; set; }

        [Display(Name = "Google Analytics ID"), StringLength(50)]
        public string GoogleAnalyticsId { get; set; }

        // Görsel
        [Display(Name = "Logo URL"), StringLength(500)]
        public string LogoUrl { get; set; }

        [Display(Name = "Favicon URL"), StringLength(500)]
        public string FaviconUrl { get; set; }

        // İletişim
        [Display(Name = "Telefon"), StringLength(50)]
        public string Telefon { get; set; }

        [Display(Name = "WhatsApp"), StringLength(50)]
        public string WhatsApp { get; set; }

        [Display(Name = "E-posta"), StringLength(200)]
        public string Email { get; set; }

        [Display(Name = "Adres"), StringLength(500)]
        public string Adres { get; set; }

        [Display(Name = "Çalışma Saatleri"), StringLength(200)]
        public string CalismaSaatleri { get; set; }

        // Sosyal Medya
        [Display(Name = "Facebook"), StringLength(300)]
        public string Facebook { get; set; }

        [Display(Name = "Instagram"), StringLength(300)]
        public string Instagram { get; set; }

        [Display(Name = "Twitter / X"), StringLength(300)]
        public string Twitter { get; set; }

        [Display(Name = "YouTube"), StringLength(300)]
        public string YouTube { get; set; }

        [Display(Name = "LinkedIn"), StringLength(300)]
        public string LinkedIn { get; set; }

        // E-posta gönderim ayarları
        [Display(Name = "SMTP Sunucu"), StringLength(200)]
        public string SmtpHost { get; set; }

        [Display(Name = "SMTP Port")]
        public int? SmtpPort { get; set; }

        [Display(Name = "SMTP Kullanıcı"), StringLength(200)]
        public string SmtpKullanici { get; set; }

        [Display(Name = "SMTP Şifre"), StringLength(200)]
        public string SmtpSifre { get; set; }

        [Display(Name = "SMTP SSL")]
        public bool SmtpSsl { get; set; } = true;

        [Display(Name = "Gönderen E-posta"), StringLength(200)]
        public string GonderenEmail { get; set; }

        [Display(Name = "Bildirim E-posta (yönetici)"), StringLength(200)]
        public string BildirimEmail { get; set; }
    }
}