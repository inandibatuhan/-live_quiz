using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Kullanici;

/// <summary>
/// Tablo ayarlari. AppDbContext bu sinifi otomatik bulur (DbSet gerekmez).
/// </summary>
public class KullaniciGirisiConfiguration : IEntityTypeConfiguration<KullaniciGirisi>
{
    public void Configure(EntityTypeBuilder<KullaniciGirisi> builder)
    {
        builder.ToTable("KullaniciGirisi");
        builder.HasKey(k => k.Id);

        builder.Property(k => k.Ad).IsRequired().HasMaxLength(100);
        builder.Property(k => k.Soyad).IsRequired().HasMaxLength(100);
        builder.Property(k => k.Email).IsRequired().HasMaxLength(256);
        builder.Property(k => k.SifreHash).IsRequired();

        // Ayni e-posta ile ikinci kayit olmasin
        builder.HasIndex(k => k.Email).IsUnique();
    }
}
