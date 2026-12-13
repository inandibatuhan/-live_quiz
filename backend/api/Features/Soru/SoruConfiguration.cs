using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Soru;

/// <summary>Soru tablosu ayarlari. Quiz -> Soru iliskisi QuizConfiguration'da tanimli.</summary>
public class SoruConfiguration : IEntityTypeConfiguration<Soru>
{
    public void Configure(EntityTypeBuilder<Soru> builder)
    {
        builder.ToTable("Soru");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Metin).IsRequired().HasMaxLength(4000);
        builder.Property(s => s.SoruTuru).HasConversion<string>().HasMaxLength(20);

        // Soru 1 -- N Secenek. Soru silinirse secenekleri de silinir.
        builder.HasMany(s => s.Secenekler)
            .WithOne()
            .HasForeignKey(sc => sc.SoruId)
            .OnDelete(DeleteBehavior.Cascade);

        // Klasor silinirse soru silinmez, klasorsuz kalir
        builder.HasOne<Klasor.Klasor>().WithMany().HasForeignKey(s => s.KlasorId).OnDelete(DeleteBehavior.SetNull);

        // Ayni quizde ayni sira numarasi iki kez kullanilamaz
        builder.HasIndex(s => new { s.QuizId, s.Sira }).IsUnique();
    }
}
