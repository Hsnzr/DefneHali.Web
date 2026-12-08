// Models/KurumsalReferans.cs
public class KurumsalReferans
{
    public int Id { get; set; }
    public string KurumAdi { get; set; }      // "Lara Turizm Otelleri"
    public string AltBaslik { get; set; }     // "Axminster Lobi & Oda"
    public string Ikon { get; set; }          // material icon adı: "hotel", "apartment"
    public int Sira { get; set; }
    public bool Aktif { get; set; } = true;
}