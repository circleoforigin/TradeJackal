# TradeJackal — General Project Guidelines

## 1. Project Vision

TradeJackal is a fully 3D, multiplayer-first sandbox adventure game designed to expand over many years through the addition of interconnected gameplay systems.

The objective is to establish a highly extensible, efficient foundation upon which new professions, activities, environments and gameplay mechanics can be introduced without requiring substantial reconstruction of existing systems.

Depth and breadth of gameplay are equally important.

## 2. Development Environment

- Engine: Godot 4.8 .NET.
- Primary language: C#.
- Development platform: Windows.
- Version control: Git.
- Project directory: C:\Projects\TradeJackal.

Native C++ extensions may be considered when profiling demonstrates a genuine performance requirement.

## 3. Unified Project

TradeJackal shall maintain one primary project, repository and codebase.

Client, local server, dedicated server, shared definitions and development tools should coexist within this project wherever technically practical.

Logical separation between systems does not require separate projects.

Avoid duplicated definitions, independently maintained communication contracts and unnecessary external dependencies.

## 4. Modular Architecture

The application shall follow a modular monolith architecture.

Each system shall:

- Have a clearly defined purpose.
- Own its relevant data and functionality.
- Encapsulate its internal implementation.
- Expose deliberate interfaces where necessary.
- Minimize dependencies on unrelated systems.
- Remain independently testable wherever practical.

Systems must not gradually absorb responsibilities belonging to other systems.

Avoid universal managers, circular dependencies and unnecessary inheritance.

Prefer composition over inheritance.

Use direct interfaces for immediate requests and events for appropriate notifications. Neither communication method should be imposed universally.

## 5. Class and File Organization

Classes should be small, focused and understandable.

- Generally maintain one primary class per file.
- Organize source files by system and responsibility.
- Review classes exceeding approximately 300 lines.
- Document justification for classes exceeding approximately 500 lines.
- Prefer short, clearly named methods.
- Avoid deeply nested logic and excessive method complexity.

These thresholds are review guidelines rather than absolute limits.

Do not artificially fragment coherent functionality solely to reduce line counts.

## 6. Extensibility

Design systems so that additional functionality can be introduced without unnecessarily modifying unrelated systems.

Prefer data-driven definitions and component-based functionality.

An entity should acquire new capabilities through additional components and systems rather than through increasingly complex inheritance hierarchies.

Do not implement speculative gameplay systems simply because they may eventually be needed.

Establish appropriate boundaries and implement functionality when required.

## 7. Multiplayer-First Architecture

The authoritative world simulation shall remain logically independent of client presentation.

Single-player gameplay should ultimately operate through a local authoritative server.

Multiplayer gameplay should use the same fundamental simulation and gameplay rules through a remote server.

The dedicated server must eventually be capable of operating without graphical rendering.

Gameplay rules must not be duplicated between client and server.

## 8. Performance

Performance is a foundational architectural consideration.

Where appropriate, prefer:

- Data-oriented processing.
- Batched operations.
- GPU instancing.
- Spatial partitioning.
- Localized updates.
- Asynchronous processing.
- Deterministic procedural generation.
- Sparse data storage.
- Independent simulation update frequencies.
- Levels of simulation and rendering detail.

Do not instantiate unnecessary objects or process information that is not currently required.

Avoid premature optimization unsupported by profiling.

Performance-sensitive systems must provide meaningful diagnostics.

## 9. Presentation Independence

Gameplay functionality shall remain independent of graphical representation.

Models, textures, animations and other graphical assets must be replaceable without unnecessarily changing gameplay definitions or persistent world data.

The primary viewing perspective shall be a rotatable, zoomable isometric-style camera.

Gameplay systems must not unnecessarily depend upon that perspective, preserving the possibility of first-person, third-person and VR gameplay.

## 10. Documentation

Maintain concise, authoritative design specifications for individual systems.

Each specification should establish:

- Purpose.
- Responsibilities.
- Architectural boundaries.
- Relevant data.
- Dependencies and interfaces.
- Performance considerations.
- Established decisions.
- Experimental decisions.
- Unresolved questions.
- Implementation status.

Review the relevant specifications before modifying a system.

Update documentation whenever implementation changes established architectural decisions or interfaces.

Clearly distinguish planned functionality from implemented functionality.

## 11. Development Workflow

Implement one manageable milestone at a time.

Before implementation:

- Review applicable project guidelines.
- Review the relevant system specification.
- Identify unresolved decisions affecting the implementation.

During implementation:

- Preserve established architectural boundaries.
- Avoid unrelated changes.
- Test functionality incrementally.

After implementation:

- Compile and validate the application.
- Report test results.
- Document limitations and significant decisions.
- Provide instructions for manual testing.

Do not silently override established design decisions.

Do not proceed into unrelated milestones without approval.

## 12. Decision Authority

Design decisions shall be classified as:

- Established: Must be preserved unless explicitly revised.
- Experimental: Subject to testing and evaluation.
- Planned: Intended future functionality, not necessarily implemented.
- Undecided: Requires further investigation or design discussion.

Implementation agents may recommend changes but must not silently convert experimental or undecided proposals into permanent architectural commitments.