using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Canli;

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
