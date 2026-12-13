using live_quiz.Features.Kullanici;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Not;

public class NotConfiguration : IEntityTypeConfiguration<Not>
{
    public void Configure(EntityTypeBuilder<Not> builder)
    {
        builder.ToTable("Not");
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Baslik).IsRequired().HasMaxLength(200);
        builder.Property(n => n.Icerik).IsRequired().HasMaxLength(5000);
        builder.Property(n => n.Renk).IsRequired().HasMaxLength(20);
        builder.HasIndex(n => n.KullaniciId);

        builder.HasOne<KullaniciGirisi>()
            .WithMany()
            .HasForeignKey(n => n.KullaniciId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
