using live_quiz.Features.Kullanici.Dtos;

namespace live_quiz.Features.Kullanici;

public interface IKullaniciServis
{
    Task<KayitSonucu> KaydetAsync(KayitDto dto);
    Task<GirisSonucu> GirisYapAsync(GirisDto dto);
    Task<SifremiUnuttumSonucu> SifremiUnuttumAsync(SifremiUnuttumDto dto);
    Task<SifreYenileSonucu> SifreYenileAsync(SifreYenileDto dto);
}
