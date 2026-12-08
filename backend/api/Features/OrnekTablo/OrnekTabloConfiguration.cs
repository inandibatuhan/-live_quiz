using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.OrnekTablo;

/// <summary>
/// ŞABLON TABLO AYARI: Veritabanındaki tablo adını ve alan kurallarını belirler.
/// AppDbContext bu sınıfı otomatik bulur (DbSet eklemenize gerek yoktur).
/// </summary>
public class OrnekTabloConfiguration : IEntityTypeConfiguration<OrnekTablo>
{
    public void Configure(EntityTypeBuilder<OrnekTablo> builder)
    {
        builder.ToTable("OrnekTablolar");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Baslik)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Aciklama)
            .HasMaxLength(1000);

        builder.Property(x => x.AktifMi)
            .HasDefaultValue(true);
    }
}
