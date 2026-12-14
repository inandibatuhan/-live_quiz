using live_quiz.Common;

namespace live_quiz.Features.Canli;

/// <summary>Bir katilimcinin bir soruya verdigi cevap.</summary>
public class KatilimciCevap : TemelEntity
{
    public Guid KatilimciId { get; set; }
    public Guid SoruId { get; set; }
    public Guid SecenekId { get; set; }
    public bool DogruMu { get; set; }
    public int Puan { get; set; }
    public int SureMs { get; set; }
}
