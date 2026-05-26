# neotown

UE 5.7 project.

## Build

Generate project files and build via the Unreal Build Tool (UBT). The `.sln` is
not committed — regenerate it with UE's "Generate Visual Studio Project" or via
the `.uproject` context menu.

## Project layout

- `Source/neotown/` — C++ game module (Runtime)
- `Source/neotown.Target.cs` — game target
- `Source/neotownEditor.Target.cs` — editor target
- `Config/` — engine/editor/game/input ini files (committed, shared)
- `Content/` — assets (committed)

## Dependencies

- AIModule, UMG (Slate-based UI)
- Plugins: StateTree, GameplayStateTree, ModelingToolsEditorMode

## Conventions

- New C++ classes go under `Source/neotown/` following UE naming (prefix A for
  Actor, U for UObject, F for plain structs, etc.)
- Blueprint assets live in `Content/` under the appropriate feature folder
