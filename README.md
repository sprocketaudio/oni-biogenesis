# oni-biogenesis

Monorepo for standalone, bio-themed Oxygen Not Included mods.

Each mod is independent and lives in its own top-level folder whose name matches the mod name exactly.

Current mods:
- `FrostCreeper` (MVP prototype implemented, actively iterating)

## Intended Layout

```text
oni-biogenesis/
|- README.md
|- .gitignore
|- CONTRIBUTING.md
`- FrostCreeper/
   |- README.md
   |- DESIGN.md
   |- mod.yaml
   |- mod_info.yaml
   |- assets/
   |- content/
   `- src/
      `- FrostCreeper/
         |- FrostCreeper.csproj
         |- FrostCreeperMod.cs
         |- FrostCreeperSeedConfig.cs
         |- FrostCreeperSegmentConfig.cs
         `- Patches/
```

## Convention For Adding Future Mods

1. Create a new root folder named exactly after the mod (example: `SporeLattice`).
2. Add mod-local files in that folder at minimum: `README.md`, `mod.yaml`, and `src/<ModName>/<ModName>.csproj`.
3. Keep mod-specific assets/content inside that same mod folder.
4. Avoid cross-mod coupling unless there is a clear shared library need.
