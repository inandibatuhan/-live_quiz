using Microsoft.AspNetCore.SignalR;

namespace live_quiz.Features.Canli;

/// <summary>
/// SignalR hub'i: /hub/canli. Istemci OturumuDinle(oturumId) cagirir;
/// oturumda bir sey degisince "Yenile" mesaji gelir ve istemci kendi gorunumunu ceker.
/// </summary>
public class CanliHub : Hub
{
    public static string Grup(Guid oturumId) => $"oturum-{oturumId}";

    public Task OturumuDinle(Guid oturumId)
        => Groups.AddToGroupAsync(Context.ConnectionId, Grup(oturumId));
}

public class SignalRCanliBildirim(IHubContext<CanliHub> hub) : ICanliBildirim
{
    public Task YenileAsync(Guid oturumId)
        => hub.Clients.Group(CanliHub.Grup(oturumId)).SendAsync("Yenile");
}
