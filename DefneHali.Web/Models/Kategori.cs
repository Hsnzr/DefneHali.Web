// Models/Kategori.cs
using System.Collections.Generic;

public class Kategori
{
    public int Id { get; set; }
    public string Ad { get; set; }        // "Modern Halılar", "Klasik Halılar", "Shaggy", "Kilim", "Çocuk", "Otel ve Proje"
    public string Slug { get; set; }      // "modern", "klasik", "shaggy", "kilim", "cocuk", "otel"
    public int Sira { get; set; }
    public bool Aktif { get; set; } = true;

    public virtual ICollection<Urun> Urunler { get; set; }
}