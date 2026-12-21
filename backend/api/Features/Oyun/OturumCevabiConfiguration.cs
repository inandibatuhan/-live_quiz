using live_quiz.Features.Oturum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Oyun;

public class OturumCevabiConfiguration : IEntityTypeConfiguration<OturumCevabi>
{
    public void Configure(EntityTypeBuilder<OturumCevabi> builder)
    {
        builder.ToTable("OturumCevaplari");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.KlasikCevapMetni).HasMaxLength(4000);
        builder.Property(c => c.YapayZekaGeriBildirimi).HasMaxLength(4000);
        builder.Property(c => c.DegerlendirmeDurumu).HasConversion<string>().HasMaxLength(20);

        // Ayni katilimci ayni soruya iki kez cevap veremez
        builder.HasIndex(c => new { c.OturumSorusuId, c.OturumKatilimcisiId }).IsUnique();

        // Katilimci silinirse cevaplari da silinir
        builder.HasOne<OturumKatilimcisi>()
            .WithMany(k => k.Cevaplar)
            .HasForeignKey(c => c.OturumKatilimcisiId)
            .OnDelete(DeleteBehavior.Cascade);

        // Soru duzenlenip sik silinirse cevap kalir, SecenekId bosalir
        builder.HasOne<Soru.Secenek>()
            .WithMany()
            .HasForeignKey(c => c.SecenekId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
