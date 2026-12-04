# DREAM ISLAND

## Game Design Document · Technical Architecture · Visual Direction · AI Implementation Prompt

**Version:** 1.0\
**Date:** 03 December 2026\
**Engine:** Unity 6\
**Render Pipeline:** Universal Render Pipeline (URP)\
**Platform:** Windows PC\
**Camera:** Third-person\
**Art direction:** Stylized Low-poly\
**World:** One explorable island\
**Gameplay:** Balanced Cozy Survival\
**Primary sky asset:** FREE Skybox Extended Shader by BOXOPHOBIC

> **Core fantasy:** Survive at your own pace. Build your own little
> paradise.\
> The player arrives on a quiet island and gradually turns it into a
> place they love living in.

------------------------------------------------------------------------

# TABLE OF CONTENTS

1.  Project Vision
2.  Game Design Document
3.  World and Level Design
4.  Gameplay Systems
5.  Art Direction and Visual Reference Brief
6.  Skybox Extended Integration
7.  Technical Architecture
8.  Data Model and Save Design
9.  UI/UX and Audio
10. Performance and Quality
11. Production Roadmap
12. Acceptance Criteria and Test Plan
13. Master Prompt for AI Coding Agents
14. Per-Milestone Prompts
15. Project Risks and Decisions

------------------------------------------------------------------------

# 1. PROJECT VISION

## 1.1 High concept

DREAM ISLAND is a single-player, third-person, stylized low-poly cozy
survival game. The player wakes up on a peaceful island surrounded by
ocean, forests, meadows, lakes and mountains.

The game combines: - Exploration and discovery. - Lightweight
survival. - Resource gathering. - Crafting and building. - Farming and
fishing. - Home decoration. - Dynamic day/night and weather. -
Environmental storytelling.

The game should feel relaxing, inviting and rewarding. Survival creates
purpose, but should never become a constant source of stress.

## 1.2 Design pillars

  -----------------------------------------------------------------------
  Pillar                              Design principle
  ----------------------------------- -----------------------------------
  Relaxing survival                   Needs decline slowly; no harsh
                                      punishment loop

  Free exploration                    The player chooses where to go and
                                      what to do

  Creative home-building              The player can personalize a cozy
                                      base

  Living environment                  Time, weather, lighting and
                                      ambience evolve

  Meaningful progression              Exploration unlocks tools, recipes
                                      and new opportunities
  -----------------------------------------------------------------------

## 1.3 Target experience

A typical play session might look like this:

1.  Wake up in the cabin during a misty morning.
2.  Check the weather and today's plan.
3.  Walk through the forest to collect wood and berries.
4.  Visit the lake and catch a fish.
5.  Return home before sunset.
6.  Craft a new chair and decorate the cabin.
7.  Water crops and cook dinner.
8.  Sit outside while the sky changes to a starry night.

The game should reward small, self-directed activities rather than
forcing a long quest chain.

## 1.4 Product scope

**Initial target:** a polished vertical slice, not a massive open-world
release.

The first playable version must include: - One compact but explorable
island. - One player character. - Third-person movement and camera. -
Day/night cycle using the imported skybox asset. - At least three
weather states. - Resource gathering. - Inventory. - Basic crafting. -
Basic building placement. - Save/load.

Farming, fishing, expanded exploration, journal and additional content
follow after the core loop works.

------------------------------------------------------------------------

# 2. GAME DESIGN DOCUMENT

## 2.1 Game configuration

  Attribute           Decision
  ------------------- -----------------------------------------------
  Genre               Cozy Survival / Exploration / Building
  Camera              Third-person
  Art style           Stylized Low-poly
  World               Single island
  Mode                Single-player
  Platform            Windows PC
  Input               Keyboard + Mouse; gamepad-ready architecture
  Game day            24 real-world minutes by default
  Target frame rate   60 FPS on a defined mid-range PC test machine
  Render pipeline     URP
  Save                Versioned local save data

## 2.2 Core gameplay loop

``` mermaid
flowchart TD
    A["Explore the island"] --> B["Discover resources and places"]
    B --> C["Collect resources"]
    C --> D["Craft tools and objects"]
    D --> E["Build and personalize home"]
    E --> F["Farm, fish, cook and rest"]
    F --> G["Unlock new opportunities"]
    G --> A
```

## 2.3 Player character

### Movement

Required: - Idle. - Walk. - Run. - Jump. - Fall and land. - Interact. -
Gather. - Use tools. - Fishing animation. - Building mode.

Movement requirements: - Responsive acceleration and deceleration. -
Camera-relative movement. - Configurable walk/run speeds. - Ground
detection. - Slope handling. - Optional sprint stamina cost. - No
slippery or floaty default movement.

### Suggested controls

  Input   Action
  ------- ---------------
  WASD    Move
  Mouse   Camera look
  Shift   Run
  Space   Jump
  E       Interact
  Tab     Inventory
  B       Building mode
  C       Crafting
  M       Map
  Esc     Pause

All bindings must be configurable through Unity Input System.

## 2.4 Camera

Use Cinemachine with a third-person follow camera.

Requirements: - Follow target. - Orbit rotation. - Camera
collision/obstacle avoidance. - Smooth damping. - Configurable
sensitivity. - Configurable distance and shoulder offset. - Camera
recentering option. - Avoid clipping through terrain and buildings.

Keep camera logic independent from PlayerController.

## 2.5 Survival system

