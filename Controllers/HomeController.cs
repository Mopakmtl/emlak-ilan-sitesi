using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmlakIlanSitesi.Data;

namespace EmlakIlanSitesi.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? sehir, int? odaSayisi, string? tip)
    {
        var ilanlar = _context.Ilanlar.Include(i => i.Kullanici).AsQueryable();
        if (!string.IsNullOrEmpty(sehir))
            ilanlar = ilanlar.Where(i => i.Sehir.Contains(sehir));
        if (odaSayisi.HasValue)
            ilanlar = ilanlar.Where(i => i.OdaSayisi == odaSayisi.Value);
        if (!string.IsNullOrEmpty(tip))
            ilanlar = ilanlar.Where(i => i.Tip == tip);
        ViewBag.Sehir = sehir;
        ViewBag.OdaSayisi = odaSayisi;
        ViewBag.Tip = tip;
        return View(await ilanlar.OrderByDescending(i => i.YayinTarihi).ToListAsync());
    }

    public IActionResult About() => View();
}
