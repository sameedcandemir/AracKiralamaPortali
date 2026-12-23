using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaPortali.Controllers;

[Authorize(Roles = "Admin")]
public class AracController(AppDbContext context, IWebHostEnvironment ortam) : Controller
{
    public static readonly string[] YakitTurleri = ["Benzin", "Dizel", "Hibrit", "Elektrik", "LPG"];
    public static readonly string[] VitesTurleri = ["Manuel", "Otomatik"];

    private static readonly string[] IzinliUzantilar = [".jpg", ".jpeg", ".png", ".webp"];
    private const long EnBuyukBoyut = 5 * 1024 * 1024; // 5 MB

    public async Task<IActionResult> Index(string? arama, int? kategoriId, int? subeId, AracDurumu? durum)
    {
        var sorgu = context.Araclar
            .Include(a => a.Kategori)
            .Include(a => a.Sube)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            sorgu = sorgu.Where(a => EF.Functions.ILike(a.Marka, $"%{arama}%")
                                  || EF.Functions.ILike(a.Model, $"%{arama}%")
                                  || EF.Functions.ILike(a.Plaka, $"%{arama}%"));
        }

        if (kategoriId != null)
        {
            sorgu = sorgu.Where(a => a.KategoriId == kategoriId);
        }

        if (subeId != null)
        {
            sorgu = sorgu.Where(a => a.SubeId == subeId);
        }

        if (durum != null)
        {
            sorgu = sorgu.Where(a => a.Durum == durum);
        }

        ViewData["Arama"] = arama;
        ViewData["SeciliDurum"] = durum;
        ViewData["Kategoriler"] = new SelectList(await context.Kategoriler.OrderBy(k => k.Ad).ToListAsync(), "Id", "Ad", kategoriId);
        ViewData["Subeler"] = new SelectList(await context.Subeler.OrderBy(s => s.Ad).ToListAsync(), "Id", "Ad", subeId);

