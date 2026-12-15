namespace live_quiz.Features.Kullanici.Dtos;

/// <summary>Servisin kayit islemi sonucu. Controller bunu HTTP cevabina cevirir.</summary>
public record KayitSonucu(bool Basarili, string Mesaj, Guid? KullaniciId = null)
{
    public static KayitSonucu Tamam(Guid id) => new(true, "Kullanıcı kaydı başarılı", id);
    public static KayitSonucu EmailKayitli() => new(false, "Bu e-posta adresi zaten kayıtlı.");
}
