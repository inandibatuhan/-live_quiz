namespace live_quiz.Common;

/// <summary>
/// Tum entity'lerin turetilecegi taban sinif.
/// Id varsayilan olarak Guid'dir, tarih alanlari UTC tutulur.
/// </summary>
public abstract class TemelEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.UtcNow;
    public DateTime? GuncellenmeTarihi { get; set; }
}
