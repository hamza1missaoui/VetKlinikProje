using Microsoft.AspNetCore.Identity;

namespace VetKlinik.Models.Varliklar;

public class UyeKullanici : IdentityUser
{
    public string TamAd { get; set; } = string.Empty;
    public string? McpAnahtari { get; set; }
}
