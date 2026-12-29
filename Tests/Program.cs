if (args.Contains("--tea-only")) { TeaP15LimitCutChecks.Run(); return; }
if (args.Contains("--tea2-only")) { TeaP2Checks.Run(); return; }
if (args.Contains("--tea2m-only")) { TeaP2MissileChecks.Run(); return; }
if (args.Contains("--haste-only")) { HasteChecks.Run(); return; }
// One part at a time, so they can be run side by side.
(string Name, Action Run)[] ucob = [("p1", UcobP1Checks.Run), ("p2", UcobP2Checks.Run), ("p3", UcobP3Checks.Run), ("p4", UcobP4Checks.Run), ("p5", UcobP5Checks.Run), ("rooms", UcobRoomChecks.Run)];
if (args.Contains("--ucob-only")) { foreach (var check in ucob.Where(c => args.Length == 1 || args.Contains(c.Name))) check.Run(); return; }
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
if (!args.Contains("--no-ucob")) foreach (var check in ucob) check.Run();
if (args.Contains("--combat-recast-only")) { CombatRecastChecks.Run(); return; }
CombatRecastChecks.Run();
CombatTimingChecks.Run();
TankCombatChecks.Run();
HealerCombatChecks.Run();
RangedCombatChecks.Run();
MeleeCombatChecks.Run();
DarkKnightCombatChecks.Run();
SyncedCombatChecks.Run();
HasteChecks.Run();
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
