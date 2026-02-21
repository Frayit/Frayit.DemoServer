namespace Frayit.DemoServer.Models;

public sealed class PollResponse
{
    public List<ChatEvent> Messages { get; set; } = new List<ChatEvent>();
    public DateTimeOffset ServerTimeUtc { get; set; }
}
