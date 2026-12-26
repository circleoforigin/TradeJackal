# TradeJackal — Terrain System Design Specification

**Status:** Experimental laboratory implemented. See section 20 for current behavior.

## 1. Purpose

The terrain system shall represent a continuous, organic, three-dimensional physical landscape capable of localized deformation.

It must support procedural and authored geography, geological material layers, seamless graphical presentation and efficient generation of large environments.

Terrain shall not be restricted to the visible cubic appearance of traditional block-based voxel games.

## 2. Architectural Separation

The following responsibilities must remain logically independent.

### World Definition

Describes what geographical features should exist and where they should exist.

### Terrain Generation

Determines the original physical terrain using world definitions and deterministic generation functions.

### Terrain State

Represents the current physical condition of terrain, including modifications to its original generated state.

### Terrain Rendering

Converts terrain information into visible geometry and materials.

### Terrain Collision

Provides physical collision geometry derived from terrain state.

### Terrain Streaming

Determines which terrain information and representations need to be available.

These responsibilities may cooperate through established interfaces but must not become one monolithic terrain manager.

## 3. World Definition Independence

**Status: Established**

World generation and terrain generation shall be independent systems.

The terrain generator shall consume geographical definitions rather than independently determine the geographical identity of individual chunks.

World definitions must eventually support:

- Fully procedural geography.
- Explicitly authored geography.
- Hybrid procedural and authored geography.

A designer must eventually be able to specify the locations and characteristics of mountains, forests, swamps, rivers, plains and other geographical features.

The terrain generator shall introduce appropriate local variation while respecting these definitions.

Geographical definitions should support both strict boundaries and gradual transitions.

World definitions must remain independent of voxel resolution, chunk dimensions and rendering implementation.

## 4. Geographical Layers

**Status: Planned**

Geography should be represented through independent, potentially overlapping layers rather than exclusively through predefined biomes.

Potential layers include:

- Elevation.
- Terrain ruggedness.
- Hydrology.
- Climate.
- Geology.
- Soil composition.
- Vegetation distribution.

A mountainous region may also be forested, snowy, volcanic or arid.

Biome definitions may provide convenient combinations of geographical properties without becoming the fundamental limitation of the terrain generator.

## 5. Spatial Coordinate System

**Status: Established architecture; representation details experimental**

TradeJackal shall support effectively unbounded horizontal world exploration without progressively degrading spatial precision.

The authoritative world coordinate system shall remain independent of Godot's native spatial coordinate representation.

The spatial architecture shall distinguish between:

- Global world coordinates.
- Logical tile coordinates.
- Voxel coordinates.
- Chunk coordinates.
- Local simulation coordinates.
- Local rendering coordinates.

Global spatial addresses shall utilize signed 64-bit integer representations or an equivalent precision-preserving mechanism.

Continuous positions shall support fractional movement independently of logical tiles and voxel resolution.

Rendering, mesh generation and localized physics may utilize floating-point coordinates relative to bounded local origins.

The architecture shall accommodate floating-origin techniques without modifying authoritative world positions.

Origin changes must not affect:

- Persistent world data.
- Procedural terrain generation.
- Geographical definitions.
- Entity locations.
- Terrain modifications.
- Texture alignment.
- Multiplayer synchronization.

Different clients and spatial simulation regions may maintain independent local origins.

Procedural generation must preserve spatial variation at large global coordinates and must not rely on converting unrestricted global coordinates directly into single-precision floating-point values.

Coordinate conversions must be centralized within a dedicated spatial coordinate system rather than independently implemented by unrelated systems.

Meters shall serve as the standard physical unit.

Logical tiles, voxels and chunks must not dictate geographical boundaries.

Exact global coordinate representation, spatial region dimensions, fractional precision and origin-shifting thresholds shall be determined through testing.

The initial terrain implementation must utilize the authoritative coordinate abstraction, even if dynamic origin shifting is not yet implemented.

## 6. Volumetric Terrain

**Status: Established concept; experimental resolution**

