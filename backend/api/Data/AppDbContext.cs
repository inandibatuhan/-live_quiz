using Microsoft.EntityFrameworkCore;

namespace live_quiz.Data;

/// <summary>
/// Uygulamanin veritabani baglami.
/// DbSet EKLEMEYIN: her entity kendi feature klasorundeki
/// IEntityTypeConfiguration sinifi ile modele otomatik eklenir
/// (bkz. Features/Kullanici/KullaniciGirisiConfiguration.cs).
/// Boylece herkes ayni dosyayi degistirmez ve merge cakismasi olmaz.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
