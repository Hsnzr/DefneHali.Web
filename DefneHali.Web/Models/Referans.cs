// Models/Referans.cs
public class Referans
{
    public int Id { get; set; }
    public string Baslik { get; set; }        // "Konyaaltı Özel Villa"
    public string Tur { get; set; }            // "konut", "otel", "ofis", "restoran"
    public string Meta { get; set; }           // "Konut • 185 m² • Özel Ölçü Yün Halı"
    public string Aciklama { get; set; }
    public string ResimUrl { get; set; }
    public int Sira { get; set; }
    public bool Aktif { get; set; } = true;
}