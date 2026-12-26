# TradeJackal — Terrain System Design Specification

## 1. Purpose

The terrain system shall produce geographically coherent, three-dimensional landscapes through a combination of authored geographical definitions and deterministic procedural generation.

Terrain shall emphasize:

- Clearly defined geographical features.
- Predominantly level or gently sloping landscapes.
- Distinct angular surfaces.
- Meaningful elevation changes.
- Support for cliffs, overhangs and underground environments.
- Efficient graphical and physical representations.
- Designer control over generated terrain.

Unrestricted runtime terrain deformation is not a foundational requirement.

## 2. Architectural Separation

**Status: Established**

The following responsibilities shall remain logically independent.

### World Definition

Describes the geographical characteristics, boundaries and intended features of a map.

### Terrain Generation

Converts geographical definitions into a volumetric representation of physical terrain.

### Terrain Compilation

Converts generated terrain into optimized geometry and associated runtime data.

### Terrain Rendering

Presents compiled terrain geometry and its associated visual materials.

### Terrain Collision

Provides physical collision geometry appropriate to the compiled terrain.

### Terrain Authoring

Provides development tools for defining, inspecting and modifying geographical definitions and generated terrain.

These responsibilities may cooperate through established interfaces but shall not become a monolithic terrain management system.

## 3. Map Independence

**Status: Established**

Terrain shall be generated within individually defined geographical maps.

Each map shall possess its own boundaries, geographical definitions and spatial coordinate system.

Map boundaries shall be determined by geographical and gameplay requirements rather than voxel or chunk dimensions.

The terrain system shall support geographical continuity between connected maps without requiring continuous physical simulation across the entire world.

## 4. Terrain Representations

**Status: Established**

Three distinct representations shall be maintained during map development.

### Geographical Definition

Contains the descriptive information used to generate terrain, including authored regions, control lines, control nodes and generation parameters.

### Generated Terrain

Contains the volumetric representation produced from geographical definitions.

This representation shall remain available during map development to support inspection, modification and localized regeneration.

### Compiled Terrain

Contains optimized terrain geometry, collision information and other data required during gameplay.

The runtime environment shall not require the complete volumetric authoring representation unless a specific gameplay requirement establishes such a need.

## 5. Volumetric Representation

**Status: Experimental**

Terrain generation shall initially investigate a block-based volumetric representation.

The proposed experimental block dimensions are:

- Width: 1 meter.
- Length: 1 meter.
- Height: 0.5 meters.

Each block shall contain eighteen binary occupancy nodes:

- Nine nodes arranged in a three-by-three grid across its upper plane.
- Nine nodes arranged in a three-by-three grid across its lower plane.

Each node shall represent either occupied or unoccupied space.

Node configurations shall provide the basis for generating angular terrain surfaces, including slopes, cliffs and overhangs.

Adjacent blocks must maintain consistent occupancy information at shared boundaries.

The following remain experimental:

- Block dimensions.
- Supported node configurations.
- Surface construction rules.
- Node storage and compression.
- Resolution requirements.
- Treatment of ambiguous configurations.

Individual blocks and occupancy nodes shall not be represented as independent Godot scene objects.

## 6. Terrain Geometry

**Status: Established visual direction; implementation experimental**

Terrain geometry shall emphasize clearly delineated planar surfaces rather than continuously smoothed organic surfaces.

Changes in surface angle should remain visually identifiable.

Terrain shall not necessarily possess the cubic appearance associated with traditional block-based games.

The volumetric representation shall serve as a generation mechanism and shall not dictate the final organization of rendered geometry.

Surface extraction must produce consistent geometry across adjacent blocks and processing boundaries.

The exact surface extraction algorithm remains undecided.

## 7. Terrain Compilation

**Status: Planned**

Generated terrain shall undergo compilation before being used as runtime terrain.

Compilation should investigate:

- Removal of internal and otherwise unnecessary geometry.
- Consolidation of compatible coplanar surfaces.
- Elimination of redundant vertices.
- Simplification of geometry.
- Preservation of significant geographical edges.
- Generation of appropriate collision geometry.
- Preservation of material boundaries and texture alignment.

Large, uninterrupted planar surfaces should require substantially less geometry than their underlying volumetric representation.

Mesh simplification shall not introduce visible gaps, invalid collision geometry or unintended changes to geographical features.

Rendering and collision geometry may possess different levels of complexity where appropriate.

## 8. Geographical Generation

**Status: Established concept**

Terrain generation shall consume authored geographical definitions.

Designers shall be able to establish:

- Map dimensions and boundaries.
- Elevated and depressed regions.
- Elevation transitions.
- Hills and ridgelines.
- Cliffs and escarpments.
- Rivers and streams.
- Other significant geographical features.

Procedural generation shall introduce appropriate local variation while respecting authored definitions.

Generation must be deterministic for equivalent definitions, seeds and generator versions.

Geographical definitions shall remain independent of the underlying volumetric resolution.

## 9. Localized Regeneration

**Status: Planned**

Changes to geographical definitions should regenerate only affected terrain and any dependent areas wherever practical.

For example, modifying the width of a river at a control node should regenerate the affected river channel and surrounding terrain.

Regeneration shall preserve unrelated geographical features.

The authoring environment shall retain the descriptive information used to produce terrain rather than treating generated geometry as the sole source of geographical information.

Detailed authoring controls shall be defined in MAP_EDITOR.md.

## 10. Geology

**Status: Planned**

Geology shall remain logically distinct from terrain geometry.

Geological definitions may describe:

- Soil composition.
- Bedrock composition.
- Exposed rock.
- Mineral deposits.
- Geological formations.
- Boulders and embedded stone.

Geological information may influence terrain generation, surface materials, environmental presentation and resource availability.

Independent geological objects shall not necessarily be incorporated into the underlying terrain mesh.

The representation of subsurface geology and its relationship to mining remain undecided.

## 11. Hydrology

**Status: Planned**

Hydrological definitions shall describe the location and characteristics of water features.

These may include:

- Rivers.
- Streams.
- Lakes.
- Ponds.
- Oceans.
- Waterfalls.

Hydrological definitions may influence terrain generation through the creation of channels, depressions and other geographical features.

Water surfaces, water behavior and physical terrain shall remain logically distinct.

The implementation of water simulation remains undecided.

## 12. Surface Coverage and Vegetation

**Status: Established**

Physical terrain, geological material, visible ground coverage and three-dimensional vegetation shall remain distinct concepts.

For example, a grassy landscape may consist of:

- Physical terrain geometry.
- Underlying soil.
- Grass coverage textures.
- Independent grass vegetation.

Changes to vegetation or ground coverage shall not inherently require changes to physical terrain geometry.

Biome and environmental definitions may influence the distribution of surface coverage and vegetation.

## 13. Terrain Texturing

**Status: Established concept**

Textures shall remain independent of individual volumetric blocks.

Terrain materials should support:

- Continuous texture mapping.
- Consistent texture scale.
- Material transitions.
- Procedural color variation.
- Surface coverage blending.
- Appropriate presentation of steep and vertical surfaces.

Texture and material detail shall contribute significantly to the visual complexity of terrain without requiring equivalent geometric complexity.

Triplanar mapping remains a candidate technique.

## 14. Spatial Coordinates

**Status: Established concept; representation under review**

Meters shall serve as the standard physical unit.

Spatial coordinate handling shall remain centralized and independent of terrain rendering.

The spatial architecture should distinguish between:

- Map coordinates.
- Volumetric coordinates.
- Processing chunk coordinates.
- Simulation coordinates.
- Rendering coordinates.

The previous requirement for effectively unbounded continuous world coordinates is no longer foundational.

Existing precision-preserving coordinate functionality may be retained where beneficial.

Final coordinate representation shall be determined by actual map requirements.

## 15. Chunks and Processing

**Status: Established concept; implementation undecided**

Chunks may serve as units of terrain generation, compilation, storage, loading and rendering.

Chunks shall not independently determine geography.

Adjacent chunks must maintain consistent geometry, collision and material presentation.

Generation chunks and runtime geometry partitions need not possess identical dimensions.

Runtime terrain loading and unloading requirements shall be determined through map-scale performance testing.

## 16. Runtime Terrain Interaction

**Status: Established direction; mechanics undecided**

Runtime terrain shall primarily utilize compiled representations.

Player activities such as mining, farming, construction and infrastructure development shall not inherently require unrestricted volumetric terrain deformation.

Controlled geographical changes may be introduced through dedicated gameplay systems where appropriate.

The terrain architecture should not unnecessarily prevent future localized modifications, but speculative deformation requirements shall not dictate the initial implementation.

## 17. Construction Boundary

**Status: Established**

Buildings and constructed infrastructure shall remain logically distinct from geological terrain.

Construction systems may query terrain for placement, support, elevation and collision information.

Construction functionality shall not become an internal responsibility of the terrain generator.

## 18. Multiplayer Considerations

**Status: Established concept**

Physical terrain information relevant to gameplay shall be authoritative on the server.

Terrain collision and relevant geographical information must remain usable without graphical rendering.

Clients and servers must operate against compatible map definitions and compiled terrain versions.

Development-time terrain authoring information need not be distributed to gameplay clients.

Networking implementation is not required during the initial terrain experiments.

## 19. Performance Objectives

Terrain systems shall minimize:

- Unnecessary geometry.
- Redundant geographical calculations.
- Unnecessary subsurface generation.
- Individual object allocation.
- Unnecessary regeneration.
- Main-thread blocking.
- Runtime memory consumption.

Development tools shall provide meaningful diagnostics, including:

- Terrain generation duration.
- Compilation duration.
- Collision generation duration.
- Vertex count.
- Triangle count.
- Estimated memory consumption.
- Frame rate and frame time.

Generated and compiled geometry should be independently measurable to evaluate compilation effectiveness.

## 20. Initial Implementation Scope

The next terrain development milestones shall investigate:

1. Binary occupancy block representation.
2. Surface generation from occupancy configurations.
3. Continuity between adjacent blocks.
4. Angular slopes, cliffs and overhangs.
5. Coplanar surface consolidation.
6. Optimized terrain geometry.
7. Terrain collision.
8. Integration with geographical authoring tools.

The existing terrain laboratory shall remain available as a reference for previous experiments until its replacement has been adequately evaluated.

## 21. Unresolved Technical Decisions

The following remain subject to experimentation:

- Valid occupancy configurations.
- Surface extraction and triangulation rules.
- Block dimensions and resolution.
- Volumetric data compression.
- Mesh compilation algorithms.
- Geographical feature interpolation.
- Localized regeneration boundaries.
- Terrain serialization.
- Runtime geometry partitioning.
- Geological representation.
- Water representation.
- Controlled runtime terrain modifications.

Experimental decisions shall not be treated as permanent architectural commitments.

## 22. Previous Research

Previous terrain experiments utilized implicit density fields, Marching Cubes, deterministic geographical generation, precision-preserving spatial coordinates and independent collision generation.

The documentation of these experiments is preserved in TERRAIN_PROTOTYPE.md.

Existing implementations may be reused where compatible with the revised terrain architecture.

The revised specification describes the intended development direction rather than the current implementation status.