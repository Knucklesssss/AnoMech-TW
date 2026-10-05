# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

AnoMech ("Another FFXIV mechanics simulator") is a Dalamud plugin that **simulates FFXIV raid mechanics client-side** — it spawns fake `BattleChara` instances (party doppels and bosses) into the live game, drives their actions, and renders the canonical VFX/cast bars/tethers so players can practice mechanics solo. Currently covers TOP P2–P6 and UWU Ultimate Predation, but the engine is general-purpose. Why it matters: every change runs inside the game process and writes game memory directly.

The reference scenario is **TOP P5 Delta** (`Scenarios/Top/P5Delta/`). Treat it as the canonical example of how a scenario consumes the engine — when designing new APIs, look at how it would read there. Scenarios are nested by family (e.g. `Scenarios/Top/`); IDs that recur across phases of the same family live in a shared `<Family>Constants.cs` (e.g. `Scenarios/Top/TopConstants.cs`). Why: new scenarios get a template to copy, and IDs are not redefined per phase.

## Build / run

- Build: `dotnet build AnoMech/AnoMech.csproj` from the repo root (see the Dalamud note below). Output is `AnoMech/bin/Debug/AnoMech.dll`. Why: it is the only way to check a change compiles.
- The csproj uses `Dalamud.NET.Sdk/13.0.0` (net9.0), matching the TC client's Dalamud 13. No NuGet restore tweaks are needed. Why: upgrading the SDK breaks compatibility with the TC client.
- The SDK defaults to the Global client's Dalamud at `%AppData%/XIVLauncher/addon/Hooks/dev/`. If that holds a newer build (API 14 is net10), the build fails with CS1705. Point it at the TC Dalamud instead:
  `DALAMUD_HOME="$APPDATA/FFXIVSimpleLauncher/Dalamud/Injector" dotnet build AnoMech/AnoMech.csproj`
- Tests: `DALAMUD_HOME="$APPDATA/FFXIVSimpleLauncher/Dalamud/Injector" dotnet run --project Tests/AnoMech.P3.Tests.csproj`. It compiles only the dependency-free files listed in its csproj (plus `Core/Game/Ai/*.cs` by wildcard, against a stub `SimWorld` in `Tests/NativeStubs.cs`), so rules you want tested must live outside Dalamud-bound classes. The other `Tests.*` projects (LimitBreak, Native, NpcCollection, Opcodes, PartyLayout, Positions, Recording) each cover one subsystem; run them too. Why: logic placed in a Dalamud-bound class cannot be tested at all.
- Tests do not replace in-game checks: for UI / behavior changes, ask the user to run the plugin; you cannot. Why: passing tests say nothing about what renders in game.
- In-game entry point: chat command `/anomech` (alias `/ano`) opens the main window. Subcommands: `config`, `start`, `start solo`, `reset`, `leave`, `mark`, `actions`, `net`, `npc`, `record`, `positions`. Buttons in the main window run scenarios and despawn/reset. Why: tell the user exactly how to verify a change in game.

## Comments

Write a comment only for what the code cannot say itself — rationale, a non-obvious constraint, why the obvious approach was avoided. Delete comments that:
- restate a symbol's name in prose (`// P5 arena state` above `InitP5Arena`);
- restate literals or contract visible at a glance (`// TerritoryId 1363` beside `TerritoryId => 1363`);
- narrate what an edit changed (git records that);
- re-explain what an interface member's own doc already says;
- pile on examples for something trivial.

When unsure, cut it — sparse and load-bearing beats thorough. Scenario AI strats (`*Ai.cs`) go stricter: no comments, intent carried entirely by descriptive method names.

Why: generated code here tends toward comments that restate the code, which then go stale.

## Architecture

### SimObjects

**`Core/SimObjects/`** holds in-world entities. All implement `ISimObject` (`Tick(float)`, `bool IsActive`, `Despawn()`). The contract and design rules live in the header comment of `ISimObject.cs` — read it before adding a new SimObject type. Party members are `SimPartyNpc` (doppels) and `SimPlayer` (the local player), both `ISimPartyMember`. **Spawn through the parent** (`SimWorld.SpawnEnemy`, `SimWorld.Tether`, …) — never `new` these from outside. Why: the parent owns lifetime, so despawn cascades and no stray `BattleChara` is left in the game.

