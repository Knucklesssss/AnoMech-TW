using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using AnoMech.Pointers;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Game.ClientState.Objects.Types;
using Dalamud.Hooking;

namespace AnoMech.Core.Recording;

internal sealed unsafe partial class CombatRecorder
{
    private int Write(string type, string body)
    {
        lock (recordingGate)
        {
            var current = writer;
            if (current?.IsHealthy != true) return 0;
            return WriteCoreLocked(current, type, body);
        }
    }

    private int WriteHook(string hookName, string type, string body)
    {
        lock (recordingGate)
        {
            var current = writer;
            if (current?.IsHealthy != true) return 0;
            return WriteCoreLocked(current, type, body, hookName);
        }
    }

    private void WriteCause(string hookName, string type, string body, uint actionId = 0)
    {
        lock (recordingGate)
        {
            var current = writer;
            if (current?.IsHealthy != true) return;
            var sequence = WriteCoreLocked(current, type, body, hookName);
            if (sequence > 0)
            {
                activeCauseSeq = (this, current, sequence);
                QueueActionMetadataLocked(actionId);
            }
        }
    }

    private int WriteCoreLocked(RecordingWriter current, string type, string body, string? hookName = null)
    {
        if (!ReferenceEquals(writer, current) || !current.IsHealthy) return 0;
        var sequence = captureSeq + 1;
        var t = Stopwatch.GetElapsedTime(startedAt).TotalSeconds;
        var line = $"{{\"t\":{t.ToString("F3", CultureInfo.InvariantCulture)},"
                 + $"\"captureSeq\":{sequence},\"e\":\"{type}\",{body}}}";
        if (!current.TryWriteLine(line))
        {
            SyncWriterDiagnosticsLocked(current);
            FailWriterLocked(current);
            return 0;
        }

        captureSeq = sequence;
        EventCount++;
        counts[type] = counts.GetValueOrDefault(type) + 1;
        if (hookName != null) hookFired.Add(hookName);
        return sequence;
    }

    private static string CauseSuffix(int? causeSeq)
        => causeSeq is > 0 ? $",\"causeSeq\":{causeSeq.Value}" : ",\"causeSeq\":null";

    private static string F(float v) => v.ToString("F3", CultureInfo.InvariantCulture);

    private static string R(float v) => v.ToString("R", CultureInfo.InvariantCulture);

    private static string Escape(string s) => RecordingJson.Escape(s);
}
