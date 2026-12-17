using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using VetKlinik.Models.Varliklar;
using VetKlinik.Veri;

namespace VetKlinik.McpServer;

// Gereksinim 7: X-Mcp-Key basligi ile kullanici bazli MCP kimlik dogrulamasi
public class McpAnahtarHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly VetKlinikDbContext _db;
    private readonly UserManager<UyeKullanici> _kullaniciYoneticisi;

    public McpAnahtarHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        VetKlinikDbContext db,
        UserManager<UyeKullanici> kullaniciYoneticisi)
        : base(options, logger, encoder)
    {
        _db = db;
        _kullaniciYoneticisi = kullaniciYoneticisi;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("X-Mcp-Key", out var anahtarDeger) ||
            string.IsNullOrWhiteSpace(anahtarDeger))
        {
            return AuthenticateResult.Fail("X-Mcp-Key başlığı eksik.");
        }

        var anahtar = anahtarDeger.ToString().Trim();
        var kullanici = await _db.Users.FirstOrDefaultAsync(u => u.McpAnahtari == anahtar);
        if (kullanici == null)
        {
            return AuthenticateResult.Fail("Gecersiz MCP anahtari");
        }

        var roller = await _kullaniciYoneticisi.GetRolesAsync(kullanici);
        var talepler = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, kullanici.Id),
            new Claim(ClaimTypes.Name, kullanici.Email ?? kullanici.UserName ?? "")
        };

        foreach (var rol in roller)
        {
            talepler.Add(new Claim(ClaimTypes.Role, rol));
        }

        var kimlik = new ClaimsIdentity(talepler, Scheme.Name);
        var bilet = new AuthenticationTicket(new ClaimsPrincipal(kimlik), Scheme.Name);
        return AuthenticateResult.Success(bilet);
    }
}
