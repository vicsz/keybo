namespace Loupedeck.KeyboPlugin
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Text;
    using System.Text.Json;
    using System.Text.RegularExpressions;

    public record CodexThread(String Id, String Name, SessionStatus Status);

    // Reads the Codex app's own thread list and transcripts, so Codex threads can sit on session keys.
    // These files are undocumented. All knowledge of their format stays in this class.

    public sealed class CodexThreads
    {
        public const String BundleId = "com.openai.codex";

        private const String ProcessName = "ChatGPT";
        private const Int32 TailBytes = 256 * 1024;
        private const Int32 MaxTurnBytes = 16 * 1024 * 1024;
        private const Int32 NameLength = 40;

        private static readonly String Home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        private static readonly String Database = Path.Combine(Home, ".codex", "state_5.sqlite");
        private static readonly String Logs = Path.Combine(Home, "Library", "Logs", BundleId);

        private static readonly Regex DesktopLogName = new Regex(@"^(codex-desktop-[0-9a-f-]{36}-)(\d+)-t", RegexOptions.Compiled);

        // The route is the chat on screen even when the browser sidebar belongs to a different conversation.
        // A queue request is a fallback for older Codex versions that did not log the route.
        private static readonly Regex RouteLine = new Regex(@"^(\S+) \w+ \[electron-message-handler\] IAB_LIFECYCLE received browser sidebar owner sync\b.*\bownerRoutePath=(\S+)", RegexOptions.Compiled);
        private static readonly Regex QueueLine = new Regex(@"^(\S+) \w+ \[AppServerConnection\] response_routed\b.*\bconversationId=([0-9a-f-]{36}).*\bmethod=thread/queue/list\b", RegexOptions.Compiled);
        private static readonly Regex ThreadRoute = new Regex(@"^/local/([0-9a-f-]{36})(?:[/?#]|$)", RegexOptions.Compiled);

        // A thread untouched for this long is not working, whatever its transcript last said.
        private static readonly TimeSpan BusyQuietLimit = TimeSpan.FromMinutes(10);

        // Only threads with recent writes can be busy or waiting, so older transcripts are never opened.
        private static readonly TimeSpan ActiveLimit = TimeSpan.FromHours(12);

        private record Row(String Id, String Name, String RolloutPath);

        private record OpenEvent(DateTimeOffset At, String Id, Boolean IsRoute);

        private sealed class OpenLog
        {
            public Int64 Offset;
            public OpenEvent Latest;
        }

        // How far each transcript has been read, and the turn's state at that point.
        private sealed class Turn
        {
            public Int64 Offset;
            public SessionStatus Status = SessionStatus.Idle;
            public String PendingInput;
        }

        private readonly Dictionary<String, Turn> _turns = new();
        private readonly Dictionary<String, OpenLog> _openLogs = new();
        private readonly Object _openLock = new();
        private String _logLaunch;

        private List<Row> _rows;
        private DateTime _databaseWritten;
        private String _lastError;

        // Null until the thread list has been read once, so a failed first read never looks like no threads.
        public IReadOnlyList<CodexThread> Read()
        {
            this.RefreshRows();

            if (this._rows == null)
            {
                return null;
            }

            var running = IsRunning();
            return this._rows.Select(r => new CodexThread(r.Id, r.Name, running ? this.ReadStatus(r.RolloutPath) : SessionStatus.NotRunning)).ToList();
        }

        public static void Open(String id)
        {
            if (Link(id) is String link)
            {
                Shell.Start("/usr/bin/open", link);
            }
        }

        public String ReadOpenThreadId(Int32 pid)
        {
            lock (this._openLock)
            {
                return this.ReadOpenThreadId(new DirectoryInfo(Logs), pid);
            }
        }

        // Logs roll over by date and are split by process. Use the front app's PID to locate its launch,
        // then compare events within that launch by their own time, regardless of which file was written last.
        private String ReadOpenThreadId(DirectoryInfo directory, Int32 pid)
        {
            try
            {
                var logs = directory.EnumerateFiles("codex-desktop-*.log", SearchOption.AllDirectories)
                    .Where(f => f.Length > 0)
                    .OrderByDescending(f => f.LastWriteTimeUtc)
                    .ToList();
                var processId = pid.ToString(CultureInfo.InvariantCulture);
                var launch = logs.Select(f => DesktopLogName.Match(f.Name))
                    .FirstOrDefault(m => m.Success && m.Groups[2].Value == processId)?.Groups[1].Value;

                if (launch != this._logLaunch)
                {
                    this._openLogs.Clear();
                    this._logLaunch = launch;
                }

                if (launch == null)
                {
                    return null;
                }

                OpenEvent latest = null;

                foreach (var log in logs.Where(f => f.Name.StartsWith(launch, StringComparison.Ordinal)))
                {
                    if (latest?.IsRoute == true && log.LastWriteTimeUtc < latest.At.UtcDateTime)
                    {
                        break;
                    }

                    latest = NewerOpenEvent(latest, this.ReadOpenLog(log));
                }

                return latest?.Id;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return null;
            }
        }

        private OpenEvent ReadOpenLog(FileInfo log)
        {
            if (!this._openLogs.TryGetValue(log.FullName, out var state) || log.Length < state.Offset)
            {
                state = new OpenLog();
                this._openLogs[log.FullName] = state;
            }

            if (log.Length > state.Offset)
            {
                foreach (var line in ReadLines(log.FullName, state.Offset, false, out state.Offset))
                {
                    var route = RouteLine.Match(line);
                    var match = route.Success ? route : QueueLine.Match(line);

                    if (match.Success && DateTimeOffset.TryParse(match.Groups[1].Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var at))
                    {
                        // An explicit route away from a local chat clears the selection.
                        var id = route.Success ? ThreadRoute.Match(route.Groups[2].Value).Groups[1].Value : match.Groups[2].Value;
                        state.Latest = NewerOpenEvent(state.Latest, new OpenEvent(at, Guid.TryParseExact(id, "D", out _) ? id : null, route.Success));
                    }
                }
            }

            return state.Latest;
        }

        // Once Codex reports routes, queue refreshes are no longer evidence of a switch.
        private static OpenEvent NewerOpenEvent(OpenEvent previous, OpenEvent next)
        {
            if (previous == null || next == null)
            {
                return next ?? previous;
            }

            if (previous.IsRoute != next.IsRoute)
            {
                return next.IsRoute ? next : previous;
            }

            return next.At >= previous.At ? next : previous;
        }

        // The database only changes when Codex writes, so it is read again only then.
        private void RefreshRows()
        {
            var written = new[] { Database, Database + "-wal" }.Where(File.Exists).Select(File.GetLastWriteTimeUtc).DefaultIfEmpty().Max();

            if (this._rows != null && written == this._databaseWritten)
            {
                return;
            }

            try
            {
                var json = RunSqlite(
                    "select id, name, title, rollout_path from threads " +
                    "where archived = 0 and source not like '{%' and preview <> ''");

                using var document = JsonDocument.Parse(String.IsNullOrWhiteSpace(json) ? "[]" : json);
                this._rows = document.RootElement.EnumerateArray()
                    .Select(t => new Row(GetString(t, "id"), ToName(GetString(t, "name"), GetString(t, "title")), GetString(t, "rollout_path")))
                    .ToList();
                this._databaseWritten = written;

                if (this._lastError != null)
                {
                    PluginLog.Info("Codex threads are readable again");
                    this._lastError = null;
                }
            }
            catch (Exception ex) when (ex is JsonException || ex is InvalidOperationException || ex is KeyNotFoundException || ex is System.ComponentModel.Win32Exception)
            {
                // Codex was mid-write. Keep the list we had and read it again next time.
                // This retries every poll, so each distinct error is logged once.
                if (ex.Message != this._lastError)
                {
                    PluginLog.Warning(ex, "Could not read Codex threads");
                    this._lastError = ex.Message;
                }
            }
        }

        // Codex names a thread after a while. Until then, the start of your first message stands in.
        private static String ToName(String name, String title)
        {
            var text = (String.IsNullOrWhiteSpace(name) ? title : name)?.Trim() ?? "Untitled";
            return text.Length > NameLength ? text.Substring(0, NameLength) : text;
        }

        // A turn starts and then completes or is stopped. In between, a request for your input means it is waiting.
        private SessionStatus ReadStatus(String path)
        {
            try
            {
                var info = new FileInfo(path);

                if (!info.Exists || DateTime.UtcNow - info.LastWriteTimeUtc > ActiveLimit)
                {
                    this._turns.Remove(path);
                    return SessionStatus.Idle;
                }

                // Only what Codex added since the last poll is read. A file that shrank, or grew too much
                // while unread, is scanned again from its end.
                if (!this._turns.TryGetValue(path, out var turn) || info.Length < turn.Offset || info.Length - turn.Offset > MaxTurnBytes)
                {
                    turn = ScanTurn(path);
                    this._turns[path] = turn;
                }
                else if (info.Length > turn.Offset)
                {
                    foreach (var line in ReadLines(path, turn.Offset, false, out turn.Offset))
                    {
                        Apply(turn, line);
                    }
                }

                if (turn.Status == SessionStatus.Busy && turn.PendingInput != null)
                {
                    return SessionStatus.Waiting;
                }

                return turn.Status == SessionStatus.Busy && DateTime.UtcNow - info.LastWriteTimeUtc > BusyQuietLimit ? SessionStatus.Idle : turn.Status;
            }
            catch (IOException)
            {
                return SessionStatus.Idle;
            }
        }

        // Every step Codex takes is logged at length, and a generated image is a 6 MB line, so a turn can start
        // far before the end. Reads further back until it finds the turn's start or end. With neither in the
        // last 16 MB, the turn is still running: a finished one ends with its task_complete.
        private static Turn ScanTurn(String path)
        {
            var length = new FileInfo(path).Length;

            for (var bytes = (Int64)TailBytes; ; bytes *= 4)
            {
                var start = Math.Max(0, length - bytes);
                var lines = ReadLines(path, start, start > 0, out var end);
                var hasEdge = lines.Any(IsTurnEdge);

                if (hasEdge || start == 0 || bytes >= MaxTurnBytes)
                {
                    var turn = new Turn { Offset = end, Status = hasEdge || start == 0 ? SessionStatus.Idle : SessionStatus.Busy };

                    foreach (var line in lines)
                    {
                        Apply(turn, line);
                    }

                    return turn;
                }
            }
        }

        private static void Apply(Turn turn, String line)
        {
            if (!line.Contains("task_") && !line.Contains("turn_aborted") && !line.Contains("function_call"))
            {
                return;
            }

            try
            {
                using var json = JsonDocument.Parse(line);

                if (!json.RootElement.TryGetProperty("payload", out var payload))
                {
                    return;
                }

                switch (GetString(payload, "type"))
                {
                    case "task_started":
                        turn.Status = SessionStatus.Busy;
                        break;
                    case "task_complete":
                    case "turn_aborted":
                        turn.Status = SessionStatus.Idle;
                        turn.PendingInput = null;
                        break;
                    case "function_call" when GetString(payload, "name")?.StartsWith("request_user_input") == true:
                        turn.PendingInput = GetString(payload, "call_id");
                        break;
                    case "function_call_output" when turn.PendingInput != null && GetString(payload, "call_id") == turn.PendingInput:
                        turn.PendingInput = null;
                        break;
                }
            }
            catch (JsonException)
            {
                // Not an event line. Skip it.
            }
        }

        private static Boolean IsTurnEdge(String line) =>
            line.Contains("\"task_started\"") || line.Contains("\"task_complete\"") || line.Contains("\"turn_aborted\"");

        // Whole lines from start to the last newline. end is where the next read starts, so a half-written last
        // line is read again next time. Starting mid-file, the first line is cut off and skipped.
        private static List<String> ReadLines(String path, Int64 start, Boolean skipFirst, out Int64 end)
        {
            using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            var bytes = new Byte[file.Length - start];

            file.Seek(start, SeekOrigin.Begin);
            file.ReadExactly(bytes);

            var complete = Array.LastIndexOf(bytes, (Byte)'\n') + 1;
            end = start + complete;

            var lines = Encoding.UTF8.GetString(bytes, 0, complete).Split('\n').Where(l => l.Length > 0);
            return (skipFirst ? lines.Skip(1) : lines).ToList();
        }

        // The link that opens a thread, or null.
        private static String Link(String id) => Guid.TryParse(id, out _) ? $"codex://threads/{id}" : null;

        private static Boolean IsRunning()
        {
            var processes = Process.GetProcessesByName(ProcessName);
            var running = processes.Length > 0;

            foreach (var process in processes)
            {
                process.Dispose();
            }

            return running;
        }

        private static String RunSqlite(String query)
        {
            // When Codex is idle it closes the database and SQLite deletes -wal and -shm. A read-only reader can't
            // recreate them (error 14), but with nothing open there's nothing in flight, so read the file as is.
            var target = File.Exists(Database + "-shm") ? Database : new Uri(Database).AbsoluteUri + "?immutable=1";
            var result = Shell.Run("/usr/bin/sqlite3", "-readonly", "-json", "-cmd", ".timeout 1000", target, query);

            if (result.ExitCode != 0)
            {
                throw new InvalidOperationException("sqlite3: " + result.Error.Trim());
            }

            return result.Output;
        }

        private static String GetString(JsonElement element, String name) =>
            element.ValueKind == JsonValueKind.Object && element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
    }
}
