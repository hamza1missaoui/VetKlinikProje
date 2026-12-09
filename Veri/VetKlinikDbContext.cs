using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Models.Varliklar;

namespace VetKlinik.Veri;

public class VetKlinikDbContext : IdentityDbContext<UyeKullanici>
{
    public VetKlinikDbContext(DbContextOptions<VetKlinikDbContext> options) : base(options)
    {
    }

    public DbSet<KlinikBilgisi> KlinikBilgileri => Set<KlinikBilgisi>();
    public DbSet<IslemTuru> IslemTurleri => Set<IslemTuru>();
    public DbSet<Hekim> Hekimler => Set<Hekim>();
    public DbSet<HekimIslem> HekimIslemleri => Set<HekimIslem>();
    public DbSet<CalismaTakvimi> CalismaTakvimleri => Set<CalismaTakvimi>();
    public DbSet<HastaHayvan> HastaHayvanlar => Set<HastaHayvan>();
    public DbSet<AsiGecmisi> AsiGecmisleri => Set<AsiGecmisi>();
    public DbSet<RandevuKaydi> RandevuKayitlari => Set<RandevuKaydi>();

    // Gereksinim 1: EF Core iliskisel veri modeli ve tablo yapilandirmasi
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<IslemTuru>()
            .Property(x => x.Fiyat)
            .HasPrecision(10, 2);

        builder.Entity<HastaHayvan>()
            .Property(x => x.AgirlikKg)
            .HasPrecision(6, 2);

        builder.Entity<RandevuKaydi>()
            .Property(x => x.ToplamUcret)
            .HasPrecision(10, 2);

        builder.Entity<Hekim>()
            .HasOne(x => x.Hesap)
            .WithMany()
            .HasForeignKey(x => x.HesapId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<HastaHayvan>()
            .HasOne(x => x.Sahip)
            .WithMany()
            .HasForeignKey(x => x.SahipId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<HekimIslem>()
            .HasIndex(x => new { x.HekimId, x.IslemTuruId })
            .IsUnique();

        builder.Entity<RandevuKaydi>()
            .HasOne(x => x.HastaHayvan)
            .WithMany()
            .HasForeignKey(x => x.HastaHayvanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RandevuKaydi>()
            .HasOne(x => x.Hekim)
            .WithMany()
            .HasForeignKey(x => x.HekimId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RandevuKaydi>()
            .HasOne(x => x.IslemTuru)
            .WithMany()
            .HasForeignKey(x => x.IslemTuruId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