        return View(await sorgu.OrderBy(a => a.Marka).ThenBy(a => a.Model).ToListAsync());
    }

    public async Task<IActionResult> Detay(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var arac = await context.Araclar
            .Include(a => a.Kategori)
            .Include(a => a.Sube)
            .Include(a => a.Rezervasyonlar)
            .Include(a => a.BakimKayitlari)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (arac == null)
        {
            return NotFound();
        }

        return View(arac);
    }

    public async Task<IActionResult> Ekle()
    {
        await ListeleriDoldur(null);
        return View(new Arac { Yil = DateTime.Today.Year });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(
        [Bind("Marka,Model,Yil,Plaka,YakitTuru,Vites,GunlukUcret,Durum,KategoriId,SubeId")] Arac arac,
        IFormFile? fotograf)
    {
        arac.Plaka = PlakaDuzenle(arac.Plaka);

        if (await context.Araclar.AnyAsync(a => a.Plaka == arac.Plaka))
        {
            ModelState.AddModelError(nameof(Arac.Plaka), "Bu plakayla kayıtlı bir araç zaten var.");
        }

        FotografKontrolEt(fotograf);

        if (!ModelState.IsValid)
        {
            await ListeleriDoldur(arac);
            return View(arac);
        }

        if (fotograf != null && fotograf.Length > 0)
        {
            arac.FotografYolu = await FotografKaydet(fotograf);
        }

        context.Araclar.Add(arac);
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"{arac.Marka} {arac.Model} ({arac.Plaka}) eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var arac = await context.Araclar.FindAsync(id);
        if (arac == null)
        {
            return NotFound();
        }

        await ListeleriDoldur(arac);
        return View(arac);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(
        int id,
        [Bind("Id,Marka,Model,Yil,Plaka,YakitTuru,Vites,GunlukUcret,Durum,KategoriId,SubeId")] Arac arac,
        IFormFile? fotograf)
    {
        if (id != arac.Id)
        {
            return NotFound();
        }

        var kayit = await context.Araclar.FindAsync(id);
        if (kayit == null)
        {
            return NotFound();
        }

        arac.Plaka = PlakaDuzenle(arac.Plaka);

        if (await context.Araclar.AnyAsync(a => a.Plaka == arac.Plaka && a.Id != id))
        {
            ModelState.AddModelError(nameof(Arac.Plaka), "Bu plakayla kayıtlı başka bir araç var.");
        }

        FotografKontrolEt(fotograf);

        if (!ModelState.IsValid)
        {
            arac.FotografYolu = kayit.FotografYolu;
            await ListeleriDoldur(arac);
            return View(arac);
        }

        kayit.Marka = arac.Marka;
        kayit.Model = arac.Model;
        kayit.Yil = arac.Yil;
        kayit.Plaka = arac.Plaka;
        kayit.YakitTuru = arac.YakitTuru;
        kayit.Vites = arac.Vites;
        kayit.GunlukUcret = arac.GunlukUcret;
        kayit.Durum = arac.Durum;
        kayit.KategoriId = arac.KategoriId;
        kayit.SubeId = arac.SubeId;

        // Yeni fotoğraf seçildiyse eskisini silip yenisini kaydediyoruz.
        if (fotograf != null && fotograf.Length > 0)
        {
            FotografSil(kayit.FotografYolu);
            kayit.FotografYolu = await FotografKaydet(fotograf);
        }

        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"{kayit.Marka} {kayit.Model} güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var arac = await context.Araclar
            .Include(a => a.Kategori)
            .Include(a => a.Sube)
            .Include(a => a.Rezervasyonlar)
            .Include(a => a.BakimKayitlari)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (arac == null)
        {
            return NotFound();
        }

        return View(arac);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var arac = await context.Araclar
            .Include(a => a.Rezervasyonlar)
            .Include(a => a.BakimKayitlari)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (arac == null)
        {
            return NotFound();
        }

        // Rezervasyon veya bakım geçmişi olan araç silinmez (Restrict); durumunu değiştirmek yeterli.
        if (arac.Rezervasyonlar.Count > 0 || arac.BakimKayitlari.Count > 0)
        {
            TempData["Hata"] = $"{arac.Marka} {arac.Model} geçmiş kayıtları olduğu için silinemedi. Araç kullanılmayacaksa durumunu değiştirin.";
            return RedirectToAction(nameof(Index));
        }

        FotografSil(arac.FotografYolu);
        context.Araclar.Remove(arac);
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"{arac.Marka} {arac.Model} silindi.";
        return RedirectToAction(nameof(Index));
    }

    // "34 abc 101 " -> "34 ABC 101": aynı plaka farklı yazılıp iki kez kaydedilmesin.
    private static string PlakaDuzenle(string? plaka)
    {
        var parcalar = (plaka ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', parcalar).ToUpperInvariant();
    }

    private void FotografKontrolEt(IFormFile? fotograf)
    {
        if (fotograf == null || fotograf.Length == 0)
        {
            return;
        }

        var uzanti = Path.GetExtension(fotograf.FileName).ToLowerInvariant();
        if (!IzinliUzantilar.Contains(uzanti) || !fotograf.ContentType.StartsWith("image/"))
        {
            ModelState.AddModelError("fotograf", "Yalnızca JPG, PNG veya WEBP fotoğraf yükleyebilirsiniz.");
        }

        if (fotograf.Length > EnBuyukBoyut)
        {
            ModelState.AddModelError("fotograf", "Fotoğraf en fazla 5 MB olabilir.");
        }
    }

    // Dosyayı wwwroot/uploads/araclar klasörüne benzersiz bir adla kaydeder.
    private async Task<string> FotografKaydet(IFormFile fotograf)
    {
        var klasor = Path.Combine(ortam.WebRootPath, "uploads", "araclar");
        Directory.CreateDirectory(klasor);

        var dosyaAdi = Guid.NewGuid().ToString("N") + Path.GetExtension(fotograf.FileName).ToLowerInvariant();
        using (var akis = new FileStream(Path.Combine(klasor, dosyaAdi), FileMode.Create))
        {
            await fotograf.CopyToAsync(akis);
        }

        return "/uploads/araclar/" + dosyaAdi;
    }

    private void FotografSil(string? yol)
    {
        // Yalnızca yüklenen fotoğraflar silinir.
        if (string.IsNullOrEmpty(yol) || !yol.StartsWith("/uploads/araclar/"))
        {
            return;
        }

        var tamYol = Path.Combine(ortam.WebRootPath, yol.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(tamYol))
        {
            System.IO.File.Delete(tamYol);
        }
    }

    private async Task ListeleriDoldur(Arac? arac)
    {
        ViewData["Kategoriler"] = new SelectList(await context.Kategoriler.OrderBy(k => k.Ad).ToListAsync(), "Id", "Ad", arac?.KategoriId);
        ViewData["Subeler"] = new SelectList(await context.Subeler.OrderBy(s => s.Ad).ToListAsync(), "Id", "Ad", arac?.SubeId);
        ViewData["YakitTurleri"] = new SelectList(YakitTurleri, arac?.YakitTuru);
        ViewData["VitesTurleri"] = new SelectList(VitesTurleri, arac?.Vites);
    }
}
