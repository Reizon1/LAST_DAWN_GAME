using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace LastDawn.EditorTools.Bridge
{
    /// <summary>
    /// Puente de archivos para controlar el editor abierto desde fuera (Claude Code).
    /// Escribe una línea en ClaudeBridge/cmd.txt: "&lt;id&gt; &lt;comando&gt; [args]".
    /// Comandos: ping, reset, compile, tests &lt;EditMode|PlayMode&gt; [filtro], play &lt;segundos&gt;, stop,
    /// exec &lt;Tipo.Completo.Metodo&gt; [arg]. Resultado en ClaudeBridge/result_&lt;id&gt;.txt.
    /// Toda la consola se copia en ClaudeBridge/console.log.
    /// </summary>
    [InitializeOnLoad]
    public static class ClaudeBridge
    {
        static readonly string Dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "ClaudeBridge"));
        static string CmdPath => Path.Combine(Dir, "cmd.txt");
        internal static string LogPath => Path.Combine(Dir, "console.log");

        const string KPending = "CB_Pending";
        const string KErrors = "CB_CompileErrors";
        const string KWarnCount = "CB_WarnCount";
        const string KPlayUntil = "CB_PlayUntil";
        const string KLogStart = "CB_LogStart";

        static double _nextPoll;
        static readonly object FileLock = new object();

        static ClaudeBridge()
        {
            Directory.CreateDirectory(Dir);
            Application.logMessageReceivedThreaded += OnLog;
            CompilationPipeline.assemblyCompilationFinished += OnAssemblyCompiled;
            EditorApplication.update += Update;
            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            api.RegisterCallbacks(new TestCallbacks());
            PlayerSettings.runInBackground = true;
            // Tras recargar el editor, una ejecución de tests antigua sin marca de tiempo se considera colgada.
            var stale = SessionState.GetString(KPending, "");
            if (stale.StartsWith("tests") && stale.Split('|').Length < 3) SessionState.SetString(KPending, "");
        }

        static void OnLog(string message, string stack, LogType type)
        {
            var sb = new StringBuilder();
            sb.Append('[').Append(DateTime.Now.ToString("HH:mm:ss")).Append("][").Append(type).Append("] ").Append(message);
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
            {
                var firstLines = string.Join("\n    ", (stack ?? "").Split('\n').Take(4));
                if (firstLines.Length > 0) sb.Append("\n    ").Append(firstLines);
            }
            sb.Append('\n');
            lock (FileLock)
            {
                try { File.AppendAllText(LogPath, sb.ToString()); } catch { /* ignorar */ }
            }
        }

        static void OnAssemblyCompiled(string assembly, CompilerMessage[] messages)
        {
            var errors = messages.Where(m => m.type == CompilerMessageType.Error)
                .Select(m => $"{m.file}({m.line},{m.column}): {m.message}");
            var current = SessionState.GetString(KErrors, "");
            var joined = string.Join("\n", errors);
            if (joined.Length > 0) SessionState.SetString(KErrors, current + joined + "\n");
            var warn = SessionState.GetInt(KWarnCount, 0) + messages.Count(m => m.type == CompilerMessageType.Warning);
            SessionState.SetInt(KWarnCount, warn);
        }

        static void Update()
        {
            var now = EditorApplication.timeSinceStartup;
            if (now < _nextPoll) return;
            _nextPoll = now + 0.25;

            HandlePending(now);

            if (!File.Exists(CmdPath)) return;
            string line;
            try
            {
                line = File.ReadAllText(CmdPath).Trim();
                File.Delete(CmdPath);
            }
            catch { return; }
            if (string.IsNullOrEmpty(line)) return;

            var parts = line.Split(new[] { ' ' }, 4, StringSplitOptions.RemoveEmptyEntries);
            var id = parts[0];
            var cmd = parts.Length > 1 ? parts[1] : "ping";
            var a1 = parts.Length > 2 ? parts[2] : null;
            var a2 = parts.Length > 3 ? parts[3] : null;

            var pending = SessionState.GetString(KPending, "");
            if (cmd == "reset")
            {
                SessionState.SetString(KPending, "");
                Write(id, "RESET (pending era: " + pending + ")");
                return;
            }
            // Si el usuario está jugando (Play Mode no iniciado por el puente), no se interrumpe.
            if (EditorApplication.isPlayingOrWillChangePlaymode && pending.Length == 0 &&
                (cmd == "compile" || cmd == "tests" || cmd == "play" || cmd == "stop" || (cmd == "exec" && a1 != null && a1.Contains("Builder"))))
            {
                Write(id, "USER_PLAYING: el editor está en Play Mode; espera a que el usuario salga");
                return;
            }
            var busyBlocking = pending.StartsWith("compile") || pending.StartsWith("tests");
            if (busyBlocking && cmd != "ping")
            {
                Write(id, "BUSY " + pending);
                return;
            }

            try
            {
                switch (cmd)
                {
                    case "ping":
                        Write(id, $"pong playing={EditorApplication.isPlaying} compiling={EditorApplication.isCompiling} pending={pending}");
                        break;
                    case "compile":
                        SessionState.SetString(KErrors, "");
                        SessionState.SetInt(KWarnCount, 0);
                        SessionState.SetString(KPending, $"compile|{id}|{now.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
                        SessionState.SetString(KLogStart, LogLength().ToString());
                        AssetDatabase.Refresh();
                        break;
                    case "tests":
                        if (EditorUtility.scriptCompilationFailed)
                        {
                            Write(id, "TESTS NOT RUN: hay errores de compilación");
                            break;
                        }
                        SessionState.SetString(KPending, $"tests|{id}|{now.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
                        var mode = a1 == "PlayMode" ? TestMode.PlayMode : TestMode.EditMode;
                        var filter = new Filter { testMode = mode };
                        if (!string.IsNullOrEmpty(a2)) filter.testNames = null;
                        if (!string.IsNullOrEmpty(a2)) filter.groupNames = new[] { a2 };
                        ScriptableObject.CreateInstance<TestRunnerApi>().Execute(new ExecutionSettings(filter));
                        break;
                    case "play":
                        var secs = a1 != null ? double.Parse(a1, System.Globalization.CultureInfo.InvariantCulture) : 5;
                        SessionState.SetString(KPending, $"play|{id}");
                        SessionState.SetString(KPlayUntil, (now + secs + 2).ToString(System.Globalization.CultureInfo.InvariantCulture));
                        SessionState.SetString(KLogStart, LogLength().ToString());
                        if (!EditorApplication.isPlaying) EditorApplication.isPlaying = true;
                        break;
                    case "stop":
                        EditorApplication.isPlaying = false;
                        Write(id, "stopping");
                        break;
                    case "exec":
                        Write(id, Exec(a1, a2));
                        break;
                    default:
                        Write(id, "UNKNOWN " + cmd);
                        break;
                }
            }
            catch (Exception e)
            {
                SessionState.SetString(KPending, "");
                Write(id, "EXCEPTION " + e);
            }
        }

        static void HandlePending(double now)
        {
            var pending = SessionState.GetString(KPending, "");
            if (pending.Length == 0) return;
            var p = pending.Split('|');
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            switch (p[0])
            {
                case "compile":
                    var start = double.Parse(p[2], inv);
                    if (now - start < 4.0 || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
                    var errs = SessionState.GetString(KErrors, "");
                    // Si la compilación falló y no se capturaron los mensajes, se avisa igualmente.
                    if (errs.Length == 0 && EditorUtility.scriptCompilationFailed) errs = "La compilación ha fallado (ver Editor.log)\n";
                    var res = errs.Length == 0 ? "COMPILE OK" : "COMPILE ERRORS\n" + errs;
                    res += $"\nwarnings={SessionState.GetInt(KWarnCount, 0)}\n--- console ---\n" + LogSince();
                    SessionState.SetString(KPending, "");
                    Write(p[1], res);
                    break;
                case "tests":
                    // Ejecución colgada (p. ej. el runner no arrancó): se libera a los 15 min.
                    if (p.Length > 2 && now - double.Parse(p[2], inv) > 900 && !EditorApplication.isPlaying)
                    {
                        SessionState.SetString(KPending, "");
                        Write(p[1], "TESTS TIMEOUT: la ejecución no terminó");
                    }
                    break;
                case "play":
                    var until = double.Parse(SessionState.GetString(KPlayUntil, "0"), inv);
                    if (now < until) return;
                    if (EditorApplication.isPlaying) { EditorApplication.isPlaying = false; return; }
                    if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                    SessionState.SetString(KPending, "");
                    Write(p[1], "PLAY DONE\n--- console ---\n" + LogSince());
                    break;
            }
        }

        internal static void FinishTests(string summary)
        {
            var pending = SessionState.GetString(KPending, "");
            if (!pending.StartsWith("tests")) return;
            SessionState.SetString(KPending, "");
            Write(pending.Split('|')[1], summary);
        }

        static string Exec(string target, string arg)
        {
            if (string.IsNullOrEmpty(target)) return "exec needs Type.Method";
            var dot = target.LastIndexOf('.');
            var typeName = target.Substring(0, dot);
            var methodName = target.Substring(dot + 1);
            var type = AppDomain.CurrentDomain.GetAssemblies()
                .Select(a => a.GetType(typeName, false))
                .FirstOrDefault(t => t != null);
            if (type == null) return "TYPE NOT FOUND " + typeName;
            var flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            var method = type.GetMethods(flags).FirstOrDefault(m => m.Name == methodName &&
                m.GetParameters().Length == (arg == null ? 0 : 1));
            if (method == null) return "METHOD NOT FOUND " + methodName;
            var result = method.Invoke(null, arg == null ? null : new object[] { arg });
            return "EXEC OK\n" + (result?.ToString() ?? "");
        }

        static long LogLength()
        {
            lock (FileLock) { return File.Exists(LogPath) ? new FileInfo(LogPath).Length : 0; }
        }

        static string LogSince()
        {
            long.TryParse(SessionState.GetString(KLogStart, "0"), out var start);
            lock (FileLock)
            {
                if (!File.Exists(LogPath)) return "";
                using var fs = new FileStream(LogPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                if (start > fs.Length) start = 0;
                fs.Seek(start, SeekOrigin.Begin);
                using var sr = new StreamReader(fs);
                var text = sr.ReadToEnd();
                return text.Length > 20000 ? text.Substring(text.Length - 20000) : text;
            }
        }

        static void Write(string id, string text)
        {
            try { File.WriteAllText(Path.Combine(Dir, $"result_{id}.txt"), text); } catch { /* ignorar */ }
        }

        class TestCallbacks : ICallbacks
        {
            public void RunStarted(ITestAdaptor testsToRun) { }
            public void TestStarted(ITestAdaptor test) { }
            public void TestFinished(ITestResultAdaptor result) { }

            public void RunFinished(ITestResultAdaptor result)
            {
                var sb = new StringBuilder();
                sb.AppendLine($"TESTS {result.TestStatus} pass={result.PassCount} fail={result.FailCount} skip={result.SkipCount} inconclusive={result.InconclusiveCount}");
                var failed = new List<ITestResultAdaptor>();
                Collect(result, failed);
                foreach (var f in failed)
                {
                    sb.AppendLine($"FAIL {f.FullName}: {f.Message}");
                    var st = (f.StackTrace ?? "").Split('\n').Take(3);
                    foreach (var s in st) sb.AppendLine("    " + s.Trim());
                }
                FinishTests(sb.ToString());
            }

            static void Collect(ITestResultAdaptor r, List<ITestResultAdaptor> into)
            {
                if (!r.HasChildren)
                {
                    if (r.TestStatus == TestStatus.Failed) into.Add(r);
                    return;
                }
                foreach (var c in r.Children) Collect(c, into);
            }
        }
    }
}
