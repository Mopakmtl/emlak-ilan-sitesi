using Microsoft.EntityFrameworkCore;
using EmlakIlanSitesi.Models;

namespace EmlakIlanSitesi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Kullanici> Kullanicilar { get; set; }
    public DbSet<Ilan> Ilanlar { get; set; }
    public DbSet<IlanResim> IlanResimler { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ilan>()
            .HasOne(i => i.Kullanici)
            .WithMany()
            .HasForeignKey(i => i.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IlanResim>()
            .HasOne(ir => ir.Ilan)
            .WithMany(i => i.IlanResimler)
            .HasForeignKey(ir => ir.IlanId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
