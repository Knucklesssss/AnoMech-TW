using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AnoMech.Core.Game.Party;
using AnoMech.Core.Map;
using AnoMech.Core.Native;
using AnoMech.Core.SimObjects;
using AnoMech.Scenarios;
using AnoMech.Scenarios.Top.P2PartySynergy;
using AnoMech.Scenarios.Top.P3HelloWorld;
using AnoMech.Scenarios.Top.P3Monitors;
using AnoMech.Scenarios.Top.P4BlueScreen;
using AnoMech.Scenarios.Top.P5Delta;
using AnoMech.Scenarios.Top.P5Omega;
using AnoMech.Scenarios.Top.P5Sigma;
using AnoMech.Scenarios.Uwu.UltimatePredation;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.UI;

namespace AnoMech.Core.Game;

// High-level orchestrator: owns the World, holds the scenario catalog, drives
// the active scenario's lifecycle, and is the single entry point UI talks to.
public sealed class Game : IDisposable
{
    // EventObj for the duty Exit portal — hidden on every scenario start so the
    // teleport-out interactable doesn't sit inside the simulated arena.
    private const uint ExitObjectBaseId = 2000139;

    public EventScheduler Events { get; } = new();
    public SimWorld World { get; }
    public SimPlayer? Player => World.Party.Player;
    // Flat registry; the zone -> phase -> scenario tree is derived from it in
    // first-appearance order.
    public IReadOnlyList<IScenario> Scenarios { get; }
    public IReadOnlyList<IZone> Zones { get; }
    private readonly Dictionary<IZone, List<IPhase>> phasesByZone = new();
    private readonly Dictionary<IPhase, List<IScenario>> scenariosByPhase = new();
    public Bgm Bgm { get; } = new();

    // Fixed scenario-local player spawn (16y south of centre).
    public static readonly Vector3 PlayerSpawnLocal = new(0f, 0f, 16f);

    // Multiplier applied only to the EventScheduler's delta. Intentionally does not
    // scale enemy/party/tether/status ticks so cast bars, animations, and movement
    // run at real time — only the timeline of scheduled events stretches/compresses.
    public float EventTimeScale { get; set; } = 1f;

    // Set by Game.Kill once the post-first-death freeze timer fires. While true,
    // Tick is a no-op so scenario events, scheduler, and world all stop.
    public bool Paused { get; set; }

    // When true, Game.Kill still posts the chat line for learning but skips every
    // gameplay side effect (HP=0, KO timeline, stun hooks, freeze timer).
    public bool GodMode { get; set; }

    private IScenario? activeScenario;

    public IScenario? ActiveScenario => activeScenario;
    private float scenarioElapsed;
    internal int RunCount { get; private set; }
    internal bool HadDeath => firstDeathScheduled;
    internal float ScenarioElapsed => scenarioElapsed;
    private bool firstDeathScheduled;
    private bool firstFreezeScheduled;
    private readonly OpcodeUpdater opcodeUpdater;

