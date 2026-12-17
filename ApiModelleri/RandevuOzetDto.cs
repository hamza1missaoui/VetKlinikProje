namespace VetKlinik.ApiModelleri;

public class RandevuOzetDto
{
    public int Id { get; set; }
    public string Tarih { get; set; } = string.Empty;
    public string BaslangicSaati { get; set; } = string.Empty;
    public string BitisSaati { get; set; } = string.Empty;
    public string HastaIsim { get; set; } = string.Empty;
    public string HekimTamAd { get; set; } = string.Empty;
    public string IslemBaslik { get; set; } = string.Empty;
    public decimal ToplamUcret { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string? HekimNotu { get; set; }
}