Terrain shall use a volumetric representation capable of supporting:

- Hills.
- Cliffs.
- Overhangs.
- Excavations.
- Tunnels.
- Underground cavities.

The laboratory defaults to two subdivisions per meter along each spatial axis.
The original three-subdivision configuration remains available.

The default produces:

- 50-centimeter subdivisions.
- 8 volumetric cells per cubic meter.

The final resolution shall be determined through visual and performance testing.

Terrain resolution must not become an unnecessary dependency of unrelated systems.

## 6.1. Terrain Density and Damage

**Status: Established conceptual separation; representation experimental**

Terrain material, geometric density and accumulated excavation damage shall remain logically distinct properties.

Naturally generated terrain may contain partially occupied cells or interpolated density samples to represent slopes, irregular surfaces and other non-cubic geometry.

Partial occupancy of naturally generated terrain shall not inherently constitute excavation damage.

Terrain surface extraction shall support interpolation between density samples, allowing visible terrain geometry to possess finer spatial detail than the underlying volumetric cell resolution.

Player excavation shall modify the effective physical terrain representation according to material properties and accumulated excavation progress.

Naturally generated terrain and modified terrain shall utilize the same surface extraction system.

Unmodified density information shall remain deterministically reproducible from world definitions and generation parameters.

Persistent terrain storage shall primarily represent deviations from the original generated terrain.

The precise relationship between density, occupancy, material resistance, excavation damage and neighboring terrain deformation shall be determined experimentally.

## 7. Smooth Terrain Geometry

**Status: Established concept; algorithm undecided**

Visible terrain shall be represented by a continuous mesh derived from volumetric terrain information.

The visible surface should appear organic rather than cubic.

The mesh must support localized regeneration following terrain modifications.

Potential surface extraction techniques include:

- Marching Cubes.
- Surface Nets.
- Dual Contouring.

The final algorithm shall be selected after evaluating visual quality, computational expense, collision generation and suitability for progressive deformation.

## 8. Implicit Terrain

**Status: Established**

Unmodified terrain shall be deterministically derivable from world definitions and generation parameters.

The system should not require every underground voxel to be generated, instantiated or permanently stored before it becomes relevant.

Terrain information shall be evaluated when required for:

- Visible surface generation.
- Collision generation.
- Excavation.
- Underground exploration.
- Other relevant gameplay operations.

Generated terrain may be cached when beneficial.

Individual voxels must not be represented as independent Godot scene nodes or conventional world objects.

## 9. Sparse Terrain Modifications

**Status: Established**

Persistent terrain storage should primarily represent deviations from the original generated terrain.

Unmodified terrain should remain reproducible through deterministic generation.

Potential persistent modifications include:

- Partial excavation.
- Removed material.
- Added material.
- Changed material properties.
- Surface disturbance.

The original geographical definition must remain distinguishable from the current modified terrain state.

Generation versions must eventually be preserved to prevent unintended changes to existing worlds.

## 10. Geological Layers

**Status: Planned**

Terrain shall support geographically variable material layers.

A typical excavation sequence may expose:

1. Surface vegetation.
2. Ground cover.
3. Organic soil.
4. Inorganic soil.
5. Clay or sediment.
6. Stone.

This sequence is illustrative rather than universal.

Layer thickness, material distribution and geological composition should depend on local geographical definitions.

Geological materials may eventually possess properties such as hardness, density, moisture, resource composition and excavation resistance.

Material information should be generated deterministically when required rather than requiring complete underground initialization.

## 11. Progressive Terrain Deformation

**Status: Planned; deformation algorithm undecided**

Terrain deformation shall be gradual and require appropriate time, tools and player energy.

Rapid, large-scale excavation is not a primary gameplay objective.

Damage to terrain should progressively alter the visible surface rather than necessarily remove an entire volumetric cell instantaneously.

Excavation may also influence neighboring cells to produce more natural depressions and transitions.

The relationship between material damage, density and visible deformation requires experimentation.

The terrain system must support localized geometry and collision updates without unnecessarily rebuilding large surrounding regions.

## 12. Surface Coverage

**Status: Established**

Physical geological material, visible ground coverage and three-dimensional vegetation shall remain distinct concepts.

For example, a grassy surface may consist of:

- Physical soil.
- A grass coverage texture.
- Three-dimensional grass vegetation.

Trampling or cutting grass should not necessarily modify physical terrain.

Removing ground cover may expose soil without requiring substantial excavation.

Physical excavation modifies the terrain itself.

These operations should affect only the relevant systems.

## 13. Terrain Texturing

**Status: Established concept**

Textures shall not be individually attached to volumetric cells.

Terrain materials shall be rendered continuously across voxel, mesh and chunk boundaries.

The rendering system should support:

- World-space texture mapping.
- Seamless material transitions.
- Procedural color variation.
- Multiple texture scales.
- Surface coverage blending.

Triplanar mapping shall be evaluated as a potential technique for reducing texture distortion on steep and irregular surfaces.

Texture scale must remain independent of voxel resolution.

## 14. Chunks and Streaming

**Status: Established concept; dimensions undecided**

Chunks shall serve as units of processing, streaming, caching and storage.

Chunks shall not independently determine geography.

Neighboring chunks must produce continuous terrain geometry and material presentation.

Terrain generation should prioritize information relevant to active players.

Potential optimization techniques include:

- Background generation.
- Prioritized processing queues.
- Cancellation of obsolete generation requests.
- Reusable data buffers.
- Localized mesh regeneration.
- Independent rendering and simulation distances.

Chunk dimensions and streaming distances shall be determined through testing.

## 15. Construction Boundary

**Status: Established**

Constructed buildings shall not be fundamentally represented as geological terrain.

Walls, floors, roofs, doors and other structural components should possess independent geometry and gameplay definitions.

Construction systems may query terrain for placement, support and collision information.

Construction functionality must not become an internal responsibility of the terrain generator.

## 16. Multiplayer Considerations

**Status: Established concept**

Terrain state shall ultimately be authoritative on the server.

Clients may generate original terrain locally from compatible world definitions and generation parameters.

Persistent terrain modifications must be synchronized through appropriate authoritative mechanisms.

The terrain generator and terrain state representation must remain usable without graphical rendering.

Networking implementation is not required during the initial terrain prototype.

## 17. Performance Objectives

The terrain system should minimize:

- Unnecessary subsurface generation.
- Individual object allocation.
- Redundant geographical calculations.
- Unnecessary mesh reconstruction.
- Main-thread blocking.
- Memory consumption.
- Persistent storage of reproducible information.

The initial terrain prototype shall provide diagnostics for:

- Generation duration.
- Mesh construction duration.
- Vertex count.
- Triangle count.
- Frame rate.
- Frame time.

Additional diagnostics shall be introduced as terrain functionality expands.

## 18. Unresolved Technical Decisions

The following decisions require further design or experimentation:

- Exact volumetric data representation.
- Density sampling method.
- Surface extraction algorithm.
- Relationship between terrain damage and density.
- Chunk dimensions.
- Surface discovery and lazy generation method.
- Terrain collision generation.
- Geological material sampling.
- Terrain level-of-detail implementation.
- World coordinate precision at large distances.
- Terrain modification serialization.

These decisions must not be treated as finalized.

## 19. Initial Implementation Scope

The first terrain implementation should establish:

- A minimal world definition.
- Deterministic terrain generation.
- An experimental volumetric representation.
- Smooth surface mesh generation.
- Basic terrain collision.
- Seamless grass material.
- Meaningful performance diagnostics.

Advanced geography, excavation, geological layers, streaming and multiplayer synchronization shall be introduced through subsequent milestones.

## 20. Experimental laboratory

Open project.godot in Godot 4.8 .NET with the .NET 10 SDK, build and press F5.
Run `godot --headless -- --test` after building with the .NET executable on PATH.
A graphical test also saves user://terrain-test.png.

