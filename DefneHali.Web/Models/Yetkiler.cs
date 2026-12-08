// Models/Yetkiler.cs
namespace DefneHali.Web.Models
{
    public static class Yetkiler
    {
        public const string DashboardView = "Dashboard.View";

        public const string TeklifView = "Teklif.View";
        public const string TeklifEdit = "Teklif.Edit";
        public const string TeklifDelete = "Teklif.Delete";

        public const string MesajView = "Mesaj.View";
        public const string MesajDelete = "Mesaj.Delete";

        public const string KullaniciView = "Kullanici.View";
        public const string KullaniciCreate = "Kullanici.Create";
        public const string KullaniciEdit = "Kullanici.Edit";
        public const string KullaniciDelete = "Kullanici.Delete";

        public const string RolView = "Rol.View";
        public const string RolCreate = "Rol.Create";
        public const string RolEdit = "Rol.Edit";
        public const string RolDelete = "Rol.Delete";

        public const string AyarView = "Ayar.View";
        public const string AyarEdit = "Ayar.Edit";

        public const string LogView = "Log.View";
        public const string IcerikView = "Icerik.View";
        public const string IcerikEdit = "Icerik.Edit";

        // Tüm izinlerin listesi (seed için)
        public static readonly (string Kod, string Ad, string Grup)[] Tumu = new[]
        {
            (DashboardView, "Dashboard Görüntüle", "Genel"),
            (TeklifView, "Teklifleri Gör", "Teklifler"),
            (TeklifEdit, "Teklif Düzenle", "Teklifler"),
            (TeklifDelete, "Teklif Sil", "Teklifler"),
            (MesajView, "Mesajları Gör", "Mesajlar"),
            (MesajDelete, "Mesaj Sil", "Mesajlar"),
            (KullaniciView, "Kullanıcıları Gör", "Kullanıcılar"),
            (KullaniciCreate, "Kullanıcı Ekle", "Kullanıcılar"),
            (KullaniciEdit, "Kullanıcı Düzenle", "Kullanıcılar"),
            (KullaniciDelete, "Kullanıcı Sil", "Kullanıcılar"),
            (RolView, "Rolleri Gör", "Roller"),
            (RolCreate, "Rol Ekle", "Roller"),
            (RolEdit, "Rol Düzenle", "Roller"),
            (RolDelete, "Rol Sil", "Roller"),
            (AyarView, "Ayarları Gör", "Ayarlar"),
            (AyarEdit, "Ayarları Düzenle", "Ayarlar"),
            (LogView, "Logları Gör", "Loglar"),
            (IcerikView, "İçerikleri Gör", "İçerik"),
            (IcerikEdit, "İçerik Düzenle", "İçerik"),
        };
    }
}