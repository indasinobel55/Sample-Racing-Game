# Sample-Racing-Game

**DriveRush3D** is a 3D circuit racing game built in **Unity 6**. Upgraded from an
infinite runner, it features rear-wheel-drive BMW physics, a 3-lap checkpoint system
with best-lap tracking, and a procedural track builder. Adaptive URP graphics let it
scale from high-end PCs down to mobile, with Android-ready touch UI controls.

## Controls

| Action     | Keyboard             | Gamepad        | Touch       |
| ---------- | -------------------- | -------------- | ----------- |
| Accelerate | `W` / `Up`           | Right trigger  | **GAS**     |
| Brake      | `S` / `Down` / `Space` | Left trigger | **BRAKE**   |
| Steer left | `A` / `Left`         | Left stick     | **<**       |
| Steer right| `D` / `Right`        | Left stick     | **>**       |

All input is gathered by `VehicleInputHandler`, smoothed, and forwarded to
`BMWVehicleController`. It uses Unity's Input System when available and falls back to
the legacy Input Manager, so it works regardless of the project's *Active Input
Handling* setting.

## Project structure

```
Assets/
  _Project/
    Scenes/      RacingCircuit.unity (main), SampleScene.unity
    Prefabs/     Coin, Obstacle, RoadTitle
    Fonts/       LiberationSans
    Scripts/
      Camera/      RacingCameraController, CameraFollow
      Environment/ Coin
      Graphics/    PlatformGraphicsBootstrap (PC vs mobile URP)
      Managers/    GameManager, HUDController, SimpleObjectPool, PlayerController (legacy)
      Racing/      RaceManager, CircuitTrackBuilder, CircuitDefinition, TrackCheckpoint
      Spawning/    RoadGenerator, TileDecorator
      Vehicle/     BMWVehicleController, VehicleInputHandler
      Editor/      DriveRushSetupMenu (scene generator)
  Settings/      URP pipeline / renderer / volume assets
```

## Getting started

1. Open the project in **Unity 6** (6000.5.x).
2. Open `Assets/_Project/Scenes/RacingCircuit.unity`.
3. Press **Play**.

To regenerate the sample scene from scratch, use the **DriveRush** menu in the Unity
editor (*Build Racing Sample Scene*, *Add Racing Scene To Build Settings*,
*Configure Android Build Settings*).

> Note: Unity-generated folders (`Library/`, `Temp/`, `obj/`) and IDE project files
> (`*.csproj`, `*.sln`) are intentionally excluded via `.gitignore`; Unity recreates
> them on open.
