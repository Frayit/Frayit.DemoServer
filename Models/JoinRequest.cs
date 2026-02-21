namespace Frayit.DemoServer.Models;

public sealed class JoinRequest
{
    public string RoomId { get; set; } = string.Empty;
    public string PlayerId { get; set; } = string.Empty;
}
