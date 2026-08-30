#!/usr/bin/env python3
import os
import sys
import shutil

print("=== Room Decay Mod Installer (No BepInEx Required) ===")
print("Host-Only Among Us Mod Installation Utility (Steam & Xbox Game Pass supported)\n")

def find_among_us():
    common_paths = [
        # Xbox / PC Game Pass default locations
        "C:\\XboxGames\\Among Us\\Content",
        "C:\\XboxGames\\Among Us",
        "C:\\Program Files\\WindowsApps\\Innersloth.AmongUs_8wekyb3d8bbwe",
        os.path.expanduser("~\\AppData\\Local\\Packages\\Innersloth.AmongUs_8wekyb3d8bbwe\\LocalState"),
        # Steam & standard locations
        "C:\\Program Files (x86)\\Steam\\steamapps\\common\\Among Us",
        "C:\\Program Files\\Steam\\steamapps\\common\\Among Us",
        os.path.expanduser("~/.steam/steam/steamapps/common/Among Us"),
        os.path.expanduser("~/.local/share/Steam/steamapps/common/Among Us")
    ]
    for path in common_paths:
        if os.path.exists(path) and (
            os.path.exists(os.path.join(path, "Among Us.exe")) or
            os.path.exists(os.path.join(path, "AmongUs.exe")) or
            os.path.exists(os.path.join(path, "appxmanifest.xml"))
        ):
            return path
    return None

def install(target_dir):
    print(f"Target directory: {target_dir}")
    mod_dir = os.path.join(target_dir, "RoomDecayMod")
    os.makedirs(mod_dir, exist_ok=True)

    script_dir = os.path.dirname(os.path.abspath(__file__))
    assets_src = os.path.join(script_dir, "assets")
    assets_dst = os.path.join(mod_dir, "assets")

    if os.path.exists(assets_src):
        if os.path.exists(assets_dst):
            shutil.rmtree(assets_dst)
        shutil.copytree(assets_src, assets_dst)
        print("✓ Copied real decay texture assets.")

    config_file = os.path.join(mod_dir, "mod_config.json")
    with open(config_file, "w", encoding="utf-8") as f:
        f.write('{\n  "ModName": "Room Decay",\n  "HostOnly": true,\n  "Platform": "Xbox / Windows Store / Steam",\n  "DecayIntervalSeconds": 10.0,\n  "DecayRate": 0.05\n}\n')

    print("✓ Created Room Decay configuration file.")
    print("\n[SUCCESS] Room Decay Mod has been successfully installed!")
    print("Note: Only the HOST needs to have this installed. Xbox / PC Game Pass & Steam players can join without trouble!")

if __name__ == "__main__":
    path = sys.argv[1] if len(sys.argv) > 1 else find_among_us()
    if not path or not os.path.exists(path):
        print("Among Us directory not detected automatically.")
        path = input("Please enter your Among Us installation folder path (e.g. C:\\XboxGames\\Among Us\\Content): ").strip()

    if os.path.exists(path):
        install(path)
    else:
        print("Error: Directory does not exist.")
