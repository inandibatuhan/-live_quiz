namespace live_quiz.Features.Oturum;

public interface IOturumRepository
{
    Task EkleAsync(Oturum oturum);
    Task<bool> KatilimKoduVarMiAsync(string kod);

    /// <summary>Katilimcilar ve Quiz dahil.</summary>
    Task<Oturum?> IdIleGetirAsync(Guid oturumId);

    /// <summary>Katilimcilar dahil.</summary>
    Task<Oturum?> KodIleGetirAsync(string katilimKodu);

    Task KatilimciEkleAsync(OturumKatilimcisi katilimci);
}
