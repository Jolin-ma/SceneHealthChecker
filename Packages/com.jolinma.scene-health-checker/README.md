# Scene Health Checker

Open it with **Tools > Scene Health Checker**, then press **Scan Scene**. It scans the open scenes.

| Check | What it flags |
|---|---|
| Missing Script | Components whose script can't be found |
| High Poly | Meshes over the per-object triangle budget |
| Big Texture | Textures over the size limit, listed once each |
| Realtime Shadows | Lights that calculate shadows while the game runs |
| Grab Setup | Meta Interaction SDK grab components set up wrong (field names checked against 205.0.0) |
| Scene Triangles | Total triangles over the scene budget (Quest 3 / 3S starting point) |

The scan only reads the scene. **Export Report** writes a Markdown file to a `Reports` folder that ignores itself in Git.

## Add it to a project

**Window > Package Manager > + > Install package from disk**, then pick this folder's `package.json`.

This writes the folder's location on your computer into the project's `Packages/manifest.json`. In a shared project, agree with your team before committing that change.

Tested on Unity 6000.3.
