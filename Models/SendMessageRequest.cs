namespace Frayit.DemoServer.Models;

public sealed class SendMessageRequest
{
    public string RoomId { get; set; } = string.Empty;
    public string PlayerId { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string ChannelId { get; set; } = "global";
}
