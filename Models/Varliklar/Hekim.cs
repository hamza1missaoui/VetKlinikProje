namespace VetKlinik.Models.Varliklar;

public class Hekim
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public string HesapId { get; set; } = string.Empty;
    public UyeKullanici? Hesap { get; set; }
    public List<HekimIslem> IslemBaglantilari { get; set; } = new();
    public List<CalismaTakvimi> Takvimler { get; set; } = new();
}