Four lightweight status values:

  Status   Meaning                                Recovery
  -------- -------------------------------------- ----------------------------
  Health   General condition                      Food, rest, recovery items
  Energy   Ability to perform strenuous actions   Rest, sleep, food
  Hunger   Need for food                          Cooked food, fruit
  Thirst   Need for water                         Safe drinking water

Design rules: - Needs decline slowly. - The player receives gentle
warnings. - Low needs reduce efficiency gradually. - Avoid sudden death
from routine play. - No loss of the entire inventory on failure. - Rest
and food should be meaningful but not mandatory every few minutes. -
Provide accessibility options for slower need decay.

## 2.6 Resource gathering

Initial resources:

  Resource   Source                              Uses
  ---------- ----------------------------------- -------------------------
  Wood       Fallen branches, designated trees   Construction, furniture
  Stone      Rock nodes                          Tools, construction
  Fiber      Bushes and plants                   Rope, basic crafting
  Fruit      Fruit trees                         Food
  Flowers    Meadow                              Decoration
  Shells     Beach                               Decoration and recipes
  Fish       Lake and ocean                      Food, journal
  Seeds      Plants and harvests                 Farming

Use resource nodes with: - Stable resource ID. - Resource definition
reference. - Current quantity/state. - Respawn rule. - Interaction
prompt. - Collection feedback. - Saveable depleted/harvested state when
necessary.

Avoid making every decorative plant harvestable.

## 2.7 Inventory

Initial capacity: 24 slots.

Features: - Stackable items. - Item categories. - Drag and drop. - Split
stack. - Move item. - Drop item. - Quick slots. - Item tooltip. - Sort
inventory. - Clear empty-slot behavior.

Inventory data should store item IDs and quantities, not direct Unity
object references.

## 2.8 Crafting

Crafting categories: - Tools. - Building parts. - Furniture. -
Storage. - Farming equipment. - Cooking equipment. - Decoration.

Recipe fields: - Recipe ID. - Display name. - Result item ID. - Result
quantity. - Ingredient list. - Required station. - Craft duration. -
Unlock condition.

Crafting transaction must be atomic from the gameplay perspective:
validate all ingredients first, then consume ingredients and grant the
result. Do not partially consume ingredients if the operation fails.

## 2.9 Building

Building categories: - Structural: floor, wall, roof, stairs. -
Furniture: bed, chair, table. - Storage: chest, shelf. - Decoration:
lamp, plant pot, painting. - Outdoor: fence, path, garden objects.

Placement flow: 1. Select a buildable object. 2. Spawn a ghost preview.
3. Follow the cursor/raycast target. 4. Apply rotation and optional grid
snapping. 5. Validate terrain, slope, bounds and overlap. 6. Display
valid/invalid feedback. 7. Confirm placement. 8. Check and consume
resources. 9. Instantiate the actual prefab. 10. Register the placed
object for saving.

Building requirements: - Configurable grid snapping. - Surface placement
mode for decorations. - Rotation. - Collision validation. - Terrain
slope validation. - Cancel placement. - Remove placed object. - Refund
policy configurable per object. - Stable placed-object ID. - Persist
position, rotation, prefab ID and custom state.

## 2.10 Farming

Crop lifecycle:

``` mermaid
stateDiagram-v2
    [*] --> Seed
    Seed --> Sprout
    Sprout --> Growing
    Growing --> Mature
    Mature --> Harvestable
    Harvestable --> [*]
```

Crop data: - Crop ID. - Seed item ID. - Harvest item ID. - Growth
duration. - Growth stages. - Water requirement. - Harvest quantity. -
Season/weather modifiers, if implemented later.

Use game time, not machine clock time. Persist growth progress and last
simulation time.

## 2.11 Fishing

Fishing loop: 1. Find a valid fishing spot. 2. Equip rod. 3. Cast. 4.
Wait for bite. 5. Trigger a simple timing/reaction interaction. 6. Catch
fish or fail. 7. Add catch to inventory and journal.

Fish data: - Fish ID. - Display name. - Icon. - Habitat. - Rarity. -
Available time window. - Preferred weather. - Catch difficulty. - Food
value. - Journal description.

Keep the minigame relaxing. Avoid highly punishing reaction windows.

## 2.12 Exploration and progression

Progress through: - Discovering named locations. - Finding notes and
environmental clues. - Crafting better tools. - Repairing paths or
bridges. - Unlocking recipes. - Expanding the home. - Completing
collection journal entries.

Do not lock the entire island behind arbitrary player levels.

------------------------------------------------------------------------

# 3. WORLD AND LEVEL DESIGN

## 3.1 Island scale

Initial design target: approximately 1.5 km × 1.5 km of world-space
bounds, with only a smaller portion fully accessible and polished in the
first vertical slice.

This is a design target, not a requirement to fill the whole area with
content immediately.

## 3.2 Regions

### A. Serenity Beach --- starting zone

-   Soft sand and shallow water.
-   Driftwood, shells and rocks.
-   Abandoned small boat.
-   Starting tutorial area.
-   View toward the island interior.

### B. Whispering Forest

-   Stylized trees in several silhouettes.
-   Collectible branches and selected resource nodes.
-   Small clearings.
-   Winding paths.
-   Bird and leaf ambience.

### C. Crystal Lake

-   Calm water.
-   Wooden dock and bridge.
-   Fishing location.
-   Morning mist.
-   Scenic cabin or campsite opportunities.

### D. Blooming Meadow

-   Wildflowers.
-   Fruit trees.
-   Farming plots.
-   Open sunset views.
-   Space for future home expansion.

### E. Cloudpeak Mountain

