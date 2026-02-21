using Frayit.DemoServer.Models;
using Frayit.DemoServer.Services;
using dotenv.net;

LoadDotEnv();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ChatRoomStore>();
builder.Services.AddSingleton<ModerationService>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { ok = true, timeUtc = DateTimeOffset.UtcNow }));

app.MapPost("/api/chat/join", (JoinRequest request, ChatRoomStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.RoomId) || string.IsNullOrWhiteSpace(request.PlayerId))
    {
        return Results.BadRequest(new { error = "roomId and playerId are required." });
    }

    store.EnsureJoined(request.RoomId.Trim(), request.PlayerId.Trim());
    return Results.Ok(new { joined = true, roomId = request.RoomId.Trim(), playerId = request.PlayerId.Trim() });
});

app.MapPost("/api/chat/send", async (SendMessageRequest request, ChatRoomStore store, ModerationService moderation, CancellationToken cancellationToken) =>
{
    if (string.IsNullOrWhiteSpace(request.RoomId) || string.IsNullOrWhiteSpace(request.PlayerId) || string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.BadRequest(new { error = "roomId, playerId, and message are required." });
    }

    request.RoomId = request.RoomId.Trim();
    request.PlayerId = request.PlayerId.Trim();
    request.Message = request.Message.Trim();
    request.ChannelId = string.IsNullOrWhiteSpace(request.ChannelId) ? "global" : request.ChannelId.Trim();

    ChatEvent moderated = await moderation.EvaluateAsync(request, cancellationToken);
    ChatEvent persisted = store.AddMessage(moderated);

    return Results.Ok(new SendMessageResponse { Message = persisted });
});

app.MapGet("/api/chat/poll", (string roomId, long? afterSeq, ChatRoomStore store) =>
{
    if (string.IsNullOrWhiteSpace(roomId))
    {
        return Results.BadRequest(new { error = "roomId is required." });
    }

    List<ChatEvent> messages = store.GetMessagesAfter(roomId.Trim(), afterSeq ?? 0);
    var response = new PollResponse
    {
        Messages = messages,
        ServerTimeUtc = DateTimeOffset.UtcNow
    };

    return Results.Ok(response);
});

await WarmupModerationAsync(app.Services);
app.Run();

static void LoadDotEnv()
{
    string[] candidates =
    {
        ".env",
        "Frayit.DemoServer/.env",
        "../Frayit.DemoServer/.env",
        "../../Frayit.DemoServer/.env"
    };

    for (int i = 0; i < candidates.Length; i++)
    {
        string path = candidates[i];
        if (!File.Exists(path))
        {
            continue;
        }

        DotEnv.Load(options: new DotEnvOptions(envFilePaths: new[] { path }));
        Console.WriteLine("Loaded environment from: " + path);
        return;
    }
}

static async Task WarmupModerationAsync(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var moderation = scope.ServiceProvider.GetRequiredService<ModerationService>();
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");

    try
    {
        await moderation.InitializeAsync(CancellationToken.None);
        logger.LogInformation("Frayit moderation service initialized.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Frayit moderation warmup failed. API remains up and may fail-open via SDK behavior on requests.");
    }
}
