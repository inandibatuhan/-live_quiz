using live_quiz.Features.Kullanici;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace live_quiz.Features.Quiz;

/// <summary>Quiz tablosu ayarlari. AppDbContext bu sinifi otomatik bulur.</summary>
public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.ToTable("Quiz");
        builder.HasKey(q => q.Id);

        builder.Property(q => q.Baslik).IsRequired().HasMaxLength(200);
        builder.Property(q => q.Aciklama).HasMaxLength(1000);

        // Enum veritabaninda okunabilir olsun diye metin olarak saklanir ("Statik", "HizaBagli")
        builder.Property(q => q.VarsayilanPuanlamaTuru).HasConversion<string>().HasMaxLength(20);

        // Kullanici 1 -- N Quiz. Quizi olan kullanici yanlislikla silinemesin.
        builder.HasOne<KullaniciGirisi>()
            .WithMany()
            .HasForeignKey(q => q.KullaniciId)
            .OnDelete(DeleteBehavior.Restrict);

        // Quiz 1 -- N Soru. Quiz silinirse sorulari da silinir.
        builder.HasMany(q => q.Sorular)
            .WithOne()
            .HasForeignKey(s => s.QuizId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(q => q.KullaniciId);
    }
}
