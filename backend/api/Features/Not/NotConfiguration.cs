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

        // Klasor silinirse not silinmez, klasorsuz kalir
        builder.HasOne<Klasor.Klasor>().WithMany().HasForeignKey(n => n.KlasorId).OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(n => n.Maddeler).WithOne().HasForeignKey(m => m.NotId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class NotMaddeConfiguration : IEntityTypeConfiguration<NotMadde>
{
    public void Configure(EntityTypeBuilder<NotMadde> builder)
    {
        builder.ToTable("NotMadde");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Metin).IsRequired().HasMaxLength(500);
        builder.HasIndex(m => new { m.NotId, m.Sira });
    }
}