Right drag orbits, middle drag or WASD pans, wheel zooms and Home resets.
Use B for bounds and F for debug wireframe. Edit the panel and press R or
Regenerate. Inspect shared edges at several resolutions and check that grass
stays fixed while panning. The inspector exposes center chunk X/Z and the
positive triplanar grass repeat period in meters (default 64).

### Implemented choices under evaluation

- Spatial/Grid uses signed 64-bit whole meters and normalized double fractions.
  Floor division handles negative addresses. Voxel indices must fit signed
  64 bits including normal sampling halos. Horizontal noise uses integer
  lattice hashes and bounded offsets. Elevation assumes modest vertical
  ranges. Local float geometry uses a fixed origin per run.
- WorldDefinition supplies seed, base, variation and integer feature scale
  to an elevation provider. Positive-inside float density (height minus Y)
  gives interpolated slopes independent of material and damage. The implicit
  original field is the only current state.
- Default 5 by 5 columns use 16 m cubes at 2 cells/m. Horizontal corner
  extrema bound candidate cells. Columns cache requested density samples
  including central differences for normals. Arbitrary fields need another
  candidate selector. A synthetic hollow sphere tests the mesher directly.
- Marching Cubes produces indexed triangles reusable by a separate static
  concave collision builder. Shared face determinants resolve ambiguous
  pairings. Polygon fans cannot guarantee correct interior topology for
  every field. Surface Nets may reduce vertices and Dual Contouring may
  preserve sharper features at greater complexity. Both remain untested.
- Periodic grass uses integer-derived chunk phases. Regeneration blocks the
  main thread, especially with steep relief. The lab limits grids to 600
  cells across. Dynamic origin shifts and persistent edits remain planned.

### Measurement and verification

Total time includes scene replacement. CPU generation includes mesh time,
which includes candidate selection and lazy density evaluation. Full sample
potential sums (N+1)³ per visited cube of N cells per axis, counting shared
faces per cube. Actual evaluations count cache misses including halos and
reuse samples across vertical chunks. Savings describe sample counts only.
Estimates cover indexed geometry and peak column elevation/density payloads,
excluding dictionaries, capacity, engine copies, physics and GPU allocations.

Tests cover signed boundaries, distances of ±2⁵⁵ m, deterministic generation,
multiple resolutions, adjoining positions, normals and material coordinates,
closed inward-facing cavity geometry and a physics raycast after regeneration.

## 21. Experimental geography comparison

Select Smooth (original interpolated noise), Isolated hill (fixed radial
profile), or Procedural slopes (default), then press R. Zoom out to inspect
several features. Compare 2 and 4 cells/m with the same seed. The reference
actor stays at its authored transform and may intersect terrain or float.
Development runs use disabled VSync and no engine FPS limit.

ProceduralGeography hashes global feature cell addresses and the seed.
Scale controls spacing in meters. A bounded 5 by 5 neighborhood covers every
contributing segment. Only local offsets enter floating-point distance
calculations. Neither chunk dimensions nor voxel resolution enter the field.

Randomly oriented segments have rounded ends. Distance to a segment has
unit gradient away from its centerline. Continuous piecewise linear profiles
multiply that distance change by tan(15°, 30°, 45°, 60° or 75°). Relief
limits create 0° plateaus. Taking the highest hill and cutting it with the
lowest valley ceiling preserves the active profile's grade. Low relief can
clip steep bands and small scales can limit valley depth.

The angle constraint applies to the steepest ascent of the analytic field
where differentiable. Azimuth is unrestricted. Creases have no unique slope.
Marching Cubes samples curved profiles and can span several bands in one
cell, so rendered and collision triangles can have intermediate angles.
Higher resolution reduces these errors without guaranteeing exact grades.
Tests measure field gradients, seed variation and continuity near the origin
and at ±2⁵⁵ m, plus shared mesh positions, normals and periodic material phases.

The initial implementation must not unnecessarily prevent these capabilities from being introduced later.
