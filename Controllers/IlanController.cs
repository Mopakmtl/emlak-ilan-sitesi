using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmlakIlanSitesi.Data;
using EmlakIlanSitesi.Models;

namespace EmlakIlanSitesi.Controllers;

public class IlanController : Controller
{
    private readonly AppDbContext _context;

    public IlanController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        var ilanlar = await _context.Ilanlar
            .Include(i => i.IlanResimler)
            .Where(i => i.KullaniciId == kullaniciId.Value)
            .OrderByDescending(i => i.YayinTarihi)
            .ToListAsync();
        return View(ilanlar);
    }

    public IActionResult Create()
    {
        if (HttpContext.Session.GetInt32("KullaniciId") == null)
            return RedirectToAction("Login", "Kullanici");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Ilan ilan)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        ilan.KullaniciId = kullaniciId.Value;
        ilan.YayinTarihi = DateTime.Now;
        _context.Ilanlar.Add(ilan);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        var ilan = await _context.Ilanlar.FirstOrDefaultAsync(i => i.Id == id && i.KullaniciId == kullaniciId.Value);
        if (ilan == null) return RedirectToAction("Index");
        return View(ilan);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Ilan ilan)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        var existing = await _context.Ilanlar.FirstOrDefaultAsync(i => i.Id == ilan.Id && i.KullaniciId == kullaniciId.Value);
        if (existing == null) return RedirectToAction("Index");
        existing.Baslik = ilan.Baslik;
        existing.Fiyat = ilan.Fiyat;
        existing.Metrekare = ilan.Metrekare;
        existing.OdaSayisi = ilan.OdaSayisi;
        existing.Sehir = ilan.Sehir;
        existing.Tip = ilan.Tip;
        existing.Aciklama = ilan.Aciklama;
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");
        var ilan = await _context.Ilanlar.FirstOrDefaultAsync(i => i.Id == id && i.KullaniciId == kullaniciId.Value);
        if (ilan == null) return RedirectToAction("Index");
        _context.Ilanlar.Remove(ilan);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Details(int id)
    {
        var ilan = await _context.Ilanlar
            .Include(i => i.Kullanici)
            .Include(i => i.IlanResimler)
            .FirstOrDefaultAsync(i => i.Id == id);
        if (ilan == null) return RedirectToAction("Index", "Home");
        return View(ilan);
    }
}
