using AracKiralamaPortali.Data;
using AracKiralamaPortali.Dto;
using AracKiralamaPortali.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaPortali.Controllers.Api;

/// <summary>Araçlar için Web API: listeleme, getirme, ekleme, güncelleme ve silme.</summary>
[ApiController]
[Route("api/araclar")]
[Produces("application/json")]
public class AraclarApiController(AppDbContext context) : ControllerBase
{
    /// <summary>Tüm araçları listeler. İsteğe bağlı olarak kategori ve şubeye göre süzer.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AracDto>>> Listele(int? kategoriId, int? subeId)
    {
        var sorgu = context.Araclar.Include(a => a.Kategori).Include(a => a.Sube).AsQueryable();

        if (kategoriId != null)
        {
            sorgu = sorgu.Where(a => a.KategoriId == kategoriId);
        }

        if (subeId != null)
        {
            sorgu = sorgu.Where(a => a.SubeId == subeId);
        }

        var araclar = await sorgu.OrderBy(a => a.Id).ToListAsync();
        return araclar.Select(AracDto.Olustur).ToList();
    }

    /// <summary>Id'si verilen aracı getirir.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AracDto>> Getir(int id)
    {
        var arac = await context.Araclar
            .Include(a => a.Kategori)
            .Include(a => a.Sube)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (arac == null)
        {
            return Problem(statusCode: 404, title: "Araç bulunamadı.", detail: $"{id} numaralı araç yok.");
        }

        return AracDto.Olustur(arac);
    }

    /// <summary>Yeni araç ekler (yalnızca Admin).</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AracDto>> Ekle(AracKaydetDto dto)
    {
        var plaka = PlakaDuzenle(dto.Plaka);

        await IliskileriKontrolEt(dto);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (await context.Araclar.AnyAsync(a => a.Plaka == plaka))
        {
            return Problem(statusCode: 409, title: "Plaka kullanımda.", detail: $"{plaka} plakalı bir araç zaten var.");
        }

        var arac = new Arac();
        AlanlariKopyala(dto, arac, plaka);
        context.Araclar.Add(arac);
        await context.SaveChangesAsync();

        await context.Entry(arac).Reference(a => a.Kategori).LoadAsync();
        await context.Entry(arac).Reference(a => a.Sube).LoadAsync();

        // 201 Created: cevabın Location başlığında yeni aracın adresi olur.
        return CreatedAtAction(nameof(Getir), new { id = arac.Id }, AracDto.Olustur(arac));
    }

    /// <summary>Var olan aracı günceller (yalnızca Admin).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Guncelle(int id, AracKaydetDto dto)
    {
        var arac = await context.Araclar.FindAsync(id);
        if (arac == null)
        {
            return Problem(statusCode: 404, title: "Araç bulunamadı.", detail: $"{id} numaralı araç yok.");
        }

        var plaka = PlakaDuzenle(dto.Plaka);

        await IliskileriKontrolEt(dto);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (await context.Araclar.AnyAsync(a => a.Plaka == plaka && a.Id != id))
        {
            return Problem(statusCode: 409, title: "Plaka kullanımda.", detail: $"{plaka} plakalı başka bir araç var.");
        }

        AlanlariKopyala(dto, arac, plaka);
        await context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Aracı siler (yalnızca Admin). Rezervasyon veya bakım geçmişi olan araç silinemez.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Sil(int id)
    {
        var arac = await context.Araclar
            .Include(a => a.Rezervasyonlar)
            .Include(a => a.BakimKayitlari)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (arac == null)
        {
            return Problem(statusCode: 404, title: "Araç bulunamadı.", detail: $"{id} numaralı araç yok.");
        }

        if (arac.Rezervasyonlar.Count > 0 || arac.BakimKayitlari.Count > 0)
        {
            return Problem(statusCode: 409, title: "Araç silinemez.", detail: "Aracın rezervasyon veya bakım geçmişi var.");
        }

        context.Araclar.Remove(arac);
        await context.SaveChangesAsync();

        return NoContent();
    }

    // Gönderilen kategori ve şube veritabanında var mı?
    private async Task IliskileriKontrolEt(AracKaydetDto dto)
    {
        if (dto.KategoriId != null && !await context.Kategoriler.AnyAsync(k => k.Id == dto.KategoriId))
        {
            ModelState.AddModelError(nameof(dto.KategoriId), "Böyle bir kategori yok.");
        }

        if (dto.SubeId != null && !await context.Subeler.AnyAsync(s => s.Id == dto.SubeId))
        {
            ModelState.AddModelError(nameof(dto.SubeId), "Böyle bir şube yok.");
        }
    }

    private static void AlanlariKopyala(AracKaydetDto dto, Arac arac, string plaka)
    {
        arac.Marka = dto.Marka;
        arac.Model = dto.Model;
        arac.Yil = dto.Yil;
        arac.Plaka = plaka;
        arac.YakitTuru = dto.YakitTuru;
        arac.Vites = dto.Vites;
        arac.GunlukUcret = dto.GunlukUcret;
        arac.Durum = dto.Durum;
        arac.KategoriId = dto.KategoriId;
        arac.SubeId = dto.SubeId;
    }

    private static string PlakaDuzenle(string? plaka)
    {
        var parcalar = (plaka ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', parcalar).ToUpperInvariant();
    }
}
