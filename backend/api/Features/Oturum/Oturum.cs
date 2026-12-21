using live_quiz.Common;
using live_quiz.Features.Oyun;
using live_quiz.Features.Quiz;

namespace live_quiz.Features.Oturum;

/// <summary>Bir quizin oynatilmasi. Quiz 1 -- N Oturum, Kullanici (host) 1 -- N Oturum.</summary>
public class Oturum : TemelEntity
{
    public Guid QuizId { get; set; }
    public Quiz.Quiz? Quiz { get; set; }

    public Guid HostKullaniciId { get; set; }

    /// <summary>6 karakterli katilim kodu (ornegin A7K9P2). QR kod da bu koddan uretilir.</summary>
    public string KatilimKodu { get; set; } = string.Empty;

    public OturumDurumu Durum { get; set; } = OturumDurumu.Lobi;
    public PuanlamaTuru PuanlamaTuru { get; set; }
    public IlerlemeTuru IlerlemeTuru { get; set; }

    /// <summary>Aktif sorunun sirasi (1'den baslar); lobide null.</summary>
    public int? AktifSoruSirasi { get; set; }

    public DateTime? BaslamaTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
    public DateTime? SilinmeTarihi { get; set; }

    public List<OturumKatilimcisi> Katilimcilar { get; set; } = [];

    /// <summary>Oyunda sorulan sorular (4. hafta). Her yeni soruya gecildiginde bir kayit eklenir.</summary>
    public List<OturumSorusu> OturumSorulari { get; set; } = [];
}