    public Game()
    {
        World = new SimWorld(Events);
        opcodeUpdater = new OpcodeUpdater(World.Map.IncomingOpcodes);
        Scenarios = new IScenario[]
        {
            new TopP2PartySynergyScenario(),
            new TopP3HelloWorldScenario(),
            new TopP3MonitorsScenario(),
            new TopP4BlueScreenScenario(),
            new TopP5DeltaScenario(),
            new TopP5SigmaScenario(),
            new TopP5OmegaScenario(),
            new UltimatePredationScenario(),
            new AnoMech.Scenarios.Top.P6AlphaOmega.TopP6AlphaOmegaScenario(),
            new AnoMech.Scenarios.Top.P6AlphaOmega.TopP6AlphaOmegaScenario(unlimitedOnly: true),
            new AnoMech.Scenarios.Top.P6AlphaOmega.TopP6AlphaOmegaScenario(extendedStart: "full"),
            new AnoMech.Scenarios.Top.P6AlphaOmega.TopP6AlphaOmegaScenario(unlimitedOnly: true, extendedStart: "unlimited"),
            new AnoMech.Scenarios.Top.P6AlphaOmega.TopP6AlphaOmegaScenario(unlimitedOnly: true, extendedStart: "unlimited-second"),
            new AnoMech.Scenarios.Top.P6AlphaOmega.TopP6AlphaOmegaScenario(extendedStart: "cosmo-meteor"),
            // Appended: multiplayer addresses scenarios by index, so inserting earlier would remap them.
            new AnoMech.Scenarios.Tea.P15LimitCut.TeaP15LimitCutScenario(),
            new AnoMech.Scenarios.Tea.P2.TeaP2Scenario(),
            new AnoMech.Scenarios.Tea.P2.TeaP2MissileScenario(),
            new AnoMech.Scenarios.Ucob.P1.UcobP1OpeningScenario(),
            new AnoMech.Scenarios.Ucob.P1.UcobP1SecondScenario(),
            new AnoMech.Scenarios.Ucob.P1.UcobP1ThirdScenario(),
            new AnoMech.Scenarios.Ucob.P2.UcobP2Scenario("從天崩地裂", 0f),
            new AnoMech.Scenarios.Ucob.P2.UcobP2Scenario("從第二次冰火雷", AnoMech.Scenarios.Ucob.P2.UcobP2Scenario.SecondRound),
            new AnoMech.Scenarios.Ucob.P2.UcobP2Scenario("從第三次冰火雷", AnoMech.Scenarios.Ucob.P2.UcobP2Scenario.ThirdQuote),
            new AnoMech.Scenarios.Ucob.P2.UcobP2Scenario("從小龍俯衝", AnoMech.Scenarios.Ucob.P2.UcobP2Scenario.Dives),
            new AnoMech.Scenarios.Ucob.P2.UcobP2Scenario("從第七零災", AnoMech.Scenarios.Ucob.P2.UcobP2Scenario.SeventhUmbral),
            new AnoMech.Scenarios.Ucob.P3.UcobQuickmarchScenario(),
            new AnoMech.Scenarios.Ucob.P3.UcobBlackfireScenario(),
            new AnoMech.Scenarios.Ucob.P3.UcobFellruinScenario(),
            new AnoMech.Scenarios.Ucob.P3.UcobHeavensfallScenario(),
            new AnoMech.Scenarios.Ucob.P3.UcobTenstrikeScenario(),
            new AnoMech.Scenarios.Ucob.P3.UcobOctetScenario(),
            new AnoMech.Scenarios.Ucob.P4.UcobP4Scenario("從頭", 0f),
            new AnoMech.Scenarios.Ucob.P4.UcobP4Scenario("從第二輪", AnoMech.Scenarios.Ucob.P4.UcobP4Scenario.SecondRound),
            new AnoMech.Scenarios.Ucob.P5.UcobP5Scenario("從頭", AnoMech.Scenarios.Ucob.P5.UcobP5Scenario.Opening),
            new AnoMech.Scenarios.Ucob.P5.UcobP5Scenario("從第二次地火", AnoMech.Scenarios.Ucob.P5.UcobP5Scenario.SecondFlares),
            new AnoMech.Scenarios.Ucob.P5.UcobP5Scenario("從第三次地火", AnoMech.Scenarios.Ucob.P5.UcobP5Scenario.ThirdFlares),
            new AnoMech.Scenarios.Ucob.P5.UcobP5Scenario("從第四次地火", AnoMech.Scenarios.Ucob.P5.UcobP5Scenario.FourthFlares)
        };

        // Derive the zone tree from the flat registry (first-appearance order).
        var zoneOrder = new List<IZone>();
        foreach (var scenario in Scenarios)
        {
            var phase = scenario.Phase;
            var zone = phase.Zone;
            if (!phasesByZone.TryGetValue(zone, out var phases))
            {
                phases = new List<IPhase>();
                phasesByZone[zone] = phases;
                zoneOrder.Add(zone);
            }
            if (!phases.Contains(phase)) phases.Add(phase);
            if (!scenariosByPhase.TryGetValue(phase, out var phaseScenarios))
            {
                phaseScenarios = new List<IScenario>();
                scenariosByPhase[phase] = phaseScenarios;
            }
            phaseScenarios.Add(scenario);
        }
        Zones = zoneOrder;
    }

    // Derived zone-tree accessors, in registry order.
    public IReadOnlyList<IPhase> PhasesOf(IZone zone) => phasesByZone[zone];
    public IReadOnlyList<IScenario> ScenariosOf(IPhase phase) => scenariosByPhase[phase];