-   Elevated viewpoints.
-   Scenic island panorama.
-   Optional rare resources.
-   Discoverable notes and landmarks.
-   More demanding pathing, but no combat requirement.

### F. Home Sanctuary

-   Starter cabin.
-   Storage.
-   Crafting station.
-   Garden.
-   Outdoor decoration.
-   Player-defined layout.

## 3.3 World connectivity

``` mermaid
flowchart TD
    Beach["Serenity Beach"] --> Forest["Whispering Forest"]
    Beach --> Home["Home Sanctuary"]
    Forest --> Lake["Crystal Lake"]
    Forest --> Meadow["Blooming Meadow"]
    Meadow --> Mountain["Cloudpeak Mountain"]
    Home --> Meadow
    Lake --> Hidden["Optional Hidden Cove"]
```

The world should feel geographically connected. Use paths, landmarks,
sightlines and natural transitions rather than disconnected arena-like
zones.

## 3.4 Environmental storytelling

Use environmental clues instead of long exposition: - Abandoned
cabins. - Old signposts. - Weathered boats. - Journals and notes. -
Forgotten camp sites. - Broken paths and bridges. - Objects that imply
previous inhabitants.

All narrative content should be optional and discoverable.

------------------------------------------------------------------------

# 4. ART DIRECTION AND VISUAL REFERENCE BRIEF

## 4.1 Art direction

**Style:** stylized low-poly with soft, painterly lighting.

Visual characteristics: - Clean readable silhouettes. - Simplified
geometry. - Soft pastel color palette. - Carefully composed scenery. -
Warm sunlight. - Gentle atmospheric perspective. - Natural-looking
stylized water. - Soft shadows. - Cohesive material palette.

Avoid: - Excessively saturated colors. - Overly flat lighting. -
Extremely noisy textures. - Dense clutter. - Realistic assets mixed with
cartoon assets without a style pass.

## 4.2 Color language

  Time/weather   Palette
  -------------- --------------------------------------
  Morning        Pastel blue, pale yellow, soft green
  Noon           Clear blue, turquoise, natural green
  Afternoon      Warm gold, olive green
  Sunset         Orange, pink, lavender, purple
  Night          Navy, violet, moonlight blue
  Rain           Muted green, gray-blue

## 4.3 Visual reference image brief

The following are image-generation briefs. Use them to create original
concept art and mood boards. They are not screenshots of the finished
game.

### Image 01 --- Main island establishing shot

**Prompt:**

> Wide 16:9 environment concept art for a cozy low-poly survival
> exploration game. A beautiful single tropical-temperate island
> surrounded by clear turquoise ocean, soft sandy beach in the
> foreground, dense stylized pine and broadleaf forest, a calm lake,
> rolling flower meadow, distant rounded mountains, one tiny wooden
> cabin near the coast. Third-person adventure game art direction, clean
> low-poly geometry, pastel palette, soft atmospheric perspective, warm
> morning sunlight, inviting peaceful mood, professional game
> environment concept art, no text, no UI, no watermark.

### Image 02 --- Starting beach

**Prompt:**

> Stylized low-poly game environment, peaceful island starting beach,
> pale sand, driftwood, smooth rocks, turquoise shallow water, distant
> forest-covered hills, a small weathered wooden boat, warm early
> morning light, readable gameplay space, third-person camera height,
> cohesive pastel color palette, no characters, no text, no watermark.

### Image 03 --- Forest path

**Prompt:**

> Cozy stylized low-poly forest environment for a third-person survival
> game, winding dirt path through layered pine and broadleaf trees,
> small flowers and ferns, sunbeams through canopy, gentle atmospheric
> fog, readable path and landmarks, soft green palette, polished Unity
> game environment concept art, no text, no watermark.

### Image 04 --- Lake at dawn

**Prompt:**

> Dreamlike low-poly lake environment at dawn, calm reflective water,
> small wooden dock, simple wooden bridge, pine forest and rounded hills
> reflected in the lake, delicate low morning mist, pastel blue and pale
> gold sky, serene cozy game atmosphere, no text, no watermark.

### Image 05 --- Meadow and farming area

**Prompt:**

> Stylized low-poly flower meadow in a cozy survival game, colorful
> wildflowers, small vegetable garden plots, fruit trees, gentle rolling
> hills, a tiny cabin in the distance, warm late afternoon sunlight,
> soft shadows, clean geometry, inviting composition, no text, no
> watermark.

### Image 06 --- Mountain viewpoint

**Prompt:**

> Stylized low-poly mountain lookout on a peaceful island, rounded
> cliffs and layered hills, a small wooden viewing platform, panoramic
> ocean and forest below, warm golden sunset with pink and lavender sky,
> beautiful environmental composition for a cozy exploration game, no
> text, no watermark.

### Image 07 --- Player and cabin scale reference

**Prompt:**

> Third-person gameplay composition for a stylized low-poly cozy
> survival game, a small generic adventurer wearing a simple backpack
> standing outside a charming wooden cabin with a vegetable garden,
> trees and ocean in the background, camera behind and slightly above
> the character, clear character-to-environment scale, warm natural
> lighting, no text, no UI, no watermark.

### Image 08 --- Cabin interior

**Prompt:**

> Cozy stylized low-poly wooden cabin interior for a relaxing survival
> game, simple bed, wooden table, chair, shelves, plants, warm lantern
> light, large window looking out to a peaceful forest, soft pastel
> accents, polished game environment concept art, no text, no watermark.

### Image 09 --- Sunset sky mood

**Prompt:**

