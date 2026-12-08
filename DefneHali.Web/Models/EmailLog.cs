// Models/EmailLog.cs
using System;

public class EmailLog
{
    public int Id { get; set; }
    public string Alici { get; set; }
    public string Konu { get; set; }
    public string Govde { get; set; }
    public bool Basarili { get; set; }
    public string Hata { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
}