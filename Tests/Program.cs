if (args.Contains("--tea-only")) { TeaP15LimitCutChecks.Run(); return; }
if (args.Contains("--tea2-only")) { TeaP2Checks.Run(); return; }
if (args.Contains("--tea2m-only")) { TeaP2MissileChecks.Run(); return; }
// One phase at a time, so they can be run side by side.
Action[] ucob = [UcobP1Checks.Run, UcobP2Checks.Run, UcobP3Checks.Run, UcobP4Checks.Run, UcobP5Checks.Run];
if (args.Contains("--ucob-only")) { foreach (var i in Enumerable.Range(0, ucob.Length).Where(i => args.Length == 1 || args.Contains($"p{i + 1}"))) ucob[i](); return; }
MitigationChecks.Run();
HitRangeChecks.Run();
P2StandardChecks.Run();
P6OpeningChecks.Run();
P6MeteorChecks.Run();
P6LimitBreakGeometryChecks.Run();
MoogleP6ClockChecks.Run();
OmegaAssignmentChecks.Run();
PartyListOrderChecks.Run();
CrossMonitorChecks.Run();
TeaP15LimitCutChecks.Run();
TeaP2Checks.Run();
TeaP2MissileChecks.Run();
if (!args.Contains("--no-ucob")) foreach (var check in ucob) check();
if (args.Contains("--combat-recast-only")) { CombatRecastChecks.Run(); return; }
CombatRecastChecks.Run();
CombatTimingChecks.Run();
TankCombatChecks.Run();
HealerCombatChecks.Run();
RangedCombatChecks.Run();
MeleeCombatChecks.Run();
DarkKnightCombatChecks.Run();
SyncedCombatChecks.Run();
CombatInputChecks.Run();
StartLocationChecks.Run();
MapEntryChecks.Run();
MoogleP5GuideChecks.Run();
MoogleChecks.Run();
MoogleTimelineChecks.Run();
HelloWorldChecks.Run();
HelloWorldMechanicsChecks.Run();
TransitionChecks.Run();
TransitionScenarioChecks.Run();
Console.WriteLine("P3 regression checks passed.");
SigmaTowerChecks.Run();
DeltaSettingsChecks.Run();
BlueScreenChecks.Run();
NetChecks.Run();
MultiplayerChecks.Run();
