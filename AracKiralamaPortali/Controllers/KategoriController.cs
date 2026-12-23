using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaPortali.Controllers;

[Authorize(Roles = "Admin")]
public class KategoriController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index(string? arama)
    {
        var sorgu = context.Kategoriler.Include(k => k.Araclar).AsQueryable();

        if (!string.IsNullOrWhiteSpace(arama))
        {
            // ILike: PostgreSQL'de büyük/küçük harf duyarsız arama
            sorgu = sorgu.Where(k => EF.Functions.ILike(k.Ad, $"%{arama}%"));
        }

        ViewData["Arama"] = arama;
        return View(await sorgu.OrderBy(k => k.Ad).ToListAsync());
    }

    public async Task<IActionResult> Detay(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var kategori = await context.Kategoriler
            .Include(k => k.Araclar)
            .FirstOrDefaultAsync(k => k.Id == id);

        if (kategori == null)
        {
            return NotFound();
        }

        return View(kategori);
    }

    public IActionResult Ekle()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle([Bind("Ad,Aciklama")] Kategori kategori)
    {
        if (!ModelState.IsValid)
        {
            return View(kategori);
        }

        context.Kategoriler.Add(kategori);
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"\"{kategori.Ad}\" kategorisi eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var kategori = await context.Kategoriler.FindAsync(id);
        if (kategori == null)
        {
            return NotFound();
        }

        return View(kategori);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(int id, [Bind("Id,Ad,Aciklama")] Kategori kategori)
    {
        if (id != kategori.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(kategori);
        }

        var kayit = await context.Kategoriler.FindAsync(id);
        if (kayit == null)
        {
            return NotFound();
        }

        kayit.Ad = kategori.Ad;
        kayit.Aciklama = kategori.Aciklama;
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"\"{kayit.Ad}\" kategorisi güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Sil(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var kategori = await context.Kategoriler
            .Include(k => k.Araclar)
            .FirstOrDefaultAsync(k => k.Id == id);

        if (kategori == null)
        {
            return NotFound();
        }

        return View(kategori);
    }

    [HttpPost, ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnay(int id)
    {
        var kategori = await context.Kategoriler
            .Include(k => k.Araclar)
            .FirstOrDefaultAsync(k => k.Id == id);

        if (kategori == null)
        {
            return NotFound();
        }

        // Veritabanında Restrict kuralı var; araçlı kategoriyi silmeye çalışmadan önce kullanıcıya söylüyoruz.
        if (kategori.Araclar.Count > 0)
        {
            TempData["Hata"] = $"\"{kategori.Ad}\" kategorisinde {kategori.Araclar.Count} araç var. Önce araçları başka kategoriye taşıyın.";
            return RedirectToAction(nameof(Index));
        }

        context.Kategoriler.Remove(kategori);
        await context.SaveChangesAsync();

        TempData["Mesaj"] = $"\"{kategori.Ad}\" kategorisi silindi.";
        return RedirectToAction(nameof(Index));
    }
}
