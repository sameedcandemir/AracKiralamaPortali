using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaPortali.Controllers;

[Authorize(Roles = "Admin")]
public class SubeController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index(string? arama, string? sehir)
    {
        var sorgu = context.Subeler.Include(s => s.Araclar).AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            sorgu = sorgu.Where(s => EF.Functions.ILike(s.Ad, $"%{arama}%") || EF.Functions.ILike(s.Adres, $"%{arama}%"));
        }

        if (!string.IsNullOrWhiteSpace(sehir))
        {
            sorgu = sorgu.Where(s => s.Sehir == sehir);
        }

        // Şehir açılır listesi veritabanındaki şehirlerden doldurulur.
        var sehirler = await context.Subeler.Select(s => s.Sehir).Distinct().OrderBy(s => s).ToListAsync();
        ViewData["Sehirler"] = new SelectList(sehirler, sehir);
        ViewData["Arama"] = arama;

        return View(await sorgu.OrderBy(s => s.Sehir).ThenBy(s => s.Ad).ToListAsync());
    }

    public async Task<IActionResult> Detay(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var sube = await context.Subeler
            .Include(s => s.Araclar)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sube == null)
        {
            return NotFound();
        }

        return View(sube);
    }

    public IActionResult Ekle()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle([Bind("Ad,Sehir,Adres,Telefon")] Sube sube)
    {
        if (!ModelState.IsValid)
        {
            return View(sube);
        }

        context.Subeler.Add(sube);
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"\"{sube.Ad}\" eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var sube = await context.Subeler.FindAsync(id);
        if (sube == null)
        {
            return NotFound();
        }

        return View(sube);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, [Bind("Id,Ad,Sehir,Adres,Telefon")] Sube sube)
    {
        if (id != sube.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(sube);
        }

        var kayit = await context.Subeler.FindAsync(id);
        if (kayit == null)
        {
            return NotFound();
        }

        kayit.Ad = sube.Ad;
        kayit.Sehir = sube.Sehir;
        kayit.Adres = sube.Adres;
        kayit.Telefon = sube.Telefon;
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"\"{kayit.Ad}\" güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var sube = await context.Subeler
            .Include(s => s.Araclar)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sube == null)
        {
            return NotFound();
        }

        ViewData["RezervasyonSayisi"] = await RezervasyonSayisi(sube.Id);
        return View(sube);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var sube = await context.Subeler
            .Include(s => s.Araclar)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sube == null)
        {
            return NotFound();
        }

        // Restrict kuralı: araçları veya rezervasyonu olan şube silinemez.
        if (sube.Araclar.Count > 0 || await RezervasyonSayisi(id) > 0)
        {
            TempData["Hata"] = $"\"{sube.Ad}\" kullanımda olduğu için silinemedi.";
            return RedirectToAction(nameof(Index));
        }

        context.Subeler.Remove(sube);
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"\"{sube.Ad}\" silindi.";
        return RedirectToAction(nameof(Index));
    }

    // Şube bir rezervasyonda alış ya da iade şubesi olarak geçiyor mu?
    private Task<int> RezervasyonSayisi(int subeId)
    {
        return context.Rezervasyonlar.CountAsync(r => r.AlisSubeId == subeId || r.IadeSubeId == subeId);
    }
}
