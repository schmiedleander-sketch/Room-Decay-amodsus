namespace RoomDecayMod.Models;

/// <summary>
/// Represents the decay status and parameters of a specific room on the map.
/// </summary>
public class DecayState
{
    public RoomType Room { get; set; }
    public float Integrity { get; set; } = 1.0f; // 1.0 = intact, 0.0 = fully decayed
    public bool DoorsFloating { get; set; }
    public bool WallsVanished { get; set; }
    public bool FloorTransparent { get; set; }
    public float DoorFloatHeight { get; set; } = 0.0f;
    public float FloorAlpha { get; set; } = 1.0f;

    public DecayState(RoomType room)
    {
        Room = room;
    }

    public void ProgressDecay(float deltaIntegrity)
    {
        Integrity = Math.Clamp(Integrity - deltaIntegrity, 0.0f, 1.0f);

        if (Integrity <= 0.75f)
        {
            FloorTransparent = true;
            FloorAlpha = Math.Clamp(Integrity / 0.75f, 0.15f, 1.0f);
        }
        if (Integrity <= 0.50f)
        {
            DoorsFloating = true;
            DoorFloatHeight = (0.50f - Integrity) * 3.5f;
        }
        if (Integrity <= 0.25f)
        {
            WallsVanished = true;
        }
    }
}
