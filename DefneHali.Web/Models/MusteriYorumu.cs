// Models/MusteriYorumu.cs
public class MusteriYorumu
{
    public int Id { get; set; }
    public string Yorum { get; set; }
    public string AdSoyad { get; set; }
    public string Unvan { get; set; }         // "Lara Butik Otel • İşletmeci"
    public int Sira { get; set; }
    public bool Aktif { get; set; } = true;
}