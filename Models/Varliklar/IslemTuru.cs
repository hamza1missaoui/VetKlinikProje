namespace VetKlinik.Models.Varliklar;

public class IslemTuru
{
    public int Id { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public int SureDk { get; set; }
    public decimal Fiyat { get; set; }
}
