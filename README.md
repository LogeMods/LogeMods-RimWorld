# LogeMods · RimWorld

| Mod | Status | Download |
|---|---|---|
| Quiet Time Controls 0.1.0 | Beta — Windows colony tested; physical Deck haptics unverified | [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3867807691) · [Mod ZIP](https://github.com/LogeMods/LogeMods-RimWorld/releases/download/quiet-time-controls-v0.1.0-dev-beta/LogeMods.QuietTimeControls_0.1.0-dev-beta.zip) · [Release notes](https://github.com/LogeMods/LogeMods-RimWorld/releases/tag/quiet-time-controls-v0.1.0-dev-beta) |

## Quiet Time Controls — LogeMods

**0.1.0 beta · RimWorld 1.7 · Harmony required**

Designed to suppress only the Steam Deck vibration triggered by the game time controls (pause, unpause and speed changes), without muting ordinary sounds or changing pause/speed behavior. The patch targets the specific zero-argument vibration call in `TimeControls.PlaySoundOf` and leaves the method unchanged if the expected pattern is absent or ambiguous. No global controller settings, save data or interactive UI text changes.

### Install
- Steam: [subscribe to the mod](https://steamcommunity.com/sharedfiles/filedetails/?id=3867807691). [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) is a required Workshop item.
- Manual: exit RimWorld, extract `LogeMods.QuietTimeControls` from the ZIP into the game’s `Mods` directory, enable Harmony first and then Quiet Time Controls, restart. Do not install both versions at once. No game/Harmony DLLs or installers included.
- Back up your game and use a disposable colony. Disable/remove the mod to restore original behavior.

### Verification
- RimWorld 1.7.5041 rev1065, actual Harmony 3.0.5.0, Core and the mod: loaded in a separate Windows profile on 1 January 2027. Fresh colony generated; normal, fast, very fast and pause controls responded. No mod error observed in the session log.
- 14/14 executable tests with real Harmony CodeInstruction objects passed; exact call matching, preserved sound and return instructions, labels and exception blocks, fail-closed cases. Deterministic compilation against installed game assemblies.
- **Physical Steam Deck vibration is not verified.** Please report Deck model, game version, mod loader status and whether ordinary haptics/audio remain as expected. Check per-game controller layout and rumble settings if necessary: [Valve guide](https://help.steampowered.com/en/faqs/view/69E3-14AF-9764-4c28). This is a beta, not a proven Deck fix.

---

## Deutsch

Experimenteller Mod gegen die Vibration der Zeitsteuerung auf dem Steam Deck. Normale Geräusche, Spieltempo, Spielstände und andere Controller-Aktionen sollen unverändert bleiben. Sprachunabhängig. Harmony für 1.7 erforderlich.

Einfach im [Steam Workshop abonnieren](https://steamcommunity.com/sharedfiles/filedetails/?id=3867807691) oder die ZIP-Datei manuell entpacken und den Mod im Spiel aktivieren. Vorher sichern; nur in einer entbehrlichen Testkolonie ausprobieren. Der Windows-Spieltest mit neuer Kolonie, Pause und allen drei Geschwindigkeiten war erfolgreich. 14 Anweisungsprüfungen bestanden. **Die tatsächliche Steam-Deck-Vibration bleibt ungetestet.**

Community request: https://steamcommunity.com/workshop/discussions/18446744073709551615/743821210433960371/?appid=294100

Optional voluntary support: https://ko-fi.com/logemods