### Scenarios
`Scenarios/IScenario.cs` is the contract: `Run(SimWorld world, int? selectedAi)`. `Game.RunScenario` wires up origin snapshot, party init, waymarks, then invokes `Run`. A scenario typically declares its event timeline via `world.Events.Add(offset, action)` — the EventScheduler then fires each lambda at the scheduled time. The TOP P5 Delta scenario at `Scenarios/Top/P5Delta/` is split into `TopP5DeltaScenario` (event timeline + spawns + casts), `TopP5DeltaAi` (party-member movement choreography), `TopP5DeltaState` (per-run randomization), `TopP5DeltaSettingsWindow` + `TopP5DeltaStateOverrides` (debug overrides). Why: keeping timeline, AI, and state apart keeps the AI and state testable without Dalamud.

### Scenario timeline conventions
- **Use absolute time literals in `world.Events.Add`.** Every entry in a scenario's `Run` should be `world.Events.Add(<absolute t>, ...)` from scenario start (e.g. `55f`, `56.5f`) — not `<base> + offset` arithmetic, named time constants, or chained `Events.Add` calls inside event handlers. The whole scenario timeline should be readable top-to-bottom as a single list of absolute timestamps. If state needs to flow between events, store it on `TopP5DeltaState` (or the equivalent scenario-state object) and have each handler read/mutate it.

### Heavy native interop
Most SimObject code is `unsafe` and walks `FFXIVClientStructs` types directly (`BattleChara*`, `GameObject*`, `StatusManager`, `CastInfo`, `Timeline`, `DrawData`, `CharacterManager`, `ClientObjectManager`, `GroupManager.MainGroup`, `UIState.Hate/Hater`, `AgentHUD`, `AtkArrayData`). Why: a wrong field offset here crashes the game instead of throwing.

## Non-obvious things to know before changing engine code

- **Scenarios only start at controlled locations; CharacterManager registration is unconditional.** Scenario runs are hard-gated at `Game.RunScenarioInternal` via `ZoneSession.CanStartHere()` (inns and the housing apartments allowed by `StartLocationRules`); UI gates in `Plugin.OnCommand "start"` and `MainWindow` are friendly UX layers over the same invariant. Every spawned BattleChara — party doppels (via `PartyCreator.Populate`) and visible bosses — is inserted into `CharacterManager._battleCharas` and unregistered in the matching `Despawn`. This is safe only because those locations keep us out of the open-world render-cache teardown crash path (mechanism documented in `Core/EnmityHud.cs`). A resolver hook (`Hook<>` on `LookupBattleCharaByEntityId`) was tried as an alternative and removed: it crashed reliably via Reloaded.Hooks trampoline interaction with upstream `ActorControl` detours. With doppels in the array the canonical `LookupBattleCharaByEntityId` resolves them, so `_PartyList` drives status icons, timers and Targetable on its own; `PartyHud` only writes `MainGroup.PartyMembers` per frame (the addon's render-members path is gated on `MemberCount > 0`). Why: allowing scenarios in the open world, or retrying the hook, brings back a known crash.
- **Status countdowns are managed by us, not the engine.** Direct-slot writes via `Statuses.Apply` / `Statuses.Remove` keep `bc->StatusManager.Status[]` packed at low indices; `SimTether` re-stamps its visible counter against its own elapsed time. Don't trust the engine's StatusManager decrement. Why: the engine's decrement corrupts the displayed timers.
- **Cast bars are entirely simulated.** `SimEnemy.Cast` (implemented in `SimCast`) writes `CastInfo` directly and ticks the cast itself; on completion it manually fires an `ActionEffectHandler.Receive` with a synthetic header so the release animation/VFX play. Bypassing `Character::StartCast` means the AOE telegraph (omen) is never auto-spawned — `SimOmen` spawns it manually. Why: switching to `StartCast` silently loses the ground telegraphs.
- **Bad VFX paths crash on the file thread.** Always validate via `Plugin.DataManager.FileExists` before spawning a VFX — `VfxFunctions`, `SimOmen` and `SimArenaBoundary` already do this. Why: an invalid path crashes the game, not the plugin.
- **Movement requires both `SetPosition` and a timeline override.** Direct field writes only move the hitbox/nameplate; the visible model needs `SetPosition` (propagates to DrawObject) plus the run-loop timeline passed as `BaseOverride` for the model to animate. See `Core/Game/Movement.cs` (`StartAnim`). Why: without it the model slides across the floor instead of running.
- **`Game` is the orchestrator, `SimWorld` is the root SimObject.** `Game` lives in `Core/Game/` (not `SimObjects/`) because it's not an in-world entity — it owns the World and holds the scenario catalog. Why: orchestration logic does not belong in SimObjects.
- **`EventTimeScale` only scales the `EventScheduler`.** Cast bars, animations, movement, and status ticks all run at real time. The speed control in `MainWindow` sets `EventTimeScale` so a scenario's timeline can be sped up without breaking visible animation timing; it is forced to 1x while limit breaks are active (`Game.Tick`). Why: scaling anything else desyncs animations from the timeline.
