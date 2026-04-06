# Frost Creeper Design Doc

Version: v1 design baseline  
Mod: `FrostCreeper`  
Status: Design approved for prototype implementation

## 1. High Concept

Frost Creeper is a bio-engineered cooling organism for Oxygen Not Included.

The player plants a starter seed, then the organism spreads slowly when local conditions are favorable. It is intended to be:

- Passive and biological, not machine-like
- Spatial/environmental, not industrial
- Useful as support cooling, not a replacement for high-throughput heat deletion systems

Core fantasy:

- Introduce a living organism into the base
- Shape conditions so it thrives
- Let it gradually colonize surfaces
- Gain gentle thermal stabilization in targeted areas

## 2. Design Goals

### Must Do

- Feel different from normal machinery
- Require player influence without constant manual maintenance
- Be understandable from in-game behavior
- Be useful without becoming mandatory
- Encourage environmental design over spam placement

### Must Not Do

- Outperform aquatuner/steam turbine cooling loops
- Require repetitive rebuilding/replanting
- Spread uncontrollably across the map
- Depend on hidden random rules players cannot reason about
- Be so weak that players ignore it

## 3. Core Loop

### Player Actions

1. Research and build `Frost Creeper Seed`
2. Plant the seed in a valid location
3. Provide suitable local conditions
4. Allow organic spread
5. Use colonies to support thermal management in selected zones

### System Actions

1. Seed matures into an active segment
2. Active segment cools its own tile
3. Segment periodically attempts adjacent spread
4. Growth slows or halts as conditions worsen
5. Segments struggle or die back under sustained poor conditions

## 4. Placement Rules

### Initial Seed Placement

- Seed is always placed manually by the player
- Valid cell must support backwall-style placement
- Indoor placement is allowed
- Optional light anchor rule for MVP: require a solid tile behind or orthogonally adjacent to the target cell to avoid "floating vine" placements

### Natural Terrain Interaction

- Frost Creeper can grow on built background walls
- Natural terrain is a bonus, not a hard requirement
- Natural adjacency/anchor grants growth and resilience benefits

Rationale: hard natural-only rules are map-dependent and tedious; bonus-based design preserves flexibility while rewarding biome-aware placement.

## 5. Growth Model

### Spread Behavior (MVP)

- Each healthy segment periodically attempts growth into one adjacent valid cell
- Cardinal directions only: up/down/left/right
- No diagonal spread in MVP

### Spread Cadence

- Spread check every 30-60 seconds
- At most one spread attempt per segment per check
- Base success chance is low; conditions provide modifiers
- Each segment uses a randomized initial spread-timer offset to avoid synchronized growth bursts

### Spread Constraints

- Must remain connected to existing colony tiles
- Local crowding reduces spread chance sharply
- Suggested rule: if nearby creeper count within radius 3 exceeds threshold, spread chance drops significantly

No hard colony cap in MVP unless balance testing proves it is required.

## 6. Environmental Conditions

Rules must be visible and influenceable by the player.

### Temperature

- Ideal: 10 C to 35 C
- Survivable: -5 C to 50 C
- Struggling: outside ideal but inside survivable
- Die-back trigger: sustained exposure above 50 C or below -5 C

Interpretation: Frost Creeper supports temperate management and early/mid thermal control, not extreme industrial heat sinks.

### Resource Dependency

Primary resource signal: nearby polluted water.

MVP rule:

- Polluted water within radius 2-3 improves activity
- Without nearby polluted water, cooling is reduced and spread is disabled
- Polluted-water detection is tile-based only in MVP: check liquid in world cells
- Pipe contents, bottles, and storage containers are ignored in MVP resource checks

This creates meaningful setup choices without mandatory plumbing micromanagement in v1.

### Surface Quality

- Natural terrain adjacency gives bonus spread, resilience, and slight cooling boost
- Built-wall-only growth still works, but with reduced performance

### Crowding

- High local Frost Creeper density reduces spread odds
- This prevents wall-to-wall carpet growth and keeps colonies organic in shape

### Atmosphere (Post-MVP)

Atmosphere preferences (oxygen, polluted oxygen, humidity-like behavior) are intentionally deferred unless trivial to implement.

## 7. Cooling Behavior

### Core Rule

Each active segment applies gentle cooling to its own tile only in MVP.

### Balance Intent

Useful for:

- Farms
- Bedrooms
- Corridors
- Stabilizing moderate-heat rooms

Not suitable for:

- Volcano taming
- Refinery-core cooling
- Industrial heat deletion loops

Performance target: a colony of ~10-20 healthy tiles should stabilize a modest area, but remain clearly below aquatuner-tier throughput.

## 8. Segment State Model

States:

- `Seeded`: planted and maturing
- `Healthy`: active cooling and spread attempts
- `Struggling`: reduced cooling, no spread
- `Dormant`: survives with near-zero activity
- `Dead`: withered/removed

Transition intent:

- `Healthy` when temperature/resource/crowding conditions are favorable
- `Struggling` when one or more conditions degrade
- `Dormant` after prolonged poor but non-lethal conditions
- `Dead` after sustained lethal temperature exposure or invalid placement state

Design principle: avoid instant punishment; transitions should feel biological and legible.

## 9. Player-Facing Readability

Players should infer behavior without reading code:

- It prefers moderate temperatures
- It benefits from nearby polluted water
- It spreads on its own when conditions are right
- Natural terrain helps
- Excess heat suppresses growth or causes die-back

Players should not be required to:

- Plant every tile manually
- Constantly repair/reseed
- Solve hidden rule interactions

## 10. Seed Building

### Name

`Frost Creeper Seed`

### Role

Placeable starter used to initiate a colony.

### Access Timing

Early-mid progression, after basic thermal awareness but before heavy industrial cooling.

### Thematic Materials (initial direction)

- Preferred combos: `slime + algae` or `slime + polluted dirt`

Exact recipe values are balance tuning details, not fixed by this design doc.

## 11. Anti-Abuse Controls

Use multiple soft limits instead of one hard stop:

1. Local crowding lowers spread odds
2. Polluted-water dependency gates expansion quality
3. Moderate temperature tolerance limits industrial use
4. Built-wall penalty keeps natural terrain meaningfully better

Optional hard colony cap is deferred and only added if playtesting shows soft controls are insufficient.

## 12. MVP Scope

### In Scope (v1)

- Manual seed placement
- Maturation delay before activation
- Active own-tile cooling
- Periodic adjacent spread attempts
- Condition checks for temperature/resource/crowding
- Tile-based polluted-water scan only (world-cell liquid, no pipes/bottles/storage)
- Natural-terrain bonus behavior
- Condition-driven slowdown/struggle/dormancy/death behavior
- Basic visual state differentiation
- Randomized initial spread-timer offset per segment

### Out of Scope (v1)

- Mutation systems
- Advanced UI panels
- Gas-composition ecosystem simulation
- Complex nutrient inventory mechanics
- Biome-specific variants
- Player pruning/trimming mechanics
- Advanced animation pipeline
- Custom shared ecosystem frameworks
- Pipe-network or container-based polluted-water nutrient logic

## 13. Initial Balancing Targets (Design-Level)

- Seed maturation: 1-2 cycles
- Spread check interval: 30-60 seconds
- Initial spread offset: randomized per segment within one spread interval window
- Cooling output: small steady own-tile cooling
- Struggling output: approximately half of healthy output
- Dormant output: near zero
- Death: only after sustained lethal conditions, never instant

These numbers are starting points for iteration, not final tuned values.

## 14. Visual Feedback (Prototype Standard)

Minimum required clarity:

- Distinct tint/overlay for `Healthy`, `Struggling`, `Dormant`

Later polish ideas:

- Subtle pulse when healthy
- Reduced motion when dormant
- Light frost shimmer while actively cooling

Prototype art is allowed to reuse/recolor plant-like assets for fast iteration.

## 15. Implementation Shape (High-Level)

### Core Components

- Placeable seed prefab/building definition
- Segment component with state and timers
- Periodic update loop for:
  - Environment checks
  - State transitions
  - Spread attempts
  - Cooling application
- Visual state application (tint/sprite swap)

### Per-Segment Data (MVP)

- Current state
- Maturation timer
- Last spread-check timestamp

Optional colony/source IDs are not required in MVP.

## 16. Risks and Mitigations

1. Spread becomes noisy or uncontrollable  
   Mitigation: low cadence, strict valid-cell checks, strong crowding penalties.
2. System feels too weak  
   Mitigation: ensure small colonies provide clear value in farms/living spaces.
3. System becomes too strong  
   Mitigation: moderate temperature window, modest throughput, poor extreme-heat performance.
4. Backwall implementation is technically awkward  
   Mitigation: use a wall-mounted approximation for v1 if needed.

## 17. Final Identity

Frost Creeper should feel like:

- A living thermal helper
- A colony the player cultivates
- A tool that rewards environmental design

It should not feel like:

- A machine replacement
- A mandatory chore system
- An industrial heat-deletion substitute

## 18. Locked Decisions for v1

1. Manual seed placement
2. Automatic slow spread
3. Growth on built background walls is allowed
4. Natural terrain provides bonuses, not a hard requirement
5. Nearby polluted water strongly affects growth quality
6. Polluted-water detection uses world-cell liquid only (ignore pipes, bottles, storage)
7. Moderate temperature tolerance only
8. Soft limits via crowding and environmental conditions
9. Own-tile cooling only in MVP

## 19. Next Technical Spec (Follow-Up)

Next step is a technical implementation spec that defines:

- exact class/component breakdown
- concrete state fields and timers
- update/tick loop cadence and ordering
- spread target-selection algorithm pseudocode
- cooling application method and tuning hooks
