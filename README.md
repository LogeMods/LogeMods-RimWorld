# LogeMods · RimWorld

| Mod | Status | Download |
|---|---|---|
| Quiet Time Controls 0.1.0 | Development beta — Deck and game runtime unverified | [Mod ZIP](https://github.com/LogeMods/LogeMods-RimWorld/releases/download/quiet-time-controls-v0.1.0-dev-beta/LogeMods.QuietTimeControls_0.1.0-dev-beta.zip) · [Release notes](https://github.com/LogeMods/LogeMods-RimWorld/releases/tag/quiet-time-controls-v0.1.0-dev-beta) |

# Quiet Time Controls — LogeMods

**0.1.0 development beta · RimWorld 1.7 (tested against 1.7.5041 rev1065 references) · Harmony 1.7 required**

Designed to suppress the Steam Deck vibration triggered by the game time controls (pause, unpause and speed changes), without muting the regular time-control sound or changing pause/speed behavior. It targets only the specific zero-argument vibration call in `TimeControls.PlaySoundOf` and does not change global controller settings, saves, inputs, or gameplay. If the expected API/call pattern is absent or ambiguous, the patch leaves the method unchanged. No interactive UI texts, so the mod is language-independent.

## Installation (development testing only)
1. Back up your game and use a disposable test colony. Install the existing [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) dependency for RimWorld 1.7.
2. Exit RimWorld and extract the `LogeMods.QuietTimeControls` directory from the mod ZIP into the game's `Mods` directory. Only the original mod assembly and metadata are shipped; no installer or game/Harmony DLLs.
3. Enable Harmony and then Quiet Time Controls in the mod list, restart, and try pause/unpause and speed switches. Remove or disable this mod to restore the normal behavior.
4. If the vibration persists, first inspect per-game controller layout and rumble settings on Steam Deck; Valve's [controller settings guide](https://help.steampowered.com/en/faqs/view/69E3-14AF-9764-4c28) explains how to open per-game settings. No Deck hardware test is claimed.

## Verification
- Installed RimWorld 1.7.5041 rev1065 assembly metadata: exactly one direct call from TimeControls.PlaySoundOf to SteamDeck.Vibrate; the sound is invoked separately. Original game files were not edited.
- Compiled against actual game .NET 10 assemblies and the existing Harmony 1.7 references with deterministic Roslyn build.
- 14/14 executable tests with actual Harmony CodeInstruction objects: one exact call, preserved sound and return, labels and exception blocks, zero/multiple calls fail closed, invalid signatures and null target.
- No physical Steam Deck or in-game mod-load testing yet. **Development beta**, not a proven fix. Do not mark as stable or publish to Workshop until runtime testing. If you try it, please report game version, mod loader status and whether ordinary haptics/audio remain as expected.

---

## Deutsch

Experimentelle Mod gegen die Vibration der Zeitsteuerung (Pause, Fortsetzen und Geschwindigkeitswechsel) auf dem Steam Deck. Normale Geräusche, Spieltempo, Spielstände und andere Controller-Aktionen sollen unverändert bleiben. Die Änderung betrifft genau einen Vibrationsaufruf. Bei abweichendem oder mehrdeutigem Muster bleibt das ursprüngliche Verhalten bestehen. Keine sprachabhängige Oberfläche. Harmony für 1.7 ist erforderlich.

ZIP-Ordner in den `Mods`-Ordner des Spiels entpacken, Harmony zuerst und danach Quiet Time Controls aktivieren. Vorher sichern; nur in einer entbehrlichen Testkolonie ausprobieren. 14 Anweisungsprüfungen bestanden, gegen die installierten Spiel-DLLs kompiliert. **Steam Deck selbst und tatsächlicher Spielstart noch ungetestet.**

Community request: https://steamcommunity.com/workshop/discussions/18446744073709551615/743821210433960371/?appid=294100
Optional voluntary support: https://ko-fi.com/logemods
