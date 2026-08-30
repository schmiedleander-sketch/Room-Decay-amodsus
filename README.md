# Among Us Mod: Room Decay (Raum-Zerfall)

> **Räume verlieren Struktur:** Türen schweben, Wände verschwinden, Böden werden transparent.

Ein **Host-Only Mod** für Among Us, der **ohne BepInEx** funktioniert! Unterstüzt **Xbox / PC Game Pass** sowie Steam. Nur der Server-Host muss den Mod auf seinem PC installieren. Alle anderen Spieler in der Lobby (egal ob Xbox, Console, Mobile oder Steam) können sofort problemlos mitspielen!

---

## 🌟 Hauptfunktionen (Features)

1. **Host-Only Mod (Nur Host muss installieren)**
   - Nur der Host der Lobby benötigt den Mod.
   - Alle Mitspieler in der Lobby erleben die Raumzerfall-Effekte ohne eigene Mod-Installation.

2. **Kein BepInEx erforderlich (No BepInEx Needed)**
   - Standalone-Installation über den Installer.
   - Perfekt geeignet für **Xbox / PC Game Pass** & Steam Versionen.

3. **Echte Texturen & Effekte (Real Textures)**
   - **Türen schweben (Doors Float):** Türen heben sich in die Luft.
   - **Wände verschwinden (Walls Vanish):** Wände lösen sich schrittweise auf.
   - **Böden werden transparent (Transparent Floors):** Der Boden wird durchsichtig und legt den Abgrund frei.
   - Enthält echte Texturen (`floating_door.png`, `decayed_floor.png`, `wall_decay_cracks.png`).

---

## 🛠️ Installationsanleitung für Xbox / PC Game Pass & Steam

### Deutsch (German)

1. **Xbox / Game Pass App Installation:**
   - Öffne die **Xbox App** auf deinem PC.
   - Mache einen Rechtsklick auf **Among Us** -> **Verwalten** -> **Dateien** -> **Durchsuchen**.
   - Der Standardpfad lautet meist: `C:\XboxGames\Among Us\Content`.

2. **Installer ausführen:**
   - Führe den Installer aus:
     ```bash
     python3 installer.py
     ```
   - Der Installer erkennt den Xbox-Pfad automatisch (oder gib den `Content`-Ordner aus Schritt 1 manuell ein).

3. **Spiel starten & Hosten:**
   - Starte Among Us über die Xbox App.
   - Erstelle ein Spiel als Host. Andere Spieler können problemlos beitreten!

---

### English

1. **Xbox / Game Pass Setup:**
   - Open the **Xbox App** on your PC.
   - Right-click **Among Us** -> **Manage** -> **Files** -> **Browse**.
   - Your folder path is usually `C:\XboxGames\Among Us\Content`.

2. **Run Installer:**
   - Execute the installer script:
     ```bash
     python3 installer.py
     ```
   - The script auto-detects Xbox paths or accepts your manually entered path.

3. **Launch & Host:**
   - Launch Among Us from Xbox App.
   - Host a game. Non-host players can join seamlessly!
