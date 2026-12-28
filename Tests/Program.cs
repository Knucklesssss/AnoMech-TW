if (args.Contains("--tea-only")) { TeaP15LimitCutChecks.Run(); return; }
if (args.Contains("--tea2-only")) { TeaP2Checks.Run(); return; }
if (args.Contains("--tea2m-only")) { TeaP2MissileChecks.Run(); return; }
if (args.Contains("--ucob-only")) { UcobP1Checks.Run(); return; }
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
UcobP1Checks.Run();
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
