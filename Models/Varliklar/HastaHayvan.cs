namespace VetKlinik.Models.Varliklar;

public class HastaHayvan
{
    public int Id { get; set; }
    public string Isim { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string Cins { get; set; } = string.Empty;
    public DateOnly DogumTarihi { get; set; }
    public decimal AgirlikKg { get; set; }
    public string SahipId { get; set; } = string.Empty;
    public UyeKullanici? Sahip { get; set; }
    public List<AsiGecmisi> Asilar { get; set; } = new();
}
