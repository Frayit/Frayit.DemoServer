namespace Frayit.DemoServer.Models;

public sealed class ChatEvent
{
    public long Sequence { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string RoomId { get; set; } = string.Empty;
    public string PlayerId { get; set; } = string.Empty;
    public string ChannelId { get; set; } = "global";
    public string OriginalMessage { get; set; } = string.Empty;
    public string VisibleMessage { get; set; } = string.Empty;
    public bool Allowed { get; set; }
    public bool FailOpen { get; set; }
    public string? FailOpenReason { get; set; }
    public List<string> AppliedControls { get; set; } = new List<string>();
    public List<string> BlockReasonCodes { get; set; } = new List<string>();
    public int CooldownRemainingMs { get; set; }
    public string? ConfigVersionId { get; set; }
    public long ModerationLatencyMs { get; set; }
}
