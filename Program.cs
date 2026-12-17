using System.Globalization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Business;
using VetKlinik.McpServer;
using VetKlinik.Models.Varliklar;
using VetKlinik.Veri;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<VetKlinikDbContext>(secenekler =>
    secenekler.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Gereksinim 2: Identity rol tabanli kimlik dogrulama ve cerez yapilandirmasi
builder.Services.AddIdentity<UyeKullanici, IdentityRole>(secenekler =>
{
    secenekler.Password.RequiredLength = 3;
    secenekler.Password.RequireDigit = false;
    secenekler.Password.RequireUppercase = false;
    secenekler.Password.RequireLowercase = false;
    secenekler.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<VetKlinikDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(secenekler =>
{
    secenekler.LoginPath = "/Oturum/GirisYap";
    secenekler.AccessDeniedPath = "/Oturum/Yetkisiz";

    // API isteklerinde giris sayfasina yonlendirmek yerine 401/403 don
    secenekler.Events.OnRedirectToLogin = baglam =>
    {
        if (baglam.Request.Path.StartsWithSegments("/api"))
        {
            baglam.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }
        baglam.Response.Redirect(baglam.RedirectUri);
        return Task.CompletedTask;
    };

    secenekler.Events.OnRedirectToAccessDenied = baglam =>
    {
        if (baglam.Request.Path.StartsWithSegments("/api"))
        {
            baglam.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }
        baglam.Response.Redirect(baglam.RedirectUri);
        return Task.CompletedTask;
    };
});

// Gereksinim 7: X-Mcp-Key kimlik dogrulama semasi ve MCP sunucusu kaydi
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, McpAnahtarHandler>("McpAnahtar", null);

builder.Services.AddAuthorization(secenekler =>
{
    secenekler.AddPolicy("McpPolitikasi", politika =>
    {
        politika.AddAuthenticationSchemes("McpAnahtar");
        politika.RequireAuthenticatedUser();
    });
});

builder.Services.AddScoped<RandevuYoneticisi>();
builder.Services.AddScoped<HastaTakipYoneticisi>();
builder.Services.AddScoped<IstatistikYoneticisi>();
builder.Services.AddControllersWithViews();

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .AddAuthorizationFilters()
    .WithTools<VetKlinikAraclari>();

var trKultur = new CultureInfo("tr-TR");
builder.Services.Configure<RequestLocalizationOptions>(secenekler =>
{
    secenekler.DefaultRequestCulture = new RequestCulture(trKultur);
    secenekler.SupportedCultures = new List<CultureInfo> { trKultur };
    secenekler.SupportedUICultures = new List<CultureInfo> { trKultur };
});

var app = builder.Build();

// Migration olusturulurken (design-time) tohumlama calismasin
if (!EF.IsDesignTime)
{
    await VeriTohumlayici.BaslangicVerileriniEkleAsync(app.Services);
}

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseStaticFiles();

// Turkce ondalik virgul destegi icin yerellestirme yonlendirmeden once calisir
app.UseRequestLocalization();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapMcp("/mcp").RequireAuthorization("McpPolitikasi");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=AnaSayfa}/{action=Index}/{id?}");

app.Run();
