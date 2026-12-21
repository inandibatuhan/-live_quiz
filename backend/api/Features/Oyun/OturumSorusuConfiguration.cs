using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Oyun;

public class OturumSorusuConfiguration : IEntityTypeConfiguration<OturumSorusu>
{
    public void Configure(EntityTypeBuilder<OturumSorusu> builder)
    {
        builder.ToTable("OturumSorulari");
        builder.HasKey(os => os.Id);

        // Bir oturumda ayni sira iki kez, ayni soru iki kez olamaz
        builder.HasIndex(os => new { os.OturumId, os.Sira }).IsUnique();
        builder.HasIndex(os => new { os.OturumId, os.SoruId }).IsUnique();

        // Oturum silinirse sorulan sorular da silinir
        builder.HasOne<Oturum.Oturum>()
            .WithMany(o => o.OturumSorulari)
            .HasForeignKey(os => os.OturumId)
            .OnDelete(DeleteBehavior.Cascade);

        // Oyunda sorulmus bir soru veritabanindan silinemez (sorular zaten soft delete ile silinir)
        builder.HasOne(os => os.Soru)
            .WithMany()
            .HasForeignKey(os => os.SoruId)
            .OnDelete(DeleteBehavior.Restrict);

        // Oturum sorusu silinirse cevaplari da silinir
        builder.HasMany(os => os.Cevaplar)
            .WithOne()
            .HasForeignKey(c => c.OturumSorusuId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
