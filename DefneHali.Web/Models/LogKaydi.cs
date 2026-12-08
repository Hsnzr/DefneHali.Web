// Models/LogKaydi.cs
using System;

namespace DefneHali.Web.Models
{
    public class LogKaydi
    {
        public int Id { get; set; }
        public string Seviye { get; set; }   // Info, Warn, Error
        public string Mesaj { get; set; }
        public string Detay { get; set; }
        public string Kullanici { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}