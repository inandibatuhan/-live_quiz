using live_quiz.Features.Kullanici;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Canli;

public class CanliOturumConfiguration : IEntityTypeConfiguration<CanliOturum>
{
    public void Configure(EntityTypeBuilder<CanliOturum> builder)
    {
        builder.ToTable("CanliOturum");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Kod).IsRequired().HasMaxLength(6);
        builder.HasIndex(o => o.Kod);
        builder.Property(o => o.Durum).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.PuanlamaTuru).HasConversion<string>().HasMaxLength(20);

        builder.HasOne<Quiz.Quiz>().WithMany().HasForeignKey(o => o.QuizId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<KullaniciGirisi>().WithMany().HasForeignKey(o => o.SunucuKullaniciId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(o => o.Katilimcilar).WithOne().HasForeignKey(k => k.OturumId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class KatilimciConfiguration : IEntityTypeConfiguration<Katilimci>
{
    public void Configure(EntityTypeBuilder<Katilimci> builder)
    {
        builder.ToTable("Katilimci");
        builder.HasKey(k => k.Id);
        builder.Property(k => k.TakmaAd).IsRequired().HasMaxLength(30);
        builder.Property(k => k.Anahtar).IsRequired().HasMaxLength(64);
        builder.HasIndex(k => new { k.OturumId, k.TakmaAd }).IsUnique();
        builder.HasMany(k => k.Cevaplar).WithOne().HasForeignKey(c => c.KatilimciId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class KatilimciCevapConfiguration : IEntityTypeConfiguration<KatilimciCevap>
{
    public void Configure(EntityTypeBuilder<KatilimciCevap> builder)
    {
        builder.ToTable("KatilimciCevap");
        builder.HasKey(c => c.Id);
        // Bir katilimci bir soruya tek cevap verebilir
        builder.HasIndex(c => new { c.KatilimciId, c.SoruId }).IsUnique();
        builder.HasOne<Soru.Soru>().WithMany().HasForeignKey(c => c.SoruId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Soru.Secenek>().WithMany().HasForeignKey(c => c.SecenekId).OnDelete(DeleteBehavior.Restrict);
    }
}
