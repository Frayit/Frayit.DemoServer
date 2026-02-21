using System.Collections.Concurrent;
using Frayit.DemoServer.Models;

namespace Frayit.DemoServer.Services;

public sealed class ChatRoomStore
{
    private const int MaxMessagesPerRoom = 1000;
    private readonly ConcurrentDictionary<string, RoomState> _rooms = new ConcurrentDictionary<string, RoomState>(StringComparer.OrdinalIgnoreCase);

    public void EnsureJoined(string roomId, string playerId)
    {
        _ = playerId;
        _rooms.GetOrAdd(roomId, _ => new RoomState());
    }

    public ChatEvent AddMessage(ChatEvent chatEvent)
    {
        RoomState room = _rooms.GetOrAdd(chatEvent.RoomId, _ => new RoomState());
        lock (room.Sync)
        {
            chatEvent.Sequence = ++room.LastSequence;
            room.Messages.Add(chatEvent);

            if (room.Messages.Count > MaxMessagesPerRoom)
            {
                int toRemove = room.Messages.Count - MaxMessagesPerRoom;
                room.Messages.RemoveRange(0, toRemove);
            }

            return chatEvent;
        }
    }

    public List<ChatEvent> GetMessagesAfter(string roomId, long afterSequence)
    {
        if (!_rooms.TryGetValue(roomId, out RoomState? room))
        {
            return new List<ChatEvent>();
        }

        lock (room.Sync)
        {
            return room.Messages.Where(m => m.Sequence > afterSequence).ToList();
        }
    }

    private sealed class RoomState
    {
        public object Sync { get; } = new object();
        public long LastSequence { get; set; }
        public List<ChatEvent> Messages { get; } = new List<ChatEvent>();
    }
}
