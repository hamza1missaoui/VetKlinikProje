namespace VetKlinik.ApiModelleri;

public class GelirOzetiDto
{
    public string IslemBaslik { get; set; } = string.Empty;
    public int RandevuSayisi { get; set; }
    public decimal ToplamGelir { get; set; }
}
