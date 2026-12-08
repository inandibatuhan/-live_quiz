using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Soru;

/// <summary>Secenek tablosu ayarlari.</summary>
public class SecenekConfiguration : IEntityTypeConfiguration<Secenek>
{
    public void Configure(EntityTypeBuilder<Secenek> builder)
    {
        builder.ToTable("Secenek");
        builder.HasKey(sc => sc.Id);

        builder.Property(sc => sc.Metin).HasMaxLength(500);

        // Ayni soruda ayni sira numarasi iki kez kullanilamaz
        builder.HasIndex(sc => new { sc.SoruId, sc.Sira }).IsUnique();
    }
}
