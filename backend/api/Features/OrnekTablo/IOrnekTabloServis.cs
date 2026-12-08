using live_quiz.Features.OrnekTablo.Dtos;

namespace live_quiz.Features.OrnekTablo;

public interface IOrnekTabloServis
{
    Task<OrnekTabloDto> EkleAsync(OrnekTabloEkleDto dto);
    Task<List<OrnekTabloDto>> ListeleAsync();
    Task<OrnekTabloDto?> GetirByIdAsync(Guid id);
    Task<OrnekTabloDto?> GuncelleAsync(Guid id, OrnekTabloGuncelleDto dto);
    Task<bool> SilAsync(Guid id);
}
