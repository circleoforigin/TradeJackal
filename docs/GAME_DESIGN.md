# TradeJackal — Game Design Specification

## 1. Game Vision

TradeJackal is a fully 3D, multiplayer-first sandbox adventure RPG designed to expand over many years through interconnected gameplay systems.

The game shall emphasize:

- Meaningful exploration and adventure.
- Persistent player and community development.
- Deep combat and noncombat professions.
- Economic interdependence between players.
- Environmental interaction and stewardship.
- Meaningful contributions to the development of the world.

Combat shall be an important aspect of gameplay, but shall not be the sole measure of player progression or usefulness.

## 2. World Structure

**Status: Established**

The world shall consist of interconnected, individually defined area maps rather than a single continuously generated landscape.

Each map shall possess:

- A unique geographical identity.
- Defined geographical boundaries.
- Connections to neighboring maps.
- Environmental characteristics.
- Resource distributions.
- Opportunities for exploration and development.

Maps may vary considerably in size, shape, climate and geography.

The world shall be expandable through the introduction of additional maps and connections without requiring reconstruction of existing areas.

Transitions between maps need not be seamless, but should maintain the impression of a geographically continuous world.

## 3. Map Design Philosophy

**Status: Established**

Maps shall be created through a combination of authored geographical definitions and deterministic procedural generation.

Designers shall establish the geographical identity, structure and important characteristics of a map. Procedural generation shall produce appropriate environmental details within those constraints.

Neither completely handcrafted nor unrestricted procedural generation shall be the primary method of map creation.

Map creation shall be supported by dedicated development tools.

## 4. Map Classification

**Status: Established concept**

### Settlement Maps

Settlement maps shall provide substantial opportunities for permanent player settlement and development.

They should generally contain:

- Predetermined claimable territories.
- Accessible foundational resources.
- Opportunities for agriculture and resource production.
- Surrounding wilderness.
- Opportunities for community infrastructure.

The geographical characteristics of each settlement map should influence its available resources and economic opportunities.

### Adventure Maps

Adventure maps shall emphasize exploration, danger, discovery and resource acquisition.

They may contain:

- Rare or geographically restricted resources.
- Dangerous creatures.
- Ruins and other points of interest.
- Underground environments.
- Limited, predetermined settlement opportunities.

Settlement and adventure maps shall not necessarily be visually distinguishable solely by their classification.

## 5. Settlement and Land Ownership

**Status: Established concept; mechanics planned**

Permanent settlement shall occur within designated claimable territories.

Claiming territory shall grant additional permissions regarding construction, development and interaction with that territory.

Ownership shall restrict unauthorized interference by other players.

Established settlements should provide increased protection from naturally occurring hostile creatures.

Exact ownership rules, territorial dimensions, protective boundaries and abandonment mechanics remain undecided.

## 6. Exploration and Transportation

**Status: Established concept**

Travel between locations should possess geographical, economic and gameplay significance.

Roads should generally provide safer routes through the wilderness without eliminating danger entirely.

Travel away from established routes should offer opportunities for discovery alongside increased risk.

Transportation of resources and goods should create meaningful logistical considerations and opportunities for economic activity.

Infrastructure development may improve accessibility, transportation efficiency and regional safety.

Fast travel mechanics remain undecided.

## 7. Resources and Environmental Stress

**Status: Established concept; mechanics planned**

Natural resources shall exist within environmental systems rather than functioning exclusively as independently replenishing resource nodes.

Resource availability, regeneration and quality may be influenced by environmental conditions and player activity.

Environmental Stress shall represent the detrimental effects of excessive exploitation or environmental disturbance.

Examples include:

- Excessive logging reducing forest regeneration and timber quality.
- Overfishing reducing fish populations.
- Environmental restoration improving resource sustainability.
- Habitat improvements encouraging wildlife populations.

Players should possess meaningful opportunities to restore, maintain and improve productive environments.

Exact Stress calculations, recovery rates and environmental simulation boundaries remain undecided.

## 8. World Development

**Status: Established concept; mechanics planned**

Player activity should contribute to the persistent development of the world.

Development opportunities may include:

- Establishing settlements.
- Improving roads and transportation infrastructure.
- Developing fishing locations.
- Establishing and expanding mines.
- Restoring forests and other natural environments.
- Improving local resource production.
- Unlocking additional exploration opportunities.

Development should create meaningful changes to the world rather than exclusively increasing abstract numerical statistics.

## 9. Terrain Interaction

**Status: Established direction; mechanics undecided**

Unrestricted player-driven terrain deformation shall not be a foundational gameplay requirement.

Terrain shall primarily be generated during map creation and compiled into efficient runtime representations.

Player interaction with the physical environment shall occur through controlled gameplay systems appropriate to the location, activity and ownership permissions.

Mining, construction, agriculture and other environmental activities need not rely upon unrestricted volumetric terrain modification.

## 10. Visual Direction

**Status: Established direction; details experimental**

TradeJackal shall utilize a fully three-dimensional environment with a rotatable, zoomable isometric-style camera.

The visual direction should emphasize:

- Readable geographical features.
- Predominantly level or gently sloping landscapes interrupted by meaningful elevation changes.
- Distinct angular terrain surfaces.
- Environmental detail provided through textures, vegetation and independent three-dimensional objects.
- A balance between environmental scale and gameplay accessibility.

The environments of classic adventure RPGs such as Secret of Mana and Secret of Evermore serve as conceptual inspiration rather than exact visual specifications.

## 11. Initial Development Objective

The first major development objective shall be the creation of a playable settlement map.

Development shall initially focus on:

1. Experimental terrain geometry.
2. Terrain mesh compilation and optimization.
3. Map authoring tools.
4. Authored geographical generation.
5. Environmental presentation.
6. Creation of the first settlement map.
7. Foundational character and gameplay systems.

Individual systems shall be implemented incrementally according to the project guidelines established in AGENTS.md.

This specification describes design intentions rather than implemented functionality.