# TradeJackal — Map Editor Design Specification

## 1. Purpose

The Map Editor shall provide a development environment for creating geographically coherent maps through artist-directed procedural generation.

Designers shall define the intended characteristics of a map while procedural systems generate the underlying terrain and environmental details.

The editor shall minimize the need to manually construct individual geographical features, terrain blocks and environmental objects.

## 2. Non-Destructive Authoring

**Status: Established**

The editor shall retain the descriptive definitions used to generate a map alongside its generated terrain data.

Designers must be able to revisit and modify geographical definitions after generation.

Changes to descriptive definitions shall trigger regeneration of affected areas rather than require reconstruction of the entire map wherever practical.

Compiled runtime geometry shall remain separate from editable map data.

## 3. Map Definition

**Status: Established concept**

Each map definition shall contain:

- Unique map identifier.
- Map dimensions.
- Geographical boundaries.
- Generation seed.
- Geographical layers.
- Authored geographical features.
- Connections to neighboring maps.
- Generation parameters.

Maps shall not be restricted to rectangular playable boundaries.

## 4. Layer-Based Editing

**Status: Established concept**

Map characteristics shall be organized into independently editable layers.

Potential layers include:

- Map boundaries.
- Elevation.
- Hydrology.
- Geology.
- Biomes.
- Surface coverage.
- Vegetation.
- Resources.
- Settlement territories.
- Transportation infrastructure.
- Creature distribution.
- Danger.
- Landmarks.
- Map connections.

Designers shall be able to control the visibility of individual layers.

Layers may overlap and influence one another without becoming a single combined geographical definition.

The final layer organization remains subject to development requirements.

## 5. Authoring Controls

**Status: Established concept**

The editor shall support several fundamental geographical authoring methods.

### Regions

Regions define geographical areas possessing particular characteristics.

Examples include forests, elevated plateaus, lakes, settlement territories and geological deposits.

### Control Lines

Control lines define geographical features and transitions extending across a map.

Examples include rivers, roads, ridgelines and elevation transitions.

### Control Nodes

Control nodes define positions and characteristics along control lines.

Nodes may possess individually adjustable properties appropriate to their associated feature.

### Points

Points define individual geographical locations or localized features.

Examples include cave entrances, landmarks and map connections.

## 6. Elevation Authoring

**Status: Established concept; implementation experimental**

Designers shall be able to establish areas of higher and lower elevation.

Control lines and nodes shall provide additional control over the transitions between elevations.

Potential adjustable properties include:

- Elevation.
- Transition width.
- Slope steepness.
- Horizontal position.

The terrain generator shall produce appropriate elevation changes while respecting authored geographical constraints.

The exact interpolation and surface generation methods remain experimental.

## 7. Hydrological Authoring

**Status: Established concept; implementation experimental**

Designers shall be able to define rivers and streams using control lines and nodes.

Individual nodes may define:

- Horizontal position.
- Water surface elevation.
- Channel width.
- Channel depth.
- Bank steepness.

Modifying these properties shall influence the generation of the surrounding terrain.

Elevation changes along waterways may produce rapids, waterfalls or other hydrological features.

Standing bodies of water may be defined using regions.

Physical water behavior shall remain a separate system.

## 8. Biome Authoring

**Status: Planned**

Designers shall be able to define biome distributions through painted or otherwise authored geographical regions.

Biome definitions should be reusable across multiple maps.

Biome definitions may reference:

- Ground textures.
- Trees.
- Shrubs.
- Grasses.
- Plants.
- Rocks.
- Wildlife.
- Environmental distribution rules.

Biomes shall not independently dictate elevation or geographical structure.

Biome boundaries may support gradual environmental transitions.

## 9. Geology and Environmental Objects

**Status: Planned**

Geological features and environmental objects shall remain independently definable.

Procedural generation may populate appropriate locations with rocks, boulders, vegetation and other environmental objects.

Designers should be able to override procedural placement where necessary.

Environmental object generation shall not require unnecessary modification of the underlying terrain geometry.

## 10. Generation Dependencies

**Status: Established concept; implementation undecided**

Geographical layers and features may influence one another.

For example:

- Rivers may carve channels through elevated terrain.
- Steep slopes may expose bedrock.
- Water availability may influence vegetation.
- Geological composition may influence resource distribution.
- Settlement boundaries may influence environmental object placement.

Generation dependencies shall be explicit and deterministic.

The exact generation order and conflict resolution rules remain undecided.

## 11. Interactive Regeneration

**Status: Planned**

The editor should provide responsive visual feedback when geographical definitions are modified.

Regeneration should be localized wherever practical.

Changes must account for dependent geographical features and neighboring terrain boundaries.

Unrelated procedural features should remain unchanged following localized edits.

The editor may utilize background processing, temporary previews and deferred compilation to maintain responsiveness.

## 12. Map Compilation

**Status: Planned**

The editor shall provide a mechanism for compiling authored maps into runtime-compatible representations.

Compilation may produce:

- Optimized terrain meshes.
- Collision geometry.
- Material information.
- Environmental object placement.
- Gameplay region definitions.
- Map connection information.

Editable geographical definitions and generated volumetric data shall remain available independently of compiled runtime data.

## 13. Project Integration

**Status: Established concept**

The Map Editor shall remain part of the unified TradeJackal project and codebase.

It shall reuse appropriate shared definitions, generation systems and spatial functionality.

Development-specific interface functionality shall remain logically independent of gameplay systems.

The editor shall not be required during normal gameplay or dedicated server operation.

## 14. Initial Implementation Scope

The initial editor should establish:

1. Map creation and configuration.
2. Terrain preview.
3. Layer visibility controls.
4. Geographical region editing.
5. Control line and node editing.
6. Elevation generation.
7. Localized terrain regeneration.
8. Map saving and loading.
9. Terrain compilation.

Additional geographical and gameplay layers shall be introduced incrementally.

## 15. Unresolved Decisions

The following remain subject to experimentation:

- Editor interface layout.
- Two-dimensional and three-dimensional editing modes.
- Region painting methods.
- Control line interpolation.
- Feature influence boundaries.
- Generation dependency resolution.
- Manual terrain overrides.
- Undo and redo functionality.
- Map serialization formats.
- Background generation and compilation.
- Runtime map packaging.

This specification describes intended functionality rather than implemented functionality.