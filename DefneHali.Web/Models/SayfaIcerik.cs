// Models/SayfaIcerik.cs
public class SayfaIcerik
{
    public int Id { get; set; }
    public string SayfaKodu { get; set; }     // "hakkimizda", "anasayfa-hero"
    public string Baslik { get; set; }
    public string Icerik { get; set; }        // HTML içerik
    public string ResimUrl { get; set; }
    public bool Aktif { get; set; } = true;
}