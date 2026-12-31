using AnoMech.Core;
using AnoMech.Core.Recording;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

if (args is ["game-window", var config, var openAt])
{
    AnoMech.Plugin.PluginInterface.ConfigDirectory = new(config);
    var wait = new DateTime(long.Parse(openAt)) - DateTime.Now;
    if (wait > TimeSpan.Zero) Thread.Sleep(wait);
    using var log = new LogManager();
    log.Open();
    Thread.Sleep(500);
    return;
}

var name = "魔物\"\\\n\t\u0000😀";
var escaped = RecordingJson.Escape(name);
Check(JsonSerializer.Deserialize<string>('"' + escaped + '"') == name, "JSON escaping round-trips.");
Check(JsonSerializer.Deserialize<string>('"' + RecordingJson.Escape("\ud800") + '"') == "\ufffd", "Invalid surrogate is replaced.");
var file = Path.Combine(Path.GetTempPath(), "anomech-recording-" + Guid.NewGuid() + ".jsonl");
try
{
    using var writer = new RecordingWriter(new StreamWriter(new FileStream(file, FileMode.CreateNew,
        FileAccess.Write, FileShare.Read), new UTF8Encoding(false)) { AutoFlush = true });
    Parallel.For(0, 100, i => Check(writer.TryWriteLine($"{{\"capture\":{i}}}"), "Concurrent write succeeds."));
    string[] lines;
    using (var reader = new StreamReader(new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)))
        lines = reader.ReadToEnd().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
    Check(lines.Length == 100 && lines.Select(line => JsonDocument.Parse(line).RootElement.GetProperty("capture").GetInt32()).Distinct().Count() == 100,
        "Every concurrent record is immediately readable as an intact JSON line.");
    Check(writer.Close() && writer.Close() && !writer.IsHealthy && !writer.TryWriteLine("late"), "Close is idempotent and rejects late records.");
}
finally { File.Delete(file); }

var broken = new RecordingWriter(new FailingWriter());
Check(!broken.TryWriteLine("record") && !broken.IsHealthy && broken.ErrorCount == 1 && broken.LastError!.Contains("disk full"), "Write failure becomes visible.");
Check(!broken.TryWriteLine("later") && broken.ErrorCount == 1 && !broken.Close(), "Faulted recording cannot report a successful seal.");
var flushFailure = new RecordingWriter(new FailingWriter(failFlush: true));
Check(flushFailure.TryWriteLine("record") && !flushFailure.TryFlush() && !flushFailure.Close(), "Flush failure prevents successful seal.");
var tracker = new VfxCaptureTracker();
Check(tracker.TryStart(RecordedVfxKind.Actor, 42, out var first, out _), "First VFX is tracked.");
Check(tracker.TryStart(RecordedVfxKind.Actor, 42, out var next, out var replaced)
    && replaced == first && next.Id != first.Id, "Reused native address receives a new recording identity.");
Check(tracker.TryEnd(RecordedVfxKind.Actor, 42, out var ended) && ended == next && tracker.Count == 0, "End removes current identity.");

// A new plugin file restarts the plugin in every open game window at once, and they share one config folder.
var shared = Directory.CreateTempSubdirectory("anomech-windows-");
try
{
    var now = DateTime.Now;
    var sameSecond = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerSecond)).AddSeconds(2.2);
    var windows = Enumerable.Range(0, 2).Select(_ => Process.Start(Environment.ProcessPath!,
        ["game-window", shared.FullName, sameSecond.Ticks.ToString()])).ToArray();
    foreach (var window in windows) window.WaitForExit();
    Check(windows.All(window => window.ExitCode == 0), "Two game windows that load the plugin in the same second both get their event log.");
}
finally { shared.Delete(true); }
Console.WriteLine("Recording checks passed.");

static void Check(bool success, string message)
{
    if (!success) throw new Exception(message);
}

sealed class FailingWriter(bool failFlush = false) : StringWriter
{
    public override void WriteLine(string? value)
    {
        if (!failFlush) throw new IOException("disk full");
        base.WriteLine(value);
    }
    public override void Flush() => throw new IOException("flush failed");
}

namespace AnoMech
{
    internal static class Plugin
    {
        internal static class PluginInterface { internal static DirectoryInfo ConfigDirectory = null!; }
    }
}
