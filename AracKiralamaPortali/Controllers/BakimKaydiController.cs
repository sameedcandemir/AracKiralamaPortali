using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaPortali.Controllers;

[Authorize(Roles = "Admin")]
public class BakimKaydiController(AppDbContext context) : Controller
{
    public static readonly string[] BakimTurleri = ["Periyodik Bakım", "Lastik Değişimi", "Fren Bakımı", "Muayene", "Kaporta / Boya", "Arıza Onarımı"];

    public async Task<IActionResult> Index(int? aracId)
    {
        var sorgu = context.BakimKayitlari.Include(b => b.Arac).AsQueryable();

        if (aracId != null)
        {
            sorgu = sorgu.Where(b => b.AracId == aracId);
        }

        var kayitlar = await sorgu.OrderByDescending(b => b.Tarih).ToListAsync();

        ViewData["ToplamMaliyet"] = kayitlar.Sum(b => b.Maliyet);
        ViewData["Araclar"] = await AracListesi(aracId);
        return View(kayitlar);
    }

    public async Task<IActionResult> Ekle(int? aracId)
    {
        ViewData["Araclar"] = await AracListesi(aracId);
        return View(new BakimKaydi { AracId = aracId, Tarih = DateOnly.FromDateTime(DateTime.Today) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle([Bind("AracId,Tarih,BakimTuru,Aciklama,Maliyet")] BakimKaydi kayit)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Araclar"] = await AracListesi(kayit.AracId);
            return View(kayit);
        }

        context.BakimKayitlari.Add(kayit);
        await context.SaveChangesAsync();

        TempData["Mesaj"] = "Bakım kaydı eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var kayit = await context.BakimKayitlari.FindAsync(id);
        if (kayit == null)
        {
            return NotFound();
        }

        ViewData["Araclar"] = await AracListesi(kayit.AracId);
        return View(kayit);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, [Bind("Id,AracId,Tarih,BakimTuru,Aciklama,Maliyet")] BakimKaydi kayit)
    {
        if (id != kayit.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            ViewData["Araclar"] = await AracListesi(kayit.AracId);
            return View(kayit);
        }

        var mevcut = await context.BakimKayitlari.FindAsync(id);
        if (mevcut == null)
        {
            return NotFound();
        }

        mevcut.AracId = kayit.AracId;
        mevcut.Tarih = kayit.Tarih;
        mevcut.BakimTuru = kayit.BakimTuru;
        mevcut.Aciklama = kayit.Aciklama;
        mevcut.Maliyet = kayit.Maliyet;
        await context.SaveChangesAsync();

        TempData["Mesaj"] = "Bakım kaydı güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var kayit = await context.BakimKayitlari.Include(b => b.Arac).FirstOrDefaultAsync(b => b.Id == id);
        if (kayit == null)
        {
            return NotFound();
        }

        return View(kayit);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var kayit = await context.BakimKayitlari.FindAsync(id);
        if (kayit == null)
        {
            return NotFound();
        }

        context.BakimKayitlari.Remove(kayit);
        await context.SaveChangesAsync();

        TempData["Mesaj"] = "Bakım kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<SelectList> AracListesi(int? seciliId)
    {
        var araclar = await context.Araclar
            .OrderBy(a => a.Marka).ThenBy(a => a.Model)
            .Select(a => new { a.Id, Ad = a.Marka + " " + a.Model + " (" + a.Plaka + ")" })
            .ToListAsync();

        return new SelectList(araclar, "Id", "Ad", seciliId);
    }
}
