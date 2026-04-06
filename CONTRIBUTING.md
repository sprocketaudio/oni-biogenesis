# Contributing

This repository is a multi-mod monorepo. Keep each ONI mod standalone.

## New Mod Checklist

1. Create a root-level folder named exactly after the mod.
2. Add `README.md` and `mod.yaml` in that folder.
3. Add C# source under `src/<ModName>/` with `<ModName>.csproj`.
4. Keep mod-only assets/content inside the same folder.
5. Do not place gameplay code in the repository root.