> Wide panoramic stylized low-poly island sky and environment at golden
> sunset, warm orange sun near horizon, soft pink and lavender cloud
> forms, darkening blue upper sky, silhouetted trees, ocean reflecting
> warm light, peaceful cinematic atmosphere, no text, no watermark.

### Image 10 --- Starry night mood

**Prompt:**

> Wide panoramic stylized low-poly island night environment, deep navy
> sky with subtle stars, gentle moonlight, calm ocean, dark forest
> silhouettes, warm light glowing from a small wooden cabin window,
> peaceful cozy mood, no text, no watermark.

## 4.4 Asset sourcing rules

-   Prefer original, properly licensed assets.
-   Check Unity Asset Store license and render pipeline compatibility.
-   Keep third-party assets in a dedicated folder.
-   Do not modify original shader files directly.
-   Create project-specific materials and wrappers separately.
-   Maintain a consistent scale and visual style.
-   Record asset source and license in an asset register.

------------------------------------------------------------------------

# 5. SKYBOX EXTENDED INTEGRATION

## 5.1 Required asset

**FREE Skybox Extended Shader --- BOXOPHOBIC**

Asset Store:
https://assetstore.unity.com/packages/vfx/shaders/free-skybox-extended-shader-107400

Treat this imported asset as the primary sky rendering foundation.

Do not: - Recreate the shader. - Replace it with the default procedural
skybox. - Guess property names. - Modify third-party source files
without necessity. - Assume it provides clouds, rain, wind or a complete
weather system.

## 5.2 Integration procedure

1.  Import the asset using Unity Package Manager or the Asset Store
    workflow.
2.  Inspect the imported folder.
3.  Read included documentation.
4.  Identify shader, materials, textures and example scenes.
5.  Verify that the project uses URP and that the shader is supported.
6.  Open the actual shader source and inspect exposed properties.
7.  Create project-owned SkyPreset ScriptableObjects.
8.  Create an adapter/controller that writes to verified shader
    properties.
9.  Test blend, rotation and fog independently.
10. Test transitions in the actual Island scene.

Do not begin writing an adapter until the shader properties and their
types have been inspected.

## 5.3 Environment architecture

``` mermaid
flowchart TD
    Time["GameTimeManager"] --> Atmosphere["AtmosphereController"]
    Weather["WeatherManager"] --> Atmosphere
    Atmosphere --> Sky["SkyboxExtendedAdapter"]
    Atmosphere --> Fog["Fog Controller"]
    Atmosphere --> Light["Directional Light Controller"]
    Atmosphere --> Ambient["Ambient Lighting Controller"]
    Sky --> Material["Imported Skybox Extended Material"]
```

Only AtmosphereController should coordinate global atmosphere values.
This prevents the weather and time systems from overwriting one another.

## 5.4 Sky presets

  Preset      Visual target
  ----------- ---------------------------------
  Sunrise     Pale pink and warm gold
  Morning     Soft blue, clear light
  Noon        Bright blue and high visibility
  Afternoon   Warm gold
  Sunset      Orange, pink and lavender
  Twilight    Purple-blue
  Night       Deep navy and moonlight

Each preset should define only verified and supported shader/material
values.

## 5.5 Day/night system

Default game day: 24 real-world minutes.

  Game time      Phase
  -------------- -----------
  05:00--07:00   Sunrise
  07:00--11:00   Morning
  11:00--15:00   Noon
  15:00--17:00   Afternoon
  17:00--19:00   Sunset
  19:00--05:00   Night

Responsibilities: - Advance game time. - Calculate sun direction. -
Blend sky presets. - Change light color and intensity. - Change fog and
ambient color. - Emit phase-change events. - Expose a pause/time-scale
control.

Do not perform expensive global illumination or reflection updates every
frame. Use controlled intervals or explicit update events.

## 5.6 Weather system

Initial weather states: - Clear. - Cloudy. - Light rain. - Heavy rain. -
Morning mist.

WeatherPreset fields: - Weather ID. - Display name. - Sky preset
reference. - Fog settings. - Wind strength. - Rain intensity. - Ambient
audio reference. - Transition duration.

Weather system should control weather effects, while
AtmosphereController resolves the final combined atmosphere using both
time and weather inputs.

------------------------------------------------------------------------

# 6. TECHNICAL ARCHITECTURE

## 6.1 Architectural principles

Use a modular, data-driven Unity architecture.

Prefer: - ScriptableObjects for static definitions. - Plain C# classes
for domain logic where practical. - MonoBehaviours for scene-bound
behavior. - Interfaces for reusable capabilities. - Events for decoupled
notifications. - Explicit dependencies. - Small, testable services.

Avoid: - A giant GameManager. - Global static state for everything. - UI
scripts containing gameplay rules. - Gameplay scripts depending directly
on UI. - Overengineering a small single-player game. - Creating
abstractions without a real use case.

## 6.2 High-level architecture

``` mermaid
flowchart TB
    Bootstrap["Bootstrap Scene"] --> Core["Game Core"]
    Core --> Services["Application Services"]
    Services --> Gameplay["Gameplay Systems"]
    Services --> Environment["Environment Systems"]
    Services --> UI["UI Systems"]
    Services --> Persistence["Persistence"]

    Gameplay --> Player["Player & Camera"]
    Gameplay --> Interaction["Interaction"]
    Gameplay --> Inventory["Inventory"]
    Gameplay --> Crafting["Crafting"]
    Gameplay --> Building["Building"]
    Gameplay --> Survival["Survival"]
    Gameplay --> Life["Farming & Fishing"]

    Environment --> Time["Day/Night"]
    Environment --> Weather["Weather"]
    Environment --> Atmosphere["Atmosphere Controller"]
    Atmosphere --> Skybox["Skybox Extended Adapter"]

    Persistence --> Save["Save Manager"]
    Persistence --> World["World State"]
```

