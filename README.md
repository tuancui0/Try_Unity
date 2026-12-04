# DREAM ISLAND

Cozy survival game. Unity 6, URP, third-person, single island, single-player.

Design/architecture source of truth: [docs/DREAM_ISLAND_GDD_Technical_Architecture_Master_Prompt.md](docs/DREAM_ISLAND_GDD_Technical_Architecture_Master_Prompt.md)

## Status

This folder is pre-staged with the `Assets/_Project` structure from the GDD (section 6.3),
but no actual Unity project has been generated yet (`ProjectSettings/`, `Packages/manifest.json`, etc.)
because Unity Editor is not yet installed on this machine.

## Setup (do this next)

1. Install **Unity Hub**: https://unity.com/download
2. In Unity Hub, install **Unity 6** (latest LTS) with these modules:
   - Microsoft Visual Studio (or your preferred C# IDE integration)
   - Windows Build Support (IL2CPP)
3. In Unity Hub, click **Open** → select this folder (`D:\Desktop\DreamIsland`) as an existing project folder.
   Unity will generate `ProjectSettings/`, `Packages/`, `Library/`, etc. inside it.
4. When creating/opening, make sure the **Render Pipeline** is set to **URP (Universal Render Pipeline)**.
5. Import the required third-party asset into `Assets/ThirdParty/BOXOPHOBIC/`:
   **FREE Skybox Extended Shader** by BOXOPHOBIC —
   https://assetstore.unity.com/packages/vfx/shaders/free-skybox-extended-shader-107400
6. Create the three initial scenes under `Assets/_Project/Scenes/`:
   `Bootstrap.unity`, `MainMenu.unity`, `Island_Main.unity`.
7. Install the **Input System** and **Cinemachine** packages via Package Manager.

Once the project opens and compiles in the Unity Editor, continue with **Milestone 1** in the GDD
(section 13, "MASTER PROMPT FOR AI CODING AGENTS").
