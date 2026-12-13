using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Kullanici;

public class SifreSifirlamaConfiguration : IEntityTypeConfiguration<SifreSifirlama>
{
    public void Configure(EntityTypeBuilder<SifreSifirlama> builder)
    {
        builder.ToTable("SifreSifirlama");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.KodHash).IsRequired().HasMaxLength(64);
        builder.HasIndex(s => new { s.KullaniciId, s.OlusturulmaTarihi });

        builder.HasOne<KullaniciGirisi>()
            .WithMany()
            .HasForeignKey(s => s.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