## 6.3 Folder structure

``` text
Assets/
├── ThirdParty/
│   └── BOXOPHOBIC/
│
└── _Project/
    ├── Art/
    │   ├── Characters/
    │   ├── Environment/
    │   ├── Props/
    │   ├── Vegetation/
    │   ├── Materials/
    │   └── Textures/
    │
    ├── Audio/
    │   ├── Music/
    │   ├── Ambient/
    │   └── SFX/
    │
    ├── Prefabs/
    │   ├── Player/
    │   ├── Environment/
    │   ├── Resources/
    │   ├── Buildings/
    │   ├── Interactables/
    │   └── UI/
    │
    ├── Scenes/
    │   ├── Bootstrap.unity
    │   ├── MainMenu.unity
    │   └── Island_Main.unity
    │
    ├── Scripts/
    │   ├── Core/
    │   ├── Player/
    │   ├── Camera/
    │   ├── Interaction/
    │   ├── Inventory/
    │   ├── Crafting/
    │   ├── Building/
    │   ├── Farming/
    │   ├── Fishing/
    │   ├── Survival/
    │   ├── Environment/
    │   ├── Weather/
    │   ├── UI/
    │   └── SaveSystem/
    │
    ├── ScriptableObjects/
    │   ├── Items/
    │   ├── Recipes/
    │   ├── Crops/
    │   ├── Fish/
    │   ├── Weather/
    │   └── SkyPresets/
    │
    ├── Settings/
    └── Tests/
```

## 6.4 System responsibilities

  System        Main class              Responsibility
  ------------- ----------------------- ----------------------------------
  Bootstrap     GameBootstrap           Initialize services
  Game state    GameStateManager        Playing, paused, loading
  Time          GameTimeManager         In-game clock
  Player        PlayerController        Movement
  Camera        CameraController        Third-person camera
  Interaction   InteractionSystem       Detect and invoke interactions
  Inventory     InventoryService        Item data and transactions
  Crafting      CraftingService         Recipe validation and crafting
  Building      BuildingSystem          Placement and removal
  Survival      SurvivalManager         Health, energy, hunger, thirst
  Farming       FarmingService          Crop growth and harvest
  Fishing       FishingService          Fishing gameplay
  Weather       WeatherManager          Weather state
  Atmosphere    AtmosphereController    Resolve global visual atmosphere
  Skybox        SkyboxExtendedAdapter   Write verified shader properties
  Persistence   SaveManager             Save/load orchestration

## 6.5 Dependency rules

1.  PlayerController must not own Inventory UI.
2.  UI must not mutate game data directly.
3.  InventoryService must not depend on UI.
4.  CraftingService must not depend on Crafting UI.
5.  WeatherManager must not directly write to the skybox material.
6.  SaveManager must not contain gameplay rules.
7.  Scene objects should communicate through interfaces or services.
8.  Static definitions and mutable runtime state must remain separate.

## 6.6 Interaction interface

``` csharp
public interface IInteractable
{
    string GetInteractionPrompt();
    bool CanInteract(GameObject interactor);
    void Interact(GameObject interactor);
}
```

Implementations: - ResourceNode. - FishingSpot. - CraftingStation. -
StorageChest. - BedInteractable. - DoorInteractable. - FarmingPlot.

InteractionSystem should: - Detect nearby or targeted interactables. -
Check whether interaction is valid. - Display a prompt. - Invoke
interaction. - Clear the prompt when target changes or disappears.

## 6.7 ScriptableObject data

### ItemDefinition

``` csharp
using UnityEngine;

[CreateAssetMenu(menuName = "DreamIsland/Items/Item")]
public class ItemDefinition : ScriptableObject
{
    public string itemId;
    public string displayName;
    public Sprite icon;
    public ItemCategory category;
    public int maxStack = 99;
    public bool isStackable = true;
}
```

### CraftingRecipe

``` csharp
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "DreamIsland/Crafting/Recipe")]
public class CraftingRecipe : ScriptableObject
{
    public string recipeId;
    public ItemDefinition resultItem;
    public int resultQuantity = 1;
    public List<Ingredient> ingredients;
}
```

`Ingredient` should be a serializable type containing an item definition
reference and required quantity.

### Data separation

ScriptableObjects contain shared static definitions. Do not store
per-player quantities, crop progress or placed-object runtime state
directly in shared ScriptableObject assets.

## 6.8 Inventory domain model

``` text
InventoryData
├── Capacity
└── Slots[]
    ├── ItemId
    └── Quantity
```

Core methods: - AddItem. - RemoveItem. - HasItem. - GetItemCount. -
MoveItem. - SplitStack. - SortInventory.

The service validates operations before mutating state and emits an
InventoryChanged event after successful changes.

## 6.9 Building architecture

``` text
BuildingSystem
├── BuildingCatalog
├── PlacementController
├── PlacementPreview
├── PlacementValidator
├── GridSystem
├── RotationController
├── ConstructionService
└── BuildingSaveService
```

Validation: - World bounds. - Terrain slope. - Collision overlap. -
Valid surface. - Required materials. - Placement restrictions.

## 6.10 Scene architecture

Initial scenes: - Bootstrap. - MainMenu. - Island_Main.

Do not split the island into additive scenes until there is a measurable
streaming or memory need. If later needed, split by region and define
clear scene loading boundaries.

