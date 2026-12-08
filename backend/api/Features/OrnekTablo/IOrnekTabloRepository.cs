namespace live_quiz.Features.OrnekTablo;

public interface IOrnekTabloRepository
{
    Task EkleAsync(OrnekTablo entity);
    Task<List<OrnekTablo>> ListeleAsync();
    Task<OrnekTablo?> GetirByIdAsync(Guid id);
    Task GuncelleAsync(OrnekTablo entity);
    Task SilAsync(OrnekTablo entity);
}
