using Xunit;
using RoomDecayMod.Core;
using RoomDecayMod.Models;
using RoomDecayMod.Graphics;

namespace RoomDecayMod.Tests;

public class DecayTests
{
    [Fact]
    public void DecayState_ProgressesCorrectly()
    {
        var state = new DecayState(RoomType.Electrical);
        Assert.Equal(1.0f, state.Integrity);
        Assert.False(state.FloorTransparent);
        Assert.False(state.DoorsFloating);
        Assert.False(state.WallsVanished);

        // Progress to floor transparency threshold (<= 0.75)
        state.ProgressDecay(0.3f); // Integrity = 0.70
        Assert.True(state.FloorTransparent);
        Assert.False(state.DoorsFloating);
        Assert.False(state.WallsVanished);

        // Progress to doors floating threshold (<= 0.50)
        state.ProgressDecay(0.25f); // Integrity = 0.45
        Assert.True(state.DoorsFloating);
        Assert.True(state.DoorFloatHeight > 0);

        // Progress to walls vanished threshold (<= 0.25)
        state.ProgressDecay(0.25f); // Integrity = 0.20
        Assert.True(state.WallsVanished);
    }

    [Fact]
    public void RoomDecayManager_HostSync_BuildsAndAppliesRPC()
    {
        var hostManager = new RoomDecayManager(isHost: true);
        var clientManager = new RoomDecayManager(isHost: false);

        // Advance host state
        hostManager.Update(10.0f); // 1 interval step

        string rpcData = hostManager.BuildHostSyncRpcData();
        Assert.NotEmpty(rpcData);

        // Client applies host sync data
        clientManager.ApplySyncData(rpcData);

        Assert.Equal(
            hostManager.RoomStates[RoomType.Electrical].Integrity,
            clientManager.RoomStates[RoomType.Electrical].Integrity
        );
        Assert.Equal(
            hostManager.RoomStates[RoomType.Electrical].DoorsFloating,
            clientManager.RoomStates[RoomType.Electrical].DoorsFloating
        );
    }

    [Fact]
    public void TextureManager_RegistersAndRetrievesTextures()
    {
        var texManager = new TextureManager();
        byte[] dummyBytes = [0x89, 0x50, 0x4E, 0x47];

        texManager.RegisterTexture("floating_door", dummyBytes);

        Assert.True(texManager.HasTexture("floating_door"));
        Assert.Equal(dummyBytes, texManager.GetTexture("floating_door"));
        Assert.Null(texManager.GetTexture("non_existent"));
    }
}