------------------------------------------------------------------------

# 7. DATA MODEL AND SAVE DESIGN

## 7.1 Save format

Use versioned JSON for the initial single-player implementation.

``` text
SaveData
├── SaveVersion
├── SaveTimestamp
├── PlayerData
├── InventoryData
├── SurvivalData
├── WorldTimeData
├── WeatherData
├── BuildingData[]
├── FarmingData[]
└── ExplorationData
```

Example:

``` json
{
  "saveVersion": 1,
  "playerData": {
    "position": { "x": 12.5, "y": 1.0, "z": 25.2 },
    "rotationY": 90.0
  },
  "worldTimeData": {
    "currentTimeMinutes": 420.0
  },
  "inventoryData": {
    "slots": []
  },
  "buildingData": [],
  "farmingData": [],
  "explorationData": {
    "discoveredLocationIds": []
  }
}
```

## 7.2 Persistence rules

-   Save stable IDs, not Unity object references.
-   Save prefab ID, transform and state for placed objects.
-   Save crop growth progress.
-   Save depleted resource state when required.
-   Save game time and weather state.
-   Add save version migration.
-   Write to a temporary file before replacing the primary save.
-   Keep a backup save where practical.
-   Do not save every frame.
-   Support manual save and controlled autosave.
-   Handle missing or obsolete IDs gracefully.

## 7.3 Save/load sequence

``` mermaid
sequenceDiagram
    participant UI as Save UI
    participant SM as SaveManager
    participant G as Gameplay Systems
    participant FS as File System

    UI->>SM: Request Save
    SM->>G: Capture Runtime State
    G-->>SM: Serializable SaveData
    SM->>FS: Write Temporary File
    FS-->>SM: Write Result
    SM->>FS: Replace Primary Save
    SM-->>UI: Save Result
```

------------------------------------------------------------------------

# 8. UI/UX AND AUDIO

## 8.1 Visual UI direction

Use: - Soft translucent panels. - Rounded corners. - Muted pastel
colors. - Simple icons. - Subtle animations. - Minimal HUD. - Consistent
spacing and typography.

Avoid clutter and excessive survival indicators.

## 8.2 Screens

-   Main menu.
-   In-game HUD.
-   Inventory.
-   Crafting.
-   Building catalog.
-   Map.
-   Journal.
-   Settings.
-   Pause menu.

Choose one UI technology for the MVP. uGUI is a practical option for
drag-and-drop inventory; UI Toolkit is also valid if the team prefers
it. Avoid maintaining duplicate implementations.

## 8.3 Audio

  Category      Examples
  ------------- -------------------------------
  Ocean         Waves, shoreline
  Forest        Birds, leaves, wind
  Lake          Water, insects
  Weather       Rain, gusts
  Player        Footsteps, jump
  Interaction   Collect, craft
  Music         Soft piano, acoustic, ambient

Use AudioMixer groups: - Master. - Music. - Ambient. - SFX. - UI.

Audio should adapt to biome, weather and time without abrupt
transitions.

------------------------------------------------------------------------

# 9. PERFORMANCE AND QUALITY

## 9.1 Target

Target 60 FPS on a defined mid-range Windows PC. This is a profiling
goal, not a guaranteed result.

## 9.2 Optimization methods

  Area         Method
  ------------ ------------------------------------
  Vegetation   GPU instancing, LOD
  Trees        LOD Groups
  Props        Shared meshes/materials
  Particles    Object pooling
  Lighting     Baked/mixed where appropriate
  Shadows      Controlled distance and resolution
  Terrain      Controlled detail density
  UI           Avoid unnecessary rebuilds
  Audio        Controlled voice counts
  Save         Avoid main-thread blocking

## 9.3 Profiling

Use Unity Profiler and test: - CPU frame time. - GPU frame time. -
Memory allocation. - Garbage collection. - Draw calls and batches. -
Shadow cost. - Scene loading time. - Save/load time.

Do not optimize based only on assumptions. Profile a representative
scene.

------------------------------------------------------------------------

# 10. PRODUCTION ROADMAP

## Phase 1 --- Foundation

-   Create Unity URP project.
-   Import and inspect Skybox Extended.
-   Create folder structure and scenes.
-   Implement player movement and camera.
-   Implement initial day/night transition.

**Deliverable:** A player can walk around a simple island prototype
while the sky transitions.

## Phase 2 --- World

-   Build beach, forest, lake and meadow blockout.
-   Add vegetation and water.
-   Integrate fog.
-   Add weather states.
-   Establish visual style.

**Deliverable:** A compact, visually coherent island.

## Phase 3 --- Core gameplay

-   Interaction.
-   Resource collection.
-   Inventory.
-   Survival.
-   Crafting.

**Deliverable:** Player can collect resources and craft items.

## Phase 4 --- Home and life systems

-   Building placement.
-   Furniture.
-   Farming.
-   Fishing.

**Deliverable:** Player can personalize a small home and perform daily
activities.

## Phase 5 --- UX and persistence

-   HUD.
-   Inventory and crafting UI.
-   Map and journal.
-   Audio.
-   Save/load.

**Deliverable:** A playable game loop that survives a restart.

## Phase 6 --- Polish

-   Bug fixing.
-   Performance.
-   Visual polish.
-   Accessibility.
-   Windows build.
-   Full gameplay test.

**Deliverable:** A polished vertical slice.

Estimated vertical-slice schedule: approximately 29--43 working days for
a solo developer with AI assistance, subject to asset availability and
experience.

