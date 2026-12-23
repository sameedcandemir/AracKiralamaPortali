using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaPortali.Controllers;

// Yöneticinin tüm rezervasyonları görüp onayladığı, iptal ettiği ve tamamladığı sayfa.
[Authorize(Roles = "Admin")]
public class RezervasyonYonetimiController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index(RezervasyonDurumu? durum, string? arama)
    {
        var sorgu = context.Rezervasyonlar
            .Include(r => r.Arac)
            .Include(r => r.Kullanici)
            .Include(r => r.AlisSube)
            .Include(r => r.IadeSube)
            .AsQueryable();

        if (durum != null)
        {
            sorgu = sorgu.Where(r => r.Durum == durum);
        }

        if (!string.IsNullOrWhiteSpace(arama))
        {
            sorgu = sorgu.Where(r => EF.Functions.ILike(r.Kullanici!.Email!, $"%{arama}%")
                                  || EF.Functions.ILike(r.Kullanici!.Ad + " " + r.Kullanici.Soyad, $"%{arama}%")
                                  || EF.Functions.ILike(r.Arac!.Plaka, $"%{arama}%"));
        }

        // Her durumdan kaç rezervasyon var? (sekmelerdeki sayılar)
        ViewData["Sayilar"] = await context.Rezervasyonlar
            .GroupBy(r => r.Durum)
            .ToDictionaryAsync(g => g.Key, g => g.Count());
        ViewData["SeciliDurum"] = durum;
        ViewData["Arama"] = arama;

        // Bekleyenler en üstte, sonra en yakın tarihli
        var liste = await sorgu
            .OrderBy(r => r.Durum == RezervasyonDurumu.Beklemede ? 0 : 1)
            .ThenBy(r => r.BaslangicTarihi)
            .ToListAsync();

        return View(liste);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Onayla(int id)
    {
        var rezervasyon = await context.Rezervasyonlar.Include(r => r.Arac).FirstOrDefaultAsync(r => r.Id == id);
        if (rezervasyon == null)
        {
            return NotFound();
        }

        if (rezervasyon.Durum != RezervasyonDurumu.Beklemede)
        {
            TempData["Hata"] = $"#{id} yalnızca beklemedeyken onaylanabilir.";
            return RedirectToAction(nameof(Index));
        }

        // Aynı araçta bu tarihlerle çakışan başka bir ONAYLI rezervasyon var mı?
        var cakisiyor = await context.Rezervasyonlar.AnyAsync(r =>
            r.Id != id &&
            r.AracId == rezervasyon.AracId &&
            r.Durum == RezervasyonDurumu.Onaylandi &&
            r.BaslangicTarihi < rezervasyon.BitisTarihi && rezervasyon.BaslangicTarihi < r.BitisTarihi);

        if (cakisiyor)
        {
            TempData["Hata"] = $"#{id} onaylanamadı: aynı tarihlerde bu araç için onaylı başka bir rezervasyon var.";
            return RedirectToAction(nameof(Index));
        }

        if (rezervasyon.Arac?.Durum == AracDurumu.Bakimda)
        {
            TempData["Hata"] = $"#{id} onaylanamadı: araç bakımda.";
            return RedirectToAction(nameof(Index));
        }

        rezervasyon.Durum = RezervasyonDurumu.Onaylandi;
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"#{id} numaralı rezervasyon onaylandı.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Iptal(int id)
    {
        var rezervasyon = await context.Rezervasyonlar.FindAsync(id);
        if (rezervasyon == null)
        {
            return NotFound();
        }

        if (!Musaitlik.AraciMesgulEder(rezervasyon.Durum))
        {
            TempData["Hata"] = $"#{id} zaten kapanmış (iptal veya tamamlandı).";
            return RedirectToAction(nameof(Index));
        }

        rezervasyon.Durum = RezervasyonDurumu.Iptal;
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"#{id} numaralı rezervasyon iptal edildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tamamla(int id)
    {
        var rezervasyon = await context.Rezervasyonlar.FindAsync(id);
        if (rezervasyon == null)
        {
            return NotFound();
        }

        // Yalnızca onaylı ve alış günü gelmiş rezervasyon tamamlanabilir (araç iade edildi).
        if (rezervasyon.Durum != RezervasyonDurumu.Onaylandi || rezervasyon.BaslangicTarihi > DateOnly.FromDateTime(DateTime.Today))
        {
            TempData["Hata"] = $"#{id} tamamlanamaz: yalnızca onaylı ve başlamış rezervasyon tamamlanabilir.";
            return RedirectToAction(nameof(Index));
        }

        rezervasyon.Durum = RezervasyonDurumu.Tamamlandi;
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"#{id} numaralı rezervasyon tamamlandı.";
        return RedirectToAction(nameof(Index));
    }
}
