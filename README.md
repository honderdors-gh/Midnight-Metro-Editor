# Midnight Metro Save Editor

Windows desktop tool for inspecting and editing **Midnight Metro** save files (gzip-compressed JSON).

By [Midnight Line Studio](https://github.com/honderdors-gh). Game repo: [Midnight-Metro](https://github.com/honderdors-gh/Midnight-Metro).

## Requirements

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or newer
- Windows (WinForms)

## Build

```bash
cd src/MidnightMetroEditor
dotnet build -c Release
```

Run:

```bash
dotnet run -c Release
# or
./bin/Release/net6.0-windows/MidnightMetroEditor.exe
```

## Save file location (same as the game)

Unity `Application.persistentDataPath`:

- Windows: `%LOCALAPPDATA%/../LocalLow/Midnight Line Studio/Midnight Metro/`
- Linux: `~/.config/unity3d/Midnight Line Studio/Midnight Metro/`

When the Windows editor runs under Wine, File → Open uses the Linux Unity folder if the Wine LocalLow folder has no saves.

- Primary slot: `midnight_metro_save.json`
- Autosaves: `Saves/<CityName>/autosave_*.json`
- First-person watch: `midnight_metro_first_person.json` (plain JSON, separate from the city-builder save)

## Editing game saves

The editor loads the **Midnight Metro game schema** (`MetroSaveFile` — synced from the game repo).

Editable areas:

- Session (day, city name, treasury, seeds, toggles)
- Citizens (residents + deceased archive)
- Grid cells (type, zone, population, wealth, lots)
- Raw JSON (advanced)

On save, edits are merged back into the original JSON so **unknown/new fields** from newer game versions are preserved until you run schema sync.

## Editing first-person saves

Open `midnight_metro_first_person.json` to edit the watch save the game writes separately from the city-builder file. Editable areas:

- Character (`version`, sex, body, DNA, name ids, age, outfit)
- Shift flags, desk path, last lines, desk-watch progress
- Cast stats: `policeSkill`, each relation's `interactions`, `affection`, `trust`, `respect`, `lastInteraction`, `hasPhone`, `hasEmail`, and each cast member's `scenario` and `progression` when `cast` is in the save
- Scenario unlocks: `watchClosed`, `unlockedPlaces`, `missionDone`, `talkMemory.closedCalls`, and `scenarioWorld.openEntries` when those lists are in the save
- Story rolls: each pick `line` when `storyRolls` is in the save
- Raw JSON, with location, placement, and identity restored on apply

Read-only: location (`storyPlace`, `interiorStage`, `activity`), placement (`patrolRoute` and scenario item `place`/`x`/`z`), NPC and cast `name`, DNA, look, and sex, relation names, cast ids, `castSeed`, and story-roll ids. Ethnicity lives in DNA. Fields the current save does not store yet are left until the game writes them.

The editor writes this file as plain UTF-8 JSON, matching the game.

### Keep schemas in sync

When the game changes save format, run from repo root:

```powershell
./scripts/sync-save-schema.ps1
```

This updates:

- `Models/MetroSaveModels.cs` from `Assets/MidnightMetro/Scripts/Simulation/Saves/SaveModels.cs`
- `Models/MetroSaveSchema.cs` `CurrentSaveVersion` from `GameSession.CaptureSave` (`file.version = N`)

If a save reports a version newer than `MetroSaveSchema.CurrentSaveVersion`, sync the schema before editing.

## CLI tools

Verify (structural checks + merge round-trip for game saves):

```bash
dotnet run -c Release -- --verify "C:\path\to\save.json"
```

Reset metro network only (surgical patch — does not touch residents):

```bash
dotnet run -c Release -- --reset-metro "C:\path\to\save.json"
```

## Legacy prototype saves

Older `CitySimSaveFile` / `playground-1` saves remain fully editable with the legacy UI (budget, gangs, agents, etc.).

## Citizen name resolution

Configure `citizen_names.json` in `%AppData%\MidnightMetroEditor\settings.json` or rely on auto-detection from sibling Unity projects.

## Safety

Always back up saves before editing. The editor writes a `.bak` copy beside the file on save.

## License

Apache License 2.0 — see [LICENSE](LICENSE).