    // selectedAi: index into the scenario's AiStrats of the strat to run, or null for
    // solo (no doppels, no AI). Defaults to 0 = run the first strat with a full party.
    // selectedWaymark: index into the scenario's WaymarkPresets; ignored when it has none.
    public void RunScenario(IScenario scenario, PartyRole? roleOverride = null, int? selectedAi = 0, int selectedWaymark = 0)
    {
        Plugin.Framework.Run(() => RunScenarioInternal(scenario, roleOverride, selectedAi, selectedWaymark));
    }

    // Multiplayer starts run synchronously so the first fixed tick follows immediately.
    internal bool StartScenarioNow(IScenario scenario, PartyRole role, int selectedAi, int selectedWaymark)
    {
        if (!scenario.SupportsMultiplayer) return false;
        if (!ZoneSession.CanStartHere() || ZoneSession.IsPlayerBusy() || !World.Map.CanLoad(scenario.Phase.Zone.TerritoryId))
            return false;
        RunScenarioInternal(scenario, role, selectedAi, selectedWaymark);
        return activeScenario == scenario;
    }

    // The selected preset, or [0] as the default.
    private static IReadOnlyList<Waymark> ResolveWaymarks(IZone zone, int selectedWaymark)
    {
        var presets = zone.WaymarkPresets;
        if (selectedWaymark >= 0 && selectedWaymark < presets.Count)
            return presets[selectedWaymark].Markers;
        return presets[0].Markers;
    }

    private void RunScenarioInternal(IScenario scenario, PartyRole? roleOverride, int? selectedAi, int selectedWaymark)
    {
        if (MultiplayerContext.InRun && !scenario.SupportsMultiplayer)
        {
            Plugin.ChatGui.PrintError("[AnoMech] 這個新增練習尚未支援多人同步，請離開多人房間後開始。");
            return;
        }
        var solo = selectedAi is null;
        var phase = scenario.Phase;
        var zone = phase.Zone;
        if (!ZoneSession.CanStartHere() || ZoneSession.IsPlayerBusy())
        {
            Plugin.Log.Warning("Game: start requires an idle player in an inn or supported residential interior.");
            return;
        }

        if (!World.Map.CanLoad(zone.TerritoryId))
        {
            Plugin.ChatGui.PrintError("[AnoMech] 切換不同副本前，請先按「離開」返回原房間。");
            return;
        }

        Plugin.Recorder?.Stop();
        ResetInternal();

        var player = Plugin.ObjectTable.LocalPlayer;
        if (player == null)
        {
            Plugin.Log.Warning("Game: no local player; aborting scenario start");
            return;
        }

        // Captured before TryLoad: false only on the first start from the origin (a true
        // zone entry), true for any restart/switch within the already-loaded zone.
        var freshLoad = !World.Map.IsZoneLoaded;

        World.HideObject(ExitObjectBaseId);
        if (!World.Map.TryLoad(
            new TargetInstance(zone.TerritoryId, zone.Origin, zone.Origin + PlayerSpawnLocal, phase.Weather),
            zone.Level, zone.ItemLevel)) return;
        World.ScenarioOrigin = zone.Origin;
        World.Map.ArmColliderDrops(zone.ColliderRemovalPoints.Select(World.Coordinates.ToGlobal));
        World.PlaceWaymarks(ResolveWaymarks(zone, selectedWaymark));
        World.CreateParty(player.ClassJob.RowId, roleOverride, solo, zone.ThirdHealer);
        // So a player's own /mk ... <mo> macro works on the doppels straight away.
        Markings.PrimeMouseoverTargets(World.Party);
        // zone.Run creates the SimArenaBoundary the out-of-arena check below reads.
        zone.Run(World);
        phase.Run(World);
        var stratName = selectedAi is { } ai && ai >= 0 && ai < scenario.AiStrats.Count
            ? scenario.AiStrats[ai].Name : "單人";
        var scenarioType = scenario.GetType().FullName ?? scenario.GetType().Name;
        var positionKey = System.Text.Json.JsonSerializer.Serialize(new[] { scenarioType, scenario.Name, selectedAi?.ToString(), stratName });
        World.PracticePositions.Begin(positionKey, FullName(scenario), stratName, scenarioType);
        scenario.Run(World, selectedAi);
        // Entering the zone always starts at spawn; a restart only recenters the player
        // if they're standing outside the arena ring (otherwise they keep their position).
        if (freshLoad)
            TeleportPlayerToSpawn();
        else
            TeleportPlayerToSpawnIfOutsideArena();
        ResetSprintCooldown();
        activeScenario = scenario;
        RunCount++;
        World.StartCombat(zone.Level);
        scenarioElapsed = 0f;

        // Reconcile BGM to the new scenario. Bgm.Play is idempotent, so switching
        // between same-track scenarios (e.g. the P5 phases) keeps playing without
        // restarting the song; a different track swaps; suppressed/no-track reverts.
        if (Plugin.Config.SuppressBgm || phase.Bgm == 0)
            Bgm.Reset();
        else
            Bgm.Play(phase.Bgm);

        Plugin.ChatGui.Print(new XivChatEntry
        {
            Type = XivChatType.SystemMessage,
            Message = new SeStringBuilder().AddText($"[AnoMech] 開始：{FullName(scenario)}{(solo ? "（單人）" : "")}").Build(),
        });
    }

