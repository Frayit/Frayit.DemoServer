# Frayit Demo Server

Lightweight multiplayer chat backend for demoing `Frayit.Sdk` with real players.

## Endpoints
- `POST /api/chat/join`
- `POST /api/chat/send`
- `GET /api/chat/poll?roomId=<id>&afterSeq=<n>`
- `GET /health`

## Local Run

PowerShell:

```powershell
$env:FRAYIT_CLIENT_ID="your-client-id"
$env:FRAYIT_CLIENT_SECRET="your-client-secret"
$env:FRAYIT_BASE_URL="https://your-frayit-base-url/"
dotnet run --project Frayit.DemoServer/Frayit.DemoServer.csproj
```

Server starts at `http://localhost:8080`.

## Deploy (Render / Railway / Azure)

Use startup command:

```bash
dotnet Frayit.DemoServer.dll
```

Required environment variables:
- `FRAYIT_CLIENT_ID`
- `FRAYIT_CLIENT_SECRET`
- `FRAYIT_BASE_URL`
- `ASPNETCORE_URLS` (example: `http://0.0.0.0:8080`)

## Multiplayer Demo Flow

1. Player A and Player B open Unity client.
2. Both connect to same backend URL and room ID.
3. Messages are sent to `/api/chat/send`.
4. Server evaluates via `Frayit.Sdk` and stores event with moderation latency.
5. Clients poll `/api/chat/poll` and render moderated chat in realtime.