------------------------------------------------------------------------

# 11. ACCEPTANCE CRITERIA AND TEST PLAN

  ID     Acceptance criterion         Verification
  ------ ---------------------------- --------------------------------
  AC01   Player movement works        Walk, run, jump and stop
  AC02   Camera works                 Orbit and collision
  AC03   Skybox asset is integrated   Actual imported shader is used
  AC04   Sky transition works         Morning to sunset to night
  AC05   Fog is coherent              No abrupt color mismatch
  AC06   Weather transitions          At least clear, rain and mist
  AC07   Island is explorable         Beach, forest, lake, meadow
  AC08   Interaction works            Collect a resource
  AC09   Inventory works              Add, remove and move items
  AC10   Crafting works               Craft using ingredients
  AC11   Building works               Place and remove a structure
  AC12   Save/load works              Restart and restore state

## Test scenarios

1.  Collect a resource and verify inventory quantity.
2.  Attempt to collect while inventory is full.
3.  Craft with enough ingredients.
4.  Craft with missing ingredients.
5.  Place an object in a valid location.
6.  Attempt placement in an invalid/overlapping location.
7.  Save after building and reload.
8.  Advance time across sunrise and sunset.
9.  Change weather during sunset.
10. Verify that sky, fog and lighting remain coherent.

------------------------------------------------------------------------

# 12. PROJECT RISKS AND DECISIONS

  -----------------------------------------------------------------------
  Risk                                Mitigation
  ----------------------------------- -----------------------------------
  Skybox property mismatch            Inspect imported shader before
                                      integration

  URP shader incompatibility          Test the actual material in a clean
                                      URP scene

  Lighting mismatch                   Centralized AtmosphereController

  Weather/time conflict               Resolve final atmosphere in one
                                      place

  Inventory duplication               Single authoritative
                                      InventoryService

  Building overlap                    PlacementValidator

  Save corruption                     Versioning, temporary writes,
                                      backup

  Vegetation performance              LOD, instancing, profiling

  Scope expansion                     Complete vertical slice before
                                      adding features
  -----------------------------------------------------------------------

## Decisions that must remain explicit

-   No multiplayer in the initial scope.
-   No combat system in the initial scope.
-   No procedural infinite world.
-   No online backend.
-   No mandatory quest chain.
-   No harsh survival punishment.
-   No custom replacement of the imported Skybox Extended shader.

------------------------------------------------------------------------

# 13. MASTER PROMPT FOR AI CODING AGENTS

Copy this section into Claude Code, Cursor or another coding agent after
opening the Unity project.

------------------------------------------------------------------------

## ROLE

You are the Lead Unity Engineer, Technical Game Designer and Technical
Artist responsible for implementing DREAM ISLAND.

Use this document as the source of truth for design, architecture,
visual direction and scope.

Your job is to build a real, playable Unity project. Do not merely
generate isolated scripts or a written plan.

## PROJECT CONFIGURATION

-   Unity 6.
-   Universal Render Pipeline.
-   C#.
-   Third-person camera.
-   Stylized low-poly.
-   Single-player.
-   One explorable island.
-   Balanced cozy survival.
-   Windows PC target.

## REQUIRED ASSET

Integrate the actual imported asset:

FREE Skybox Extended Shader by BOXOPHOBIC

https://assetstore.unity.com/packages/vfx/shaders/free-skybox-extended-shader-107400

The asset is mandatory.

Do not recreate it or replace it with Unity's default procedural skybox.

Inspect: - Imported folder. - Shader source. - Material assets. -
Cubemaps. - Documentation. - Example scenes. - Exposed properties and
types.

Never assume shader property names. Verify every property against the
actual imported shader before writing code that uses it.

Keep original third-party files unchanged. Put project-specific
integration code in the project folder.

Do not assume the skybox asset creates dynamic clouds, rain, wind, water
or a complete weather system. Build those systems separately when
needed.

## VISUAL REQUIREMENTS

The world must have: - Soft pastel colors. - Readable low-poly
silhouettes. - Warm sunlight. - Atmospheric perspective. - Gentle fog. -
Stylized water. - Cohesive vegetation. - Distinct morning, afternoon,
sunset and night moods.

Use the visual reference briefs in this document to generate original
concept art or guide asset selection.

Do not use placeholder cubes as the final environment.

If suitable art assets are not available, create a coherent blockout
first and clearly identify which assets remain placeholders.

## ARCHITECTURE REQUIREMENTS

Use modular systems: - GameBootstrap. - GameStateManager. -
PlayerController. - CameraController. - InteractionSystem. -
InventoryService. - CraftingService. - BuildingSystem. -
SurvivalManager. - FarmingService. - FishingService. -
GameTimeManager. - WeatherManager. - AtmosphereController. -
SkyboxExtendedAdapter. - SaveManager.

Use ScriptableObjects for static data.

Use serializable runtime data for player and world state.

Use interfaces and events where they provide real value.

Avoid: - Giant manager classes. - Circular dependencies. - UI-owned
gameplay rules. - Hardcoded item definitions throughout scripts. -
Direct global material writes from multiple systems. - Unverified
third-party shader properties.

## IMPLEMENTATION RULES

1.  Inspect the existing project before changing it.
2.  Do not assume the project is empty.
3.  Preserve existing working code and assets.
4.  Identify dependencies and installed packages.
5.  Explain any required Unity Editor actions.
6.  Implement one milestone at a time.
7.  Compile and test after each milestone.
8.  Fix errors before proceeding.
9.  Do not report a feature as complete merely because scripts exist.
10. Test actual behavior in a Unity scene.
11. Keep third-party files unchanged.
12. Record created and modified files.
13. Do not silently substitute missing assets with unrelated assets.
14. If an asset is missing, provide a clearly labeled temporary fallback
    and explain how to replace it.