    // Sprint goes on cooldown when the player presses it inside a scenario
    // (LocalPlayerInputHooks lets Original run so the recast starts). Clear it
    // here so each scenario starts with Sprint ready, regardless of whether
    // the player pressed it just before clicking Start.
    private static unsafe void ResetSprintCooldown()
    {
        var am = ActionManager.Instance();
        if (am == null) return;
        var group = am->GetRecastGroup((int)ActionType.Action, LocalPlayerInputHooks.SprintActionId);
        if (group < 0) return;
        var detail = am->GetRecastGroupDetail(group);
        if (detail == null) return;
        detail->IsActive = false;
        detail->Elapsed = 0f;
    }

    public void Tick(float deltaSeconds)
    {
        HitRangeDebug.Tick(deltaSeconds);
        if (Paused) return;
        AnoMech.Core.Combat.TargetMitigation.Tick(deltaSeconds);
        Events.Tick(deltaSeconds * (World.LimitBreaks != null ? 1f : EventTimeScale));
        World.Tick(deltaSeconds);
        if (activeScenario != null)
        {
            scenarioElapsed += deltaSeconds;
            activeScenario.Tick(deltaSeconds, scenarioElapsed);
        }
    }

    // Godmode preview: how long a swallowed-death HP-bar drop stays down before healing back.
    private const float GodmodeHealSeconds = 1.2f;

    // Single entry point for "this character died". Always posts the cause
    // to chat and, on the first call of a run, fires the on-screen overlay
    // — both happen even in godmode so the user can learn what would have
    // killed them. Gameplay side effects (OnKilled, which flips Dead, plus
    // the 5s freeze) only run outside godmode; the freeze fires once per run
    // on the first non-godmode death.
    //
    // Returns true only when the member actually went down (OnKilled ran):
    // false when it was already dead, invulnerable (GiveInvuln), or godmode
    // swallowed it. Callers that run extra on-death logic should gate on this
    // so an invuln'd/godmode'd "death" doesn't trigger gameplay consequences.
    public bool Kill(ISimPartyMember target, string cause)
    {
        if (target == null) return false;
        if (target.Dead) return false;
        // Tank invulnerabilities live in the local combat rules, not the sim status list HasStatus reads.
        // No other machine knows that buff, so a multiplayer run ignores it rather than desync the room.
        if (target is SimPlayer && !MultiplayerContext.InRun && World.Combat is { Active: true } combat && combat.SurviveLethal())
        {
            Plugin.Log.Info($"[Invuln] {DescribeName(target)} survived with a tank invulnerability: {cause}");
            return false;
        }
        if (target is SimCharacter sc && sc.HasStatus(SimParty.InvulnStatusId))
        {
            Plugin.Log.Info($"[Invuln] {DescribeName(target)} survived: {cause}");
            return false;
        }

        PrintDeath(target, cause);
        if (!firstDeathScheduled)
        {
            firstDeathScheduled = true;
            ShowFirstDeathOverlay(target, cause);
        }

        if (GodMode)
        {
            // Godmode swallows the death but still previews it: drop the player's bar and heal it
            // back a beat later. Done here rather than OnKilled (which godmode skips) so every
            // scenario gets it. Rides Game.Events; the ~1.2s restore is cosmetic, so scaling is moot.
            if (target is SimPlayer player)
            {
                player.DropHpBar();
                Events.Add(GodmodeHealSeconds, player.RestoreHpBar);
            }
            return false;
        }
        target.OnKilled();
        if (!firstFreezeScheduled)
        {
            firstFreezeScheduled = true;
#if DEBUG
            AnoMech.Windows.DamageDebugWindow.Instance?.Freeze();
#endif
            Events.Add(5f, () => Paused = true);
        }
        return true;
    }

