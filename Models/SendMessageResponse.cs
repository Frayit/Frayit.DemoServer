namespace Frayit.DemoServer.Models;

public sealed class SendMessageResponse
{
    public ChatEvent Message { get; set; } = new ChatEvent();
}
