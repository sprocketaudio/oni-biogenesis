# AGENTS

Guidance for AI coding agents and human contributors working in this repository.

## Repository Purpose

This repository is a monorepo of **multiple standalone Oxygen Not Included mods**.

- It is a collection of independent mods, not a single combined mod project.
- Each mod should be understandable, buildable, and maintainable on its own.

## Repository Structure

- Each mod lives in its own **root-level folder**.
- The folder name must **exactly match** the mod name.
- Mod-specific code, content, and documentation stay inside that mod folder.
- Keep cross-mod coupling at zero by default.

Example pattern:

```text
/
|- README.md
|- AGENTS.md
|- <ModNameA>/
`- <ModNameB>/
```

## Working Rules for Agents

- Prefer small, focused changes with clear intent.
- Do not refactor unrelated areas while implementing a scoped task.
- Do not introduce shared systems, libraries, or frameworks prematurely.
- Avoid over-engineering; choose the simplest approach that works.
- Keep each mod self-contained unless there is a proven need otherwise.

## Mod Design Principles

- Layer onto ONI systems; do not replace core game behavior without strong justification.
- Prefer mechanics that create meaningful decisions over repetitive maintenance chores.
- Keep gameplay changes understandable, intentional, and easy to explain.
- Treat player clarity as a design constraint, not a polish task.

## Code and Project Conventions

- Keep folder and file structure simple and readable.
- Use clear, consistent naming aligned with the mod name and feature intent.
- Add comments only where they provide durable value (reasoning, constraints, edge cases).
- Avoid placeholder complexity and speculative architecture.
- Prefer incremental, working implementations over large upfront designs.

## ONI Modding Guidance

- Follow established ONI mod conventions where possible.
- Be cautious with assumptions: ONI modding often relies on patching and decompiled behavior.
- Validate assumptions against known working patterns before extending behavior.
- Prefer adapting from proven examples over inventing custom frameworks early.
- Do not invent APIs or claim engine behavior without evidence in code or references.

## Documentation Requirements

Documentation is part of the change, not a follow-up task.

Root `README.md` must always reflect:

- the repository purpose
- the list of mods currently included
- the repository structure and conventions

Each mod folder must include its own `README.md` that explains:

- what the mod does
- the current implementation status
- relevant usage notes or constraints

When meaningful behavior, structure, or scope changes, update documentation in the same change set.

## Contributor and Agent Behavior

- Keep edits scoped to the mod you are working on.
- Do not rename or reorganize mod folders without explicit justification.
- For structural changes, document the reason and impact in the related README(s).
- Prefer clarity over cleverness in code and documentation.
- If a change increases complexity, explain why the complexity is necessary.

## Do / Don't

### Do

- Keep implementations simple and maintainable.
- Ship small, working increments.
- Update documentation alongside meaningful changes.
- Keep mods independent by default.

### Don't

- Over-engineer systems early.
- Introduce shared abstractions without clear, demonstrated need.
- Break established repository structure without a concrete reason.
- Leave documentation outdated after code or structure changes.

## Adding a New Mod Checklist

1. Create a new root-level folder named exactly after the mod.
2. Add `mod.yaml`.
3. Add a mod-local `README.md` describing purpose, status, and usage notes.
4. Add initial source/content structure inside that mod folder.
5. Ensure the mod remains independent and does not rely on other mods.
6. Update the root `README.md` to include the new mod.
