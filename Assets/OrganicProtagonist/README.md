# Organic Protagonist — Unity 6.3 URP / Web prototype

An original non-humanoid floating organism based on the four supplied references: stippled cyan/purple petal membranes with raised veins, a violet sculptural seed, pink/cyan tendrils, and broken acidic green orbital structures. The preview is rendered from the included mesh triangles.

## Fastest Unity setup

1. Copy `Unity/Assets/OrganicProtagonist` into your project's `Assets` folder.
2. Wait for compilation, then choose **Tools → Organic Protagonist → Build Prefab**. Drag `Generated/OrganicProtagonist.prefab` into your scene.
3. Press Play. `OrganicMotion` starts small, unfolds the petals, floats, pulses, bends the tendrils and rotates the green orbit meshes. Select the root to adjust controls.
4. Parent this visual root under your player/controller object. Move the parent for gameplay; the component animates its own local position and scale. Add a simple collider to the parent if needed.

No third-party importer or runtime package is needed for this route. The builder uses the URP Lit shader already present in a URP project. Keep the folder at `Assets/OrganicProtagonist` while using the builder. Rebuilding updates the generated meshes and resets generated material settings; customize duplicate materials if you want to preserve changes.

## Files and editing

- `Models/OrganicProtagonist.obj` + `.mtl` + `Membrane.png`: editable meshes with UVs, normals and named objects. Keep these together. Import into Blender or your DCC for sculpting/remeshing. OBJ has no animation, hierarchy or stored pivots; the Unity builder restores the authored pivots from JSON.
- `Models/OrganicProtagonist.glb`: same geometry with named nodes, local pivots, PBR materials and embedded texture. Suitable for Blender and glTF viewers. Animation is provided by C#, not embedded in the GLB. Unity's normal model import route is the OBJ or provided prefab; GLB requires an importer of your choice.
- `Unity/Assets/OrganicProtagonist/OrganicMotion.cs`: runtime animation component. No editor APIs, networking, or platform-specific runtime calls.
- `OrganismMesh.json`: source geometry consumed only by the editor builder. No runtime JSON parsing.
- `Source/build-organism.cjs`: editable, deterministic procedural model generator. Requires Node.js, no external libraries. Run from a scratch folder; it writes `outputs/OrganicProtagonist`. Copy the runtime/editor scripts from this delivery alongside regenerated assets.
- `Validation.json`: per-part geometry audit. `MeshPreview.png`: actual mesh preview, without Unity bloom or your custom shader.

21 separate objects: `Core_Seed`, `Petal_01…07`, `Tendril_01…09`, `Orbit_01…03`, `Crown_Filaments`. 12,928 vertices / 25,660 triangles; five shared materials; one 512×512 PNG. About 3.19 × 3.55 × 2.84 units at full size, modeled in meters with Y up. Set the visual root scale to about 0.3 if you want roughly one meter height. Unity prefab conversion reflects the depth axis and adjusts winding; do not apply another axis conversion.

## Animation controls

- `hoverHeight`, `hoverFrequency`: local vertical travel in units and cycles per second.
- `pulseAmount`, `pulseFrequency`: breathing scale amount and cycles per second.
- `tendrilSway`: tip bending amplitude; roots remain anchored. CPU mesh deformation clones each tendril mesh per instance and cleans it up on destruction.
- `petalFlutterDegrees`: gentle hinge motion; growth folds/unfolds petals around their radial attachment points.
- `orbitDegreesPerSecond`: spin speed of the three green orbital structures.
- `growth`: 0–1 global growth control. Disable `growOnEnable` to drive this from a timeline/game script. A minimum visible bud is retained at zero.
- `growOnEnable`, `growthDuration`: automatic growth after enabling. Component context menu **Replay Growth** starts it again.

There is no skeleton, rig, baked animation clip, or blendshape dependency. Growth uses scaling plus petal hinge rotations; it does not generate new topology.

## Your chromatic shader / Toon Shader

Replace the generated materials on individual MeshRenderers with your existing materials. UV0 and normals are included; Unity-built meshes also have calculated tangents. For the membrane material, assign `Textures/Membrane.png` to your shader's color input if supported. Motion does not change shader properties, so it remains independent of either shader. Custom shader vertex displacement and CPU sway will add together; reduce one if movement becomes excessive.

The default materials are opaque, thin closed shells for predictable Web rendering. The translucent quality in the references is approximated by color, stipple, veins and emission. Enable transparency/two-sided rendering in your own shader if desired; this increases sorting and overdraw costs. To see a glow halo, enable HDR/bloom in your URP renderer/camera/volume setup; emission alone does not add bloom.

## Web performance and scope

Designed as one hero prototype, not a crowd asset. There are 21 renderers, so budget roughly 21 forward draw submissions before shadows/additional passes. Disable shadows on petals/orbits when profiling low-end devices. Start with one organism; profile your actual browser and device. Tendril mesh bending recalculates normals on about 2,350 vertices per instance per frame; use small populations. No colliders, gameplay controller, LODs, scene lighting, or browser build are included.

Each shell is closed and the audit checks finite data, valid indices, nonzero triangle areas, and two faces per edge. Attachment shells intentionally overlap; the model is not a boolean-unioned printable solid. The supplied geometry and animation are an editable visual prototype, not a recreation of all fine detail in the reference images.

Both C# files compiled against installed Unity 6000.3.22f1 libraries. Unity batch startup stalled at license initialization, so prefab generation, Play Mode and a Web build were not verified. See `ValidationNotes.txt` for the exact scope of checks. No prebuilt prefab or unitypackage is included; the editor menu generates the prefab inside your own project.
