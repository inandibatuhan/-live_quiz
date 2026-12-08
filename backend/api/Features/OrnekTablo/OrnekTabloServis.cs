using live_quiz.Features.OrnekTablo.Dtos;

namespace live_quiz.Features.OrnekTablo;

/// <summary>
/// İş mantığının (validasyon, entity-dto dönüşümleri vb.) çalıştığı katmandır.
/// </summary>
public class OrnekTabloServis(IOrnekTabloRepository repository) : IOrnekTabloServis
{
    public async Task<OrnekTabloDto> EkleAsync(OrnekTabloEkleDto dto)
    {
        var entity = new OrnekTablo
        {
            Baslik = dto.Baslik.Trim(),
            Aciklama = dto.Aciklama?.Trim(),
            AktifMi = dto.AktifMi
        };

        await repository.EkleAsync(entity);

        return ToDto(entity);
    }

    public async Task<List<OrnekTabloDto>> ListeleAsync()
    {
        var liste = await repository.ListeleAsync();
        return liste.Select(ToDto).ToList();
    }

    public async Task<OrnekTabloDto?> GetirByIdAsync(Guid id)
    {
        var entity = await repository.GetirByIdAsync(id);
        return entity == null ? null : ToDto(entity);
    }

    public async Task<OrnekTabloDto?> GuncelleAsync(Guid id, OrnekTabloGuncelleDto dto)
    {
        var entity = await repository.GetirByIdAsync(id);
        if (entity == null)
            return null;

        entity.Baslik = dto.Baslik.Trim();
        entity.Aciklama = dto.Aciklama?.Trim();
        entity.AktifMi = dto.AktifMi;

        await repository.GuncelleAsync(entity);

        return ToDto(entity);
    }

    public async Task<bool> SilAsync(Guid id)
    {
        var entity = await repository.GetirByIdAsync(id);
        if (entity == null)
            return false;

        await repository.SilAsync(entity);
        return true;
    }

    private static OrnekTabloDto ToDto(OrnekTablo x) => new(
        x.Id,
        x.Baslik,
        x.Aciklama,
        x.AktifMi,
        x.OlusturulmaTarihi,
        x.GuncellenmeTarihi
    );
}
