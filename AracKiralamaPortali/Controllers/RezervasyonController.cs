using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Yardimcilar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaPortali.Controllers;

// Rezervasyon işlemleri giriş yapmış kullanıcılar içindir.
[Authorize]
public class RezervasyonController(AppDbContext context, UserManager<Kullanici> userManager) : Controller
{
    // Giriş yapan kullanıcının kendi rezervasyonları
    public async Task<IActionResult> Rezervasyonlarim()
    {
        var kullaniciId = userManager.GetUserId(User);

        var rezervasyonlar = await context.Rezervasyonlar
            .Include(r => r.Arac).ThenInclude(a => a!.Kategori)
            .Include(r => r.AlisSube)
            .Include(r => r.IadeSube)
            .Where(r => r.KullaniciId == kullaniciId)
            .OrderByDescending(r => r.BaslangicTarihi)
            .ToListAsync();

        return View(rezervasyonlar);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Iptal(int id)
    {
        var kullaniciId = userManager.GetUserId(User);

        // Yalnızca kendi rezervasyonu: başkasının numarası denenirse "bulunamadı" deriz.
        var rezervasyon = await context.Rezervasyonlar
            .Include(r => r.Arac)
            .FirstOrDefaultAsync(r => r.Id == id && r.KullaniciId == kullaniciId);

        if (rezervasyon == null)
        {
            return NotFound();
        }

        if (!RezervasyonKurallari.MusteriIptalEdebilir(rezervasyon, DateOnly.FromDateTime(DateTime.Today)))
        {
            TempData["Hata"] = "Bu rezervasyon iptal edilemez: başlamış, geçmiş ya da zaten kapanmış.";
            return RedirectToAction(nameof(Rezervasyonlarim));
        }

        // Kayıt silinmez, durumu değişir; böylece geçmiş korunur ve tarih başkasına açılır.
        rezervasyon.Durum = RezervasyonDurumu.Iptal;
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"#{rezervasyon.Id} numaralı rezervasyon ({rezervasyon.Arac?.Marka} {rezervasyon.Arac?.Model}) iptal edildi.";
        return RedirectToAction(nameof(Rezervasyonlarim));
    }

    public async Task<IActionResult> Olustur(int aracId, DateOnly? baslangic, DateOnly? bitis)
    {
        var arac = await AraciGetir(aracId);
        if (arac == null)
        {
            return NotFound();
        }

        if (arac.Durum == AracDurumu.Bakimda)
        {
            TempData["Hata"] = $"{arac.Marka} {arac.Model} şu an bakımda; rezervasyon yapılamaz.";
            return RedirectToAction("Detay", "Filo", new { id = aracId });
        }

        var model = new RezervasyonViewModel
        {
            AracId = aracId,
            BaslangicTarihi = baslangic,
            BitisTarihi = bitis,
            IadeSubeId = arac.SubeId // varsayılan: aracı aldığı şubeye iade
        };

        await FormVerisiniHazirla(arac, model.IadeSubeId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Olustur(RezervasyonViewModel model)
    {
        var arac = await AraciGetir(model.AracId);
        if (arac == null)
        {
            return NotFound();
        }

        if (arac.Durum == AracDurumu.Bakimda)
        {
            ModelState.AddModelError(string.Empty, "Bu araç şu an bakımda; rezervasyon yapılamaz.");
        }

        if (model.IadeSubeId != null && !await context.Subeler.AnyAsync(s => s.Id == model.IadeSubeId))
        {
            ModelState.AddModelError(nameof(model.IadeSubeId), "Böyle bir şube yok.");
        }

        if (model.BaslangicTarihi != null && model.BitisTarihi != null)
        {
            var baslangic = model.BaslangicTarihi.Value;
            var bitis = model.BitisTarihi.Value;

            var tarihHatasi = Musaitlik.TarihHatasi(baslangic, bitis, DateOnly.FromDateTime(DateTime.Today));
            if (tarihHatasi != null)
            {
                ModelState.AddModelError(nameof(model.BitisTarihi), tarihHatasi);
            }
            else
            {
                // Çakışma kontrolü: aynı araçta bu tarihlerle kesişen bekleyen/onaylı rezervasyon var mı?
                var cakisiyor = await context.Rezervasyonlar.AnyAsync(r =>
                    r.AracId == arac.Id &&
                    (r.Durum == RezervasyonDurumu.Beklemede || r.Durum == RezervasyonDurumu.Onaylandi) &&
                    r.BaslangicTarihi < bitis && baslangic < r.BitisTarihi);

                if (cakisiyor)
                {
                    ModelState.AddModelError(string.Empty, "Seçtiğiniz tarihlerde bu araç dolu. Lütfen başka tarih seçin.");
                }
            }
        }

        if (!ModelState.IsValid)
        {
            await FormVerisiniHazirla(arac, model.IadeSubeId);
            return View(model);
        }

        var rezervasyon = new Rezervasyon
        {
            KullaniciId = userManager.GetUserId(User)!,
            AracId = arac.Id,
            AlisSubeId = arac.SubeId, // araç bulunduğu şubeden teslim alınır
            IadeSubeId = model.IadeSubeId,
            BaslangicTarihi = model.BaslangicTarihi!.Value,
            BitisTarihi = model.BitisTarihi!.Value,
            ToplamUcret = Ucret.Toplam(arac.GunlukUcret, model.BaslangicTarihi.Value, model.BitisTarihi.Value),
            Durum = RezervasyonDurumu.Beklemede
        };

        context.Rezervasyonlar.Add(rezervasyon);
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"Rezervasyonunuz alındı: {arac.Marka} {arac.Model}, toplam {Bicim.Para(rezervasyon.ToplamUcret)}. Yönetici onayından sonra kesinleşecek.";
        return RedirectToAction(nameof(Rezervasyonlarim));
    }

    private Task<Arac?> AraciGetir(int aracId)
    {
        return context.Araclar
            .Include(a => a.Kategori)
            .Include(a => a.Sube)
            .FirstOrDefaultAsync(a => a.Id == aracId);
    }

    private async Task FormVerisiniHazirla(Arac arac, int? seciliIadeSubeId)
    {
        ViewData["Arac"] = arac;
        ViewData["Subeler"] = new SelectList(
            await context.Subeler.OrderBy(s => s.Sehir).ThenBy(s => s.Ad)
                .Select(s => new { s.Id, Ad = s.Ad + " (" + s.Sehir + ")" }).ToListAsync(),
            "Id", "Ad", seciliIadeSubeId);
    }
}
