using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmlakIlanSitesi.Data;
using EmlakIlanSitesi.Models;

namespace EmlakIlanSitesi.Controllers;

public class IlanResimController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public IlanResimController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [HttpPost]
    public async Task<IActionResult> AddImage(int ilanId, IFormFile dosya)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");

        var ilan = await _context.Ilanlar.FirstOrDefaultAsync(i => i.Id == ilanId && i.KullaniciId == kullaniciId.Value);
        if (ilan == null) return RedirectToAction("Index", "Ilan");

        if (dosya != null && dosya.Length > 0)
        {
            var uploads = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploads);
            var dosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(dosya.FileName);
            var dosyaYolu = Path.Combine(uploads, dosyaAdi);
            using (var stream = new FileStream(dosyaYolu, FileMode.Create))
            {
                await dosya.CopyToAsync(stream);
            }
            var resim = new IlanResim { Yol = "/uploads/" + dosyaAdi, IlanId = ilanId };
            _context.IlanResimler.Add(resim);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Edit", "Ilan", new { id = ilanId });
    }

    public async Task<IActionResult> DeleteImage(int id)
    {
        var kullaniciId = HttpContext.Session.GetInt32("KullaniciId");
        if (kullaniciId == null) return RedirectToAction("Login", "Kullanici");

        var resim = await _context.IlanResimler.Include(r => r.Ilan).FirstOrDefaultAsync(r => r.Id == id);
        if (resim == null || resim.Ilan!.KullaniciId != kullaniciId.Value)
            return RedirectToAction("Index", "Ilan");

        var fizikselYol = Path.Combine(_env.WebRootPath, resim.Yol.TrimStart('/'));
        if (System.IO.File.Exists(fizikselYol))
            System.IO.File.Delete(fizikselYol);

        _context.IlanResimler.Remove(resim);
        await _context.SaveChangesAsync();
        return RedirectToAction("Edit", "Ilan", new { id = resim.IlanId });
    }
}
