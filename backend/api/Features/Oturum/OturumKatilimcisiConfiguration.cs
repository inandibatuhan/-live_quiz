using live_quiz.Features.Kullanici;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Oturum;

public class OturumKatilimcisiConfiguration : IEntityTypeConfiguration<OturumKatilimcisi>
{
    public void Configure(EntityTypeBuilder<OturumKatilimcisi> builder)
    {
        builder.ToTable("OturumKatilimcilari");
        builder.HasKey(k => k.Id);

        builder.Property(k => k.TakmaAd).IsRequired().HasMaxLength(50);
        builder.Property(k => k.BaglantiId).HasMaxLength(100);
        builder.Property(k => k.Anahtar).IsRequired().HasMaxLength(64);

        // Ayni oturumda ayni takma ad iki kez kullanilamaz
        builder.HasIndex(k => new { k.OturumId, k.TakmaAd }).IsUnique();

        builder.HasOne<KullaniciGirisi>()
            .WithMany()
            .HasForeignKey(k => k.KullaniciId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(k => k.Cevaplar)
            .WithOne()
            .HasForeignKey(c => c.KatilimciId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
