# Among Us Mod: Room Decay (Raum-Zerfall)

> **Räume verlieren Struktur:** Türen schweben, Wände verschwinden, Böden werden transparent.

Ein **Host-Only Mod** für Among Us, der **ohne BepInEx** funktioniert! Nur der Server-Host muss den Mod installieren. Alle anderen Spieler in der Lobby können sofort mitspielen, ohne zusätzliche Downloads oder Installationen.

---

## 🌟 Hauptfunktionen (Features)

1. **Host-Only Mod (Host-basiert)**
   - Nur der Host der Lobby muss den Mod installiert haben.
   - Alle Mitspieler (Client-Spieler) sehen die Zerfallseffekte synchron über native Server-RPCs.

2. **Kein BepInEx erforderlich (No BepInEx Needed)**
   - Standalone-Installation über einen einfachen Installer.
   - Kein Risiko von Konflikten mit BepInEx-Plugins oder Inkompatibilitäten.

3. **Echte Texturen & Effekte (Real Textures)**
   - **Türen schweben (Doors Float):** Türen heben sich in die Luft und bewegen sich vertikal.
   - **Wände verschwinden (Walls Vanish):** Wandstrukturen zerfallen und geben den Blick frei.
   - **Böden werden transparent (Transparent Floors):** Die Böden werden durchsichtig und zeigen das Weltall bzw. den Abgrund darunter.
   - Echte Textur-Assets (`floating_door.png`, `decayed_floor.png`, `wall_decay_cracks.png`).

---

## 🛠️ Installationsanleitung (Installation Guide)

### Deutsch

1. **Voraussetzungen:**
   - Among Us (PC / Steam / Epic Games)
   - Python 3 installed (oder den mitgelieferten Installer ausführen)

2. **Installation:**
   - Lade dieses Repository herunter.
   - Führe den Installer mit folgendem Befehl aus:
     ```bash
     python3 installer.py
     ```
   - Falls der Pfad nicht automatisch erkannt wird, gib deinen Among Us Ordner an (z.B. `C:\Program Files (x86)\Steam\steamapps\common\Among Us`).

3. **Spiel starten & Hosten:**
   - Starte Among Us ganz normal.
   - Erstelle eine Lobby als Host.
   - Alle beigetretenen Spieler erleben den Raumzerfall automatisch!

---

### English

1. **Requirements:**
   - Among Us (PC / Steam / Epic Games)
   - Python 3 installed

2. **Installation:**
   - Download this repository.
   - Run the installer script:
     ```bash
     python3 installer.py
     ```
   - If your game directory isn't auto-detected, enter the path to your Among Us folder.

3. **Launch & Host:**
   - Launch Among Us normally.
   - Create a lobby as the Host.
   - All joining players will experience room decay without installing anything on their end!

---

## 📁 Projektstruktur

```
.
├── assets/
│   └── textures/
│       ├── decayed_floor.png
│       ├── floating_door.png
│       └── wall_decay_cracks.png
├── src/
│   ├── Core/
│   │   └── RoomDecayManager.cs
│   ├── Graphics/
│   │   └── TextureManager.cs
│   ├── Models/
│   │   ├── DecayState.cs
│   │   └── RoomType.cs
│   └── RoomDecayMod.csproj
├── tests/
│   ├── DecayTests.cs
│   └── RoomDecayMod.Tests.csproj
├── installer.py
├── INSTALLATION_GUIDE.md
└── README.md
```
