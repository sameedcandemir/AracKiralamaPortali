using AracKiralamaPortali.Data;
using AracKiralamaPortali.Models;
using AracKiralamaPortali.Yardimcilar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaPortali.Controllers;

// Müşterinin gördüğü araç listesi (herkese açık).
public class FiloController(AppDbContext context) : Controller
{
    public async Task<IActionResult> Index(FiloFiltre filtre)
    {
        // Bakımdaki araçlar müşteriye gösterilmez.
        var sorgu = context.Araclar
            .Include(a => a.Kategori)
            .Include(a => a.Sube)
            .Where(a => a.Durum != AracDurumu.Bakimda);

        if (filtre.KategoriId != null)
        {
            sorgu = sorgu.Where(a => a.KategoriId == filtre.KategoriId);
        }

        if (filtre.SubeId != null)
        {
            sorgu = sorgu.Where(a => a.SubeId == filtre.SubeId);
        }

        if (filtre.EnAzUcret != null)
        {
            sorgu = sorgu.Where(a => a.GunlukUcret >= filtre.EnAzUcret);
        }

        if (filtre.EnFazlaUcret != null)
        {
            sorgu = sorgu.Where(a => a.GunlukUcret <= filtre.EnFazlaUcret);
        }

        // Tarih seçildiyse yalnızca o tarihlerde müsait araçlar listelenir.
        var gunSayisi = 0;
        if (filtre.Baslangic != null || filtre.Bitis != null)
        {
            if (filtre.Baslangic == null || filtre.Bitis == null)
            {
                ViewData["TarihHatasi"] = "Müsaitlik için alış ve iade tarihini birlikte seçin.";
            }
            else
            {
                var hata = Musaitlik.TarihHatasi(filtre.Baslangic.Value, filtre.Bitis.Value, DateOnly.FromDateTime(DateTime.Today));
                if (hata != null)
                {
                    ViewData["TarihHatasi"] = hata;
                }
                else
                {
                    sorgu = Musaitlik.MusaitOlanlar(sorgu, filtre.Baslangic.Value, filtre.Bitis.Value);
                    gunSayisi = filtre.Bitis.Value.DayNumber - filtre.Baslangic.Value.DayNumber;
                }
            }
        }

        sorgu = filtre.Siralama switch
        {
            "azalan" => sorgu.OrderByDescending(a => a.GunlukUcret),
            "yeni" => sorgu.OrderByDescending(a => a.Yil).ThenBy(a => a.Marka),
            _ => sorgu.OrderBy(a => a.GunlukUcret)
        };

        ViewData["Filtre"] = filtre;
        ViewData["GunSayisi"] = gunSayisi;
        ViewData["Kategoriler"] = new SelectList(await context.Kategoriler.OrderBy(k => k.Ad).ToListAsync(), "Id", "Ad", filtre.KategoriId);
        ViewData["Subeler"] = new SelectList(await context.Subeler.OrderBy(s => s.Sehir).ThenBy(s => s.Ad).ToListAsync(), "Id", "Ad", filtre.SubeId);

        return View(await sorgu.ToListAsync());
    }
}
