# FrostCreeper

`FrostCreeper` is a bio-engineered cooling vine/creeper mod for Oxygen Not Included.

This folder is intentionally self-contained so the mod can evolve independently of other mods in this repository.

## Layout

```text
FrostCreeper/
|- mod.yaml
|- mod_info.yaml
|- assets/          # art/icon files (placeholder for now)
|- content/         # YAML/config/content files (placeholder for now)
`- src/
   `- FrostCreeper/
      |- FrostCreeper.csproj
      |- FrostCreeperMod.cs
      |- FrostCreeperSeedConfig.cs
      |- FrostCreeperSegmentConfig.cs
      `- Patches/
```

## Status

MVP prototype implemented in code and compiles against ONI assemblies.

Current implemented behavior:
- Adds a placeable `Frost Creeper Seed` building to the build menu.
- Seed matures after 1-2 cycles, then converts into an active segment.
- Segments cool their own tile (small, steady effect).
- Segments attempt slow cardinal spread (30-60s checks, randomized per-segment timer offset).
- Spread and activity are condition-dependent (temperature band, nearby polluted water tile scan, crowding, anchor checks).
- Polluted-water detection for MVP is tile-based world-cell liquid only (no pipes/bottles/storage).
- Segment visual tint reflects state (`Healthy`, `Struggling`, `Dormant`).
- Debug status readouts are shown in selection details:
  - seed maturation progress as a percentage
  - active segment activity state and key condition flags
- Seed hover card includes a live `Growing [xx%]` lifecycle line for quick sandbox/debug checks.

## Design

See [DESIGN.md](./DESIGN.md) for the current gameplay and implementation design baseline.

## Build Notes

- Project file: `src/FrostCreeper/FrostCreeper.csproj`
- Default ONI managed path is configured as:
  `E:\Games\Steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\Managed`
- Override path when building if needed:
  `dotnet build src/FrostCreeper/FrostCreeper.csproj /p:OniManagedPath=<ManagedPath>`
- Built assembly output:
  `src/FrostCreeper/bin/Debug/net48/FrostCreeper.dll`
