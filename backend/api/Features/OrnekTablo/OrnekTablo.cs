using live_quiz.Common;

namespace live_quiz.Features.OrnekTablo;

/// <summary>
/// ŞABLON ENTITY: Kendi tablonuzu yaparken bu dosyayı kopyalayın.
/// Örneğin "Quiz" tablosu yapacaksanız: Quiz.cs yapıp alanları belirleyin.
/// TemelEntity'den türediği için Id, OlusturulmaTarihi, GuncellenmeTarihi hazırdır.
/// </summary>
public class OrnekTablo : TemelEntity
{
    public string Baslik { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public bool AktifMi { get; set; } = true;
}
