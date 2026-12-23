using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaPortali.Controllers;

[Authorize(Roles = "Admin")]
public class YonetimController(AppDbContext context) : Controller
{
    // Özet ekranı
    public async Task<IActionResult> Index()
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var ayBasi = new DateOnly(bugun.Year, bugun.Month, 1);
        var yilBasi = new DateOnly(bugun.Year, 1, 1);
        var haftaSonu = bugun.AddDays(7);

        var model = new OzetViewModel
        {
            AracSayisi = await context.Araclar.CountAsync(),
            MusaitArac = await context.Araclar.CountAsync(a => a.Durum == AracDurumu.Musait),
            KiradaArac = await context.Araclar.CountAsync(a => a.Durum == AracDurumu.Kirada),
            BakimdaArac = await context.Araclar.CountAsync(a => a.Durum == AracDurumu.Bakimda),
            KategoriSayisi = await context.Kategoriler.CountAsync(),
            SubeSayisi = await context.Subeler.CountAsync(),

            BekleyenRezervasyon = await context.Rezervasyonlar.CountAsync(r => r.Durum == RezervasyonDurumu.Beklemede),

            // Bugün müşteride olan araçlar: onaylı ve tarih aralığı bugünü kapsayan
            AktifKiralama = await context.Rezervasyonlar.CountAsync(r =>
                r.Durum == RezervasyonDurumu.Onaylandi && r.BaslangicTarihi <= bugun && bugun < r.BitisTarihi),

            // Bu ay başlayan onaylı/tamamlanan rezervasyonların toplamı
            BuAyGelir = await context.Rezervasyonlar
                .Where(r => (r.Durum == RezervasyonDurumu.Onaylandi || r.Durum == RezervasyonDurumu.Tamamlandi)
                         && r.BaslangicTarihi >= ayBasi && r.BaslangicTarihi <= bugun.AddMonths(1).AddDays(-bugun.Day))
                .SumAsync(r => r.ToplamUcret),

            BuYilBakimMaliyeti = await context.BakimKayitlari
                .Where(b => b.Tarih >= yilBasi)
                .SumAsync(b => b.Maliyet),

            SonRezervasyonlar = await context.Rezervasyonlar
                .Include(r => r.Arac)
                .Include(r => r.Kullanici)
                .OrderByDescending(r => r.Id)
                .Take(5)
                .ToListAsync(),

            YaklasanTeslimler = await context.Rezervasyonlar
                .Include(r => r.Arac)
                .Include(r => r.Kullanici)
                .Include(r => r.AlisSube)
                .Where(r => r.Durum == RezervasyonDurumu.Onaylandi && r.BaslangicTarihi >= bugun && r.BaslangicTarihi <= haftaSonu)
                .OrderBy(r => r.BaslangicTarihi)
                .Take(5)
                .ToListAsync()
        };

        return View(model);
    }
}
