using System.Diagnostics;
using Frayit.DemoServer.Models;
using Frayit.Sdk;
using Frayit.Sdk.Models;
 using dotenv.net;

namespace Frayit.DemoServer.Services;

public sealed class ModerationService : IAsyncDisposable
{
    private readonly FrayitClient _client;

    public ModerationService(IConfiguration configuration)
    {
      
// Load the .env file
DotEnv.Load();
        string? clientId = configuration["FRAYIT_CLIENT_ID"] ?? Environment.GetEnvironmentVariable("FRAYIT_CLIENT_ID");
        string? clientSecret = configuration["FRAYIT_CLIENT_SECRET"] ?? Environment.GetEnvironmentVariable("FRAYIT_CLIENT_SECRET");
        string? baseUrl = configuration["FRAYIT_BASE_URL"] ?? Environment.GetEnvironmentVariable("FRAYIT_BASE_URL");

        if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret) || string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new InvalidOperationException("Missing Frayit credentials. Set Frayit:ClientId, Frayit:ClientSecret, Frayit:BaseUrl or FRAYIT_CLIENT_ID/FRAYIT_CLIENT_SECRET/FRAYIT_BASE_URL.");
        }

        var options = new FrayitOptions
        {
            ClientId = clientId,
            ClientSecret = clientSecret,
            BaseUrl = baseUrl,
            Timeout = TimeSpan.FromSeconds(5)
        };

        _client = new FrayitClient(options);
    }

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await _client.InitializeAsync(cancellationToken);
    }

    public async Task<ChatEvent> EvaluateAsync(SendMessageRequest input, CancellationToken cancellationToken)
    {
        var sdkRequest = new ChatEvaluationRequest
        {
            Message = input.Message,
            PlayerId = input.PlayerId,
            SessionId = input.RoomId,
            ChannelId = input.ChannelId
        };

        var sw = Stopwatch.StartNew();
        ChatEvaluationResponse response = await _client.EvaluateChatAsync(sdkRequest, cancellationToken);
        sw.Stop();

        string visibleMessage = response.Allowed
            ? input.Message
            : (string.IsNullOrWhiteSpace(response.RedactedMessage) ? "***" : response.RedactedMessage);

        return new ChatEvent
        {
            CreatedAtUtc = DateTimeOffset.UtcNow,
            RoomId = input.RoomId,
            PlayerId = input.PlayerId,
            ChannelId = input.ChannelId,
            OriginalMessage = input.Message,
            VisibleMessage = visibleMessage,
            Allowed = response.Allowed,
            FailOpen = response.FailOpen,
            FailOpenReason = response.FailOpenReason,
            AppliedControls = response.AppliedControls,
            BlockReasonCodes = response.BlockReasonCodes,
            CooldownRemainingMs = response.CooldownRemainingMs,
            ConfigVersionId = response.ConfigVersionId,
            ModerationLatencyMs = sw.ElapsedMilliseconds
        };
    }

    public ValueTask DisposeAsync()
    {
        _client.Dispose();
        return ValueTask.CompletedTask;
    }
}
