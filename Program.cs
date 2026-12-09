using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Veri;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<VetKlinikDbContext>(secenekler =>
    secenekler.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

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

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=AnaSayfa}/{action=Index}/{id?}");

app.Run();
