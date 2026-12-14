namespace VetKlinik.ApiModelleri;

public class HekimMusaitlikDto
{
    public int HekimId { get; set; }
    public string HekimTamAd { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public List<string> UygunSaatler { get; set; } = new();
}
