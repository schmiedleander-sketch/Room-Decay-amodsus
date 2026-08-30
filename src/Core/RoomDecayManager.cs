using RoomDecayMod.Models;

namespace RoomDecayMod.Core;

/// <summary>
/// Core room decay manager executing host-authoritative logic.
/// Native proxy entry point and state sync engine for Among Us.
/// </summary>
public class RoomDecayManager
{
    private readonly Dictionary<RoomType, DecayState> _roomStates = new();
    public bool IsHost { get; private set; }
    public float DecayIntervalSeconds { get; set; } = 10.0f;
    public float DecayRate { get; set; } = 0.05f;

    public IReadOnlyDictionary<RoomType, DecayState> RoomStates => _roomStates;

    public RoomDecayManager(bool isHost = true)
    {
        IsHost = isHost;
        InitializeRooms();
    }

    private void InitializeRooms()
    {
        foreach (RoomType room in Enum.GetValues(typeof(RoomType)))
        {
            _roomStates[room] = new DecayState(room);
        }
    }

    public void Update(float deltaTime)
    {
        if (!IsHost) return;

        foreach (var state in _roomStates.Values)
        {
            state.ProgressDecay(DecayRate * (deltaTime / DecayIntervalSeconds));
        }
    }

    public string BuildHostSyncRpcData()
    {
        // Serializes decay state into native byte string for custom RPC transmission
        var components = _roomStates.Values.Select(s =>
            $"{(int)s.Room}:{s.Integrity:F2}:{(s.DoorsFloating ? 1 : 0)}:{(s.WallsVanished ? 1 : 0)}:{(s.FloorTransparent ? 1 : 0)}");
        return string.Join(";", components);
    }

    public void ApplySyncData(string rpcData)
    {
        if (string.IsNullOrWhiteSpace(rpcData)) return;

        var parts = rpcData.Split(';');
        foreach (var part in parts)
        {
            var fields = part.Split(':');
            if (fields.Length >= 5 &&
                int.TryParse(fields[0], out int roomInt) &&
                float.TryParse(fields[1], out float integrity))
            {
                var room = (RoomType)roomInt;
                if (_roomStates.TryGetValue(room, out var state))
                {
                    state.Integrity = integrity;
                    state.DoorsFloating = fields[2] == "1";
                    state.WallsVanished = fields[3] == "1";
                    state.FloorTransparent = fields[4] == "1";
                    state.DoorFloatHeight = state.DoorsFloating ? (0.50f - state.Integrity) * 3.5f : 0f;
                    state.FloorAlpha = state.FloorTransparent ? Math.Clamp(state.Integrity / 0.75f, 0.15f, 1.0f) : 1.0f;
                }
            }
        }
    }
}