    private static void PrintDeath(ISimPartyMember target, string cause)
    {
        Plugin.ChatGui.Print(new XivChatEntry
        {
            Type = XivChatType.SystemMessage,
            Message = new SeStringBuilder().AddText($"[AnoMech] {DescribeName(target)} 死亡：{cause}").Build(),
        });
    }

    private static string DescribeName(ISimPartyMember target) => target switch
    {
        SimPlayer => "你",
        SimPartyNpc pm => pm.DisplayName,
        _ => "角色",
    };

    private static unsafe void ShowFirstDeathOverlay(ISimPartyMember target, string cause)
    {
        var ui = UIModule.Instance();
        if (ui == null) return;
        ui->ShowErrorText($"{DescribeName(target)} died: {cause}", true);
    }

    public void Reset() => Plugin.Framework.Run(ResetNow);

    // Framework.Run runs on the next frame, which is too late for a caller that starts the next
    // scenario in this one. Framework thread only.
    internal void ResetNow()
    {
        if (activeScenario is not null)
            TeleportPlayerToSpawnIfOutsideArena();
        ResetInternal();
        Bgm.Reset();
    }

    // Pull the player back to the scenario's spawn point only if they're standing
    // outside the arena ring (e.g. knocked out of bounds, or wandered off). No-op
    // when the scenario enforces no boundary. Reads the live game-object position:
    // at scenario start the SimPlayer was just created and hasn't ticked, so its
    // cached Position is still zero. At reset this must run before ResetInternal
    // clears Party / ScenarioOrigin.
    private void TeleportPlayerToSpawnIfOutsideArena()
    {
        var lp = Plugin.ObjectTable.LocalPlayer;
        if (lp == null) return;
        if (!World.IsOutsideArena(World.Coordinates.ToLocal(lp.Position))) return;
        TeleportPlayerToSpawn();
    }

    // ScenarioOrigin must already be set (SetPosition resolves local -> world through it).
    private void TeleportPlayerToSpawn() => Player?.SetPosition(PlayerSpawnLocal);

    // Menu label, e.g. "P5 Delta".
    public static string DisplayName(IScenario scenario)
    {
        var phase = scenario.Phase;
        return string.IsNullOrEmpty(phase.Name) ? scenario.Name : $"{phase.Name} {scenario.Name}";
    }

    public static string FullName(IScenario scenario)
        => $"{scenario.Phase.Zone.Name} — {DisplayName(scenario)}";

    // Leave returns to the original room. Only meaningful when IsInInstance is true.
    // Resets the encounter first, then reverts the zone — Reset stays in-zone.
    public void Leave()
    {
        Plugin.Framework.Run(() =>
        {
            ResetInternal();
            Bgm.Reset();
            World.Map.Unload();
        });
    }

    private void ResetInternal()
    {
        activeScenario = null;
        scenarioElapsed = 0f;
        Events.Clear();
        World.Despawn();
        // BGM is owned by the callers: a scenario start reconciles it to the new
        // track (keeping it playing when unchanged); Reset/Leave stop it. Resetting
        // here would force a same-track restart on every scenario switch.

        Paused = false;
        firstDeathScheduled = false;
        firstFreezeScheduled = false;
#if DEBUG
        AnoMech.Windows.DamageDebugWindow.Instance?.ResetFreeze();
#endif
        // Input-lock flags are owned by SimPlayer (reconciled each tick, cleared on
        // its Despawn during World.Reset above) — nothing to clear here.
    }

    // Plugin.Dispose is invoked on the framework thread during unload — run
    // teardown synchronously here. The previous Framework.Run wrapper queued
    // the lambda for the *next* tick, which never fired during shutdown and
    // leaked all six LocalPlayerInputHooks hooks.
    public void Dispose()
    {
        activeScenario = null;
        Events.Clear();
        Bgm.Dispose();
        World.Dispose();
        opcodeUpdater.Dispose();
    }
}
