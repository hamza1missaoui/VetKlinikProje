namespace VetKlinik.ApiModelleri;

public class AsiDto
{
    public int Id { get; set; }
    public string AsiIsmi { get; set; } = string.Empty;
    public DateOnly UygulamaTarihi { get; set; }
    public DateOnly? TekrarTarihi { get; set; }
}

public class HastaAsiTakvimiDto
{
    public int HastaId { get; set; }
    public string HastaIsim { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public List<AsiDto> GecmisAsilar { get; set; } = new();
    public List<AsiDto> YaklasanAsilar { get; set; } = new();
}
