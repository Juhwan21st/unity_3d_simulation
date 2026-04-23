# Fire Fighting Training Simulation

![Gameplay - Fire Extinguisher in Action](docs/images/Extinguisher_unity.png)

A first-person fire safety training simulation built in Unity 3D as part of a VARLab onboarding (September 2024). Players navigate an indoor environment, locate a fire, retrieve and operate a fire extinguisher through a multi-step interaction system, and extinguish all fires to complete the simulation.

## Features

- **First-Person Controller** - WASD movement, mouse-look camera, and surface-aware footstep audio that switches between floor types via trigger detection (`FirstPersonController.cs`)
- **Multi-Step Fire Extinguisher Interaction** - Pick up, remove pin, aim nozzle, and spray with particle effects and checklist integration (`FireExtinguisherInteraction.cs`)
- **Checklist System** - 8-objective checklist UI tracking player progress: spot fire, grab extinguisher, return to fire scene, pull pin, aim, squeeze, sweep, and fully extinguish (`ChecklistManagement.cs`)
- **Fire & Extinguishing Mechanics** - Particle collision-based fire extinguishing with per-fire tracking and game completion detection (`Extinguish.cs`)
- **Door Interaction** - Proximity-based door opening with progression gating (second door requires spotting the fire first) (`DoorInteraction.cs`)
- **Environmental Feedback** - Flickering emergency lights with coroutine-based timing, synchronized warning audio, and spatial fire/spray sound effects (`LightFlicker.cs`, `FireSceneInteraction.cs`)

  ![Spatial Audio Setup](docs/images/Audio.png)
- **Scene Management** - Main menu with background music and scene transitions, end-game prompt with play again/main menu options (`MainMenu.cs`, `EndGameMenu.cs`)
- **Custom 3D Asset** - Fire extinguisher modeled and textured in Blender, exported via FBX with scale and material configuration for Unity; other environment assets sourced from Unity Asset Store

| Blender (Modeling) | Unity (In-Game) |
|---|---|
| ![Blender](docs/images/Extinguisher_blender.png) | ![Unity](docs/images/Extinguisher_unity.png) |

## Tech Stack

- **Engine:** Unity 3D (URP - Universal Render Pipeline)
- **Language:** C#
- **3D Assets:** Unity Asset Store (free assets) + custom fire extinguisher modeled in Blender (FBX export)
- **Key Unity Systems:** CharacterController, Particle Systems, Audio, UI (Toggle/Text), TextMeshPro

## Project Structure

```
Assets/
  Scenes/
    GameScene1.unity    # Main menu
    GameScene2.unity    # Training simulation
  Scripts/
    FirstPersonController.cs
    FireExtinguisherInteraction.cs
    ChecklistManagement.cs
    DoorInteraction.cs
    Extinguish.cs
    FireSceneInteraction.cs
    LightFlicker.cs
    MainMenu.cs
    EndGameMenu.cs
  Materials/
  Prefabs/
  Textures/
  Videos/
```

## How to Run

1. Open the project in Unity (2022.3 LTS or compatible)
2. Open `Assets/Scenes/GameScene1.unity`
3. Press Play in the Unity Editor, or build as a standalone desktop application

## Controls

| Input | Action |
|---|---|
| WASD | Move |
| Mouse | Look around |
| E | Open doors |
| Z | Pick up extinguisher |
| X | Remove pin |
| C | Aim nozzle |
| Left Click (hold) | Spray foam |

## Optimization

- **Baked Lighting (Shadowmask)** - Switched from realtime to baked global illumination using Progressive GPU Lightmapper with ambient occlusion and high quality lightmap compression
- **Static Batching** - Marked static environment objects for batching, reducing draw call batches from 138 to 65 (53% reduction) while maintaining visual quality

![Baked Lighting Settings](docs/images/Optimization.png)

## Team

Built by a team of 3 during the VARLab onboarding at Conestoga College (September 9-13, 2024).