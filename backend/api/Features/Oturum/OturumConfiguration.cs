using live_quiz.Features.Kullanici;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Oturum;

public class OturumConfiguration : IEntityTypeConfiguration<Oturum>
{
    public void Configure(EntityTypeBuilder<Oturum> builder)
    {
        builder.ToTable("Oturumlar");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.KatilimKodu).IsRequired().HasMaxLength(10);
        builder.HasIndex(o => o.KatilimKodu).IsUnique();

        // Enum'lar veritabaninda okunabilir olsun diye metin olarak saklanir
        builder.Property(o => o.Durum).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.PuanlamaTuru).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.IlerlemeTuru).HasConversion<string>().HasMaxLength(20);

        // Quiz 1 -- N Oturum
        builder.HasOne(o => o.Quiz)
            .WithMany()
            .HasForeignKey(o => o.QuizId)
            .OnDelete(DeleteBehavior.Cascade);

        // Kullanici (host) 1 -- N Oturum
        builder.HasOne<KullaniciGirisi>()
            .WithMany()
            .HasForeignKey(o => o.HostKullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // Oturum 1 -- N OturumKatilimcisi. Oturum silinirse katilimcilari da silinir.
        builder.HasMany(o => o.Katilimcilar)
            .WithOne()
            .HasForeignKey(k => k.OturumId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