## MILESTONE 1 --- INSPECT AND PREPARE

First inspect: - Unity version. - Render pipeline. - Existing scenes. -
Existing packages. - Existing assets. - Skybox Extended import. -
Existing scripts and folder structure.

Then: - Produce a project inspection report. - Verify the skybox
asset. - Create the agreed project structure. - Create Bootstrap,
MainMenu and Island_Main scenes. - Create the initial GameBootstrap and
GameStateManager.

Stop and verify compilation.

## MILESTONE 2 --- PLAYER AND CAMERA

Implement: - Input System. - Third-person movement. - Camera follow and
orbit. - Camera collision. - Walk, run and jump. - Interaction input. -
Basic animation integration.

Test movement in a simple environment.

## MILESTONE 3 --- SKY AND ATMOSPHERE

Implement: - GameTimeManager. - SkyboxExtendedAdapter. -
AtmosphereController. - Sky presets. - Day/night transitions. -
Directional light synchronization. - Fog synchronization. -
WeatherManager.

Use the actual imported asset and verified shader properties.

Test transitions in a real scene.

## MILESTONE 4 --- ISLAND

Build a small but polished island prototype: - Beach. - Forest. -
Lake. - Meadow. - Home area.

Use coherent scale, paths, landmarks, terrain and vegetation.

Do not fill the whole island with empty terrain just to meet a size
target.

## MILESTONE 5 --- CORE GAMEPLAY

Implement: - IInteractable. - ResourceNode. - Resource gathering. -
InventoryService. - Inventory UI. - SurvivalManager. -
CraftingService. - Crafting UI.

Test edge cases.

## MILESTONE 6 --- BUILDING AND LIFE

Implement: - Building catalog. - Placement preview. - Placement
validation. - Resource consumption. - Object persistence. - Farming. -
Fishing.

Test valid and invalid placement, save/load and time-based progression.

## MILESTONE 7 --- SAVE AND POLISH

Implement: - Versioned JSON save. - Save migration strategy. -
AudioMixer. - Map and journal. - Main menu and settings. - Performance
profiling. - Windows build.

## REPORTING FORMAT

After every milestone, report:

### Completed

List actual working functionality.

### Files created

List paths.

### Files modified

List paths.

### Unity Editor actions

List manual setup required.

### Tests

List tests actually performed and results.

### Known issues

List remaining bugs and limitations.

### Next milestone

State the next implementation task.

Do not claim compilation, scene testing or performance validation unless
it was actually performed.

## FIRST ACTION

Start with MILESTONE 1 only.

Inspect the project and imported Skybox Extended asset.

Do not build all game systems immediately.

Produce the inspection report and implement the project foundation.
Verify that the project compiles before moving to MILESTONE 2.

------------------------------------------------------------------------

# 14. PER-MILESTONE PROMPTS

Use these smaller prompts when the coding agent needs a focused task.

## Prompt A --- Skybox integration

> Inspect the actual imported BOXOPHOBIC Skybox Extended Shader.
> Identify its exposed properties and types from the shader source and
> material. Build a project-owned SkyboxExtendedAdapter and
> AtmosphereController. Implement smooth cubemap transitions, rotation
> and fog only using verified supported properties. Do not modify
> third-party source files. Add a test scene and report exactly which
> properties were verified.

## Prompt B --- Third-person controller

> Implement a responsive third-person player controller using Unity
> Input System, CharacterController and Cinemachine. Include walk, run,
> jump, ground detection, camera-relative movement and camera collision.
> Keep input, movement, animation and camera responsibilities separate.
> Test on a simple terrain scene.

## Prompt C --- Inventory and crafting

> Implement a data-driven inventory and crafting system using
> ItemDefinition and CraftingRecipe ScriptableObjects. Use stable item
> IDs for save data. Support stacking, add/remove, move, split stack and
> recipe validation. Crafting must validate all ingredients before
> consuming anything. Add tests for full inventory, insufficient
> materials and successful crafting.

## Prompt D --- Building

> Implement a building placement system with ghost preview, rotation,
> optional grid snapping, surface placement, collision checks, terrain
> slope checks, resource validation and cancel behavior. Persist placed
> objects using stable prefab IDs and transforms. Test both valid and
> invalid placements.

## Prompt E --- Save system

> Implement versioned JSON persistence for player transform, inventory,
> survival status, game time, weather, placed structures, farming and
> exploration state. Use stable IDs, safe file replacement, backup and
> load validation. Do not serialize GameObjects or ScriptableObject
> references directly.

------------------------------------------------------------------------

# 15. FINAL DEFINITION OF SUCCESS

DREAM ISLAND is successful as a vertical slice when a new player can:

1.  Start a new game.
2.  Spawn on the island.
3.  Walk, run and explore using a third-person camera.
4.  Experience a smooth day/night cycle using the actual Skybox Extended
    asset.
5.  Experience at least three weather states.
6.  Collect wood, stone and other resources.
7.  Manage inventory.
8.  Craft a basic object.
9.  Place a small structure or piece of furniture.
10. Save, close the game, reopen and continue.
11. Enjoy a visually coherent and relaxing environment.

**The most important quality test:**

A player should want to stop for a moment, look at the sunset over the
lake, and simply enjoy being on the island.

That feeling is the identity of DREAM ISLAND.
