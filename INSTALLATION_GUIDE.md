# Detailed Installation & Setup Guide for Xbox / PC Game Pass & Steam

## Overview
Room Decay Mod introduces dynamic environmental decay to Among Us rooms.
- **Phase 1 (Integrity <= 75%):** Floors turn transparent, exposing the void/stars.
- **Phase 2 (Integrity <= 50%):** Doors lose anchor and float into the air.
- **Phase 3 (Integrity <= 25%):** Room walls vanish entirely.

## Xbox / PC Game Pass Support
This mod is specifically designed to work on **Xbox / PC Game Pass** without needing BepInEx or Steam!

### How to Install on Xbox / PC Game Pass:
1. Open Xbox App on Windows.
2. Right click **Among Us** -> Click **Manage** -> **Files** -> **Browse...**
3. Note the directory path (typically `C:\XboxGames\Among Us\Content`).
4. Run:
   ```bash
   python3 installer.py
   ```
5. If prompted, paste your Xbox Among Us folder path.

## How Host-Only Compatibility Works
Since this is a **Host-Only mod**:
- ONLY the host needs the mod installed on PC (Xbox App or Steam).
- Players joining from Xbox Console, Mobile, PlayStation, Switch, or PC do **NOT** need any mod installed.
