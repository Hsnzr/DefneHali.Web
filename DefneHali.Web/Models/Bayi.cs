// Models/Bayi.cs
public class Bayi
{
    public int Id { get; set; }
    public string Ad { get; set; }
    public string Sehir { get; set; }
    public string Adres { get; set; }
    public string Telefon { get; set; }
    public string Email { get; set; }
    public double? Enlem { get; set; }
    public double? Boylam { get; set; }
    public bool Aktif { get; set; } = true;
}