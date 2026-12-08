// Models/UrunResim.cs
public class UrunResim
{
    public int Id { get; set; }
    public int UrunId { get; set; }
    public string ResimUrl { get; set; }
    public string Alt { get; set; }
    public int Sira { get; set; }
    public bool AnaResim { get; set; } = false;

    public virtual Urun Urun { get; set; }
}