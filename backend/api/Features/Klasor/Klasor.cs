using live_quiz.Common;
using live_quiz.Features.Kullanici;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Klasor;

/// <summary>Klasor neyi gruplar: Soru Deposu sorulari mi, notlar mi.</summary>
public enum KlasorTuru
{
    Soru,
    Not
}

/// <summary>Kullanicinin kendi olusturdugu klasor. Soru ve notlar klasorlerde saklanabilir.</summary>
public class Klasor : TemelEntity
{
    public Guid KullaniciId { get; set; }
    public KlasorTuru Tur { get; set; }
    public string Ad { get; set; } = string.Empty;

    /// <summary>Etiket rengi: mor, pembe, sari, mavi, yesil, turuncu.</summary>
    public string Renk { get; set; } = "mor";
}

public class KlasorConfiguration : IEntityTypeConfiguration<Klasor>
{
    public void Configure(EntityTypeBuilder<Klasor> builder)
    {
        builder.ToTable("Klasor");
        builder.HasKey(k => k.Id);
        builder.Property(k => k.Ad).IsRequired().HasMaxLength(60);
        builder.Property(k => k.Renk).IsRequired().HasMaxLength(20);
        builder.Property(k => k.Tur).HasConversion<string>().HasMaxLength(10);
        // Ayni kullanicinin ayni turde ayni isimli iki klasoru olmasin
        builder.HasIndex(k => new { k.KullaniciId, k.Tur, k.Ad }).IsUnique();
        builder.HasOne<KullaniciGirisi>().WithMany().HasForeignKey(k => k.KullaniciId).OnDelete(DeleteBehavior.Cascade);
    }
}
