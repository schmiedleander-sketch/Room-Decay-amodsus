# Detailed Installation & Setup Guide for Room Decay Mod

## Overview
Room Decay Mod introduces dynamic environmental decay to Among Us rooms.
As the match progresses, room integrity degrades, leading to:
- **Phase 1 (Integrity <= 75%):** Floors turn transparent, exposing the void/stars.
- **Phase 2 (Integrity <= 50%):** Doors lose anchor and begin floating vertically.
- **Phase 3 (Integrity <= 25%):** Room walls vanish entirely.

## Key Requirements & Compatibility
- **Host Only:** Only the player hosting the game needs this installed.
- **No BepInEx:** Runs standalone with standard client compatibility.
- **Cross-Platform Compatibility:** Clients on Steam, Epic Games, Mobile, or Console can play in a host's decayed lobby without needing any client-side mods.

## Installation Options

### Option 1: Automatic Installation Script
Run the automated installer python script:
```bash
python3 installer.py
```
If your Among Us folder is in a standard Steam path, it will automatically detect and install the texture assets and mod configuration.

### Option 2: Manual Installation
1. Navigate to your Among Us installation directory (e.g., `Steam/steamapps/common/Among Us`).
2. Create a folder named `RoomDecayMod`.
3. Copy the `assets/` directory into `Among Us/RoomDecayMod/assets/`.
4. Create a configuration file `mod_config.json` inside `Among Us/RoomDecayMod/` with:
```json
{
  "ModName": "Room Decay",
  "HostOnly": true,
  "DecayIntervalSeconds": 10.0,
  "DecayRate": 0.05
}
```

## Developer Build Instructions
To build and test the mod binaries locally:
```bash
dotnet build src/RoomDecayMod.csproj
dotnet test tests/RoomDecayMod.Tests.csproj
```
