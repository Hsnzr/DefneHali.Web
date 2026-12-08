// Models/Slider.cs
public class Slider
{
    public int Id { get; set; }
    public string Baslik { get; set; }
    public string AltBaslik { get; set; }
    public string ResimUrl { get; set; }
    public string ButonYazi { get; set; }
    public string ButonLink { get; set; }
    public int Sira { get; set; }
    public bool Aktif { get; set; } = true;
}