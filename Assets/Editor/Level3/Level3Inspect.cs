using System.Linq;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastDawn.EditorTools.Level3
{
    /// <summary>Volcado de la jerarquía del Nivel 3 (posición, tamaño de colisión y componentes) para revisar el trazado.</summary>
    public static class Level3Inspect
    {
        public static string Dump(string arg)
        {
            var depth = string.IsNullOrEmpty(arg) ? 2 : int.Parse(arg);
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != Level3Builder.ScenePath)
                scene = EditorSceneManager.OpenScene(Level3Builder.ScenePath, OpenSceneMode.Single);
            var sb = new StringBuilder();
            foreach (var root in scene.GetRootGameObjects()) Write(sb, root.transform, 0, depth);
            System.IO.File.WriteAllText("Logs/level3_dump.txt", sb.ToString());
            return "Logs/level3_dump.txt";
        }

        /// <summary>Estado en juego del puente, la placa, el seguro, los bloques frágiles y los jugadores.</summary>
        public static string Forest()
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var sb = new StringBuilder();
            foreach (var b in Object.FindObjectsByType<LastDawn.Environment.ForestSlidingBridge>(FindObjectsSortMode.None))
                sb.AppendLine($"puente={b.Current} x={b.transform.position.x:F2} (recogido {b.RetractedX:F2}, desplegado {b.ExtendedX:F2}) bloqueado={b.IsLatched}");
            foreach (var p in Object.FindObjectsByType<LastDawn.Environment.ForestPressurePlate>(FindObjectsSortMode.None))
                sb.AppendLine($"placa pulsada={p.IsPressed} por={(p.Occupant != null ? p.Occupant.name : "-")}");
            var blocks = Object.FindObjectsByType<LastDawn.Hazards.ForestFragileBlock>(FindObjectsSortMode.None);
            sb.AppendLine("bloques: " + string.Join(" ", blocks.GroupBy(b => b.Current).Select(g => $"{g.Key}={g.Count()}")));
            foreach (var m in Object.FindObjectsByType<LastDawn.Player.PlayerMotor>(FindObjectsSortMode.None).OrderBy(m => m.name))
            {
                var h = m.GetComponent<LastDawn.Combat.Health>();
                sb.AppendLine($"{m.name}: ({m.transform.position.x:F2},{m.transform.position.y:F2}) suelo={m.IsGrounded} muerto={(h != null && h.IsDead)}");
            }
            return sb.ToString();
        }

        /// <summary>Enemigos del bosque en juego: posición, velocidad, objetivo, ataque y vida de los jugadores.</summary>
        public static string Enemies()
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var sb = new StringBuilder();
            var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            var target = typeof(LastDawn.Enemies.ForestEnemy).GetField("_target", flags);
            var attacking = typeof(LastDawn.Enemies.ForestEnemy).GetField("_attacking", flags);
            foreach (var e in Object.FindObjectsByType<LastDawn.Enemies.ForestEnemy>(FindObjectsSortMode.None).OrderBy(e => e.transform.position.x))
            {
                var body = e.GetComponent<Rigidbody2D>();
                var col = e.GetComponent<Collider2D>();
                var t = target.GetValue(e) as Component;
                sb.AppendLine($"{e.name}: pos=({body.position.x:F2},{body.position.y:F2}) v=({body.linearVelocity.x:F1},{body.linearVelocity.y:F1}) " +
                    $"pies={col.bounds.min.y:F2} obj={(t != null ? t.name : "-")} atacando={attacking.GetValue(e)} vida={e.GetComponent<LastDawn.Combat.Health>().Current:F0}");
            }
            foreach (var m in Object.FindObjectsByType<LastDawn.Player.PlayerMotor>(FindObjectsSortMode.None).OrderBy(m => m.name))
                sb.AppendLine($"{m.name}: ({m.transform.position.x:F2},{m.transform.position.y:F2}) vida={m.GetComponent<LastDawn.Combat.Health>().Current:F0}");
            return sb.ToString();
        }

        // ---------------------------------------------------------------- piloto con tiempos de juego

        struct Step { public float t; public string player, action; }
        static readonly System.Collections.Generic.List<Step> Steps = new System.Collections.Generic.List<Step>();
        static float _start, _duration, _nextLog;
        static StringBuilder _log;

        /// <summary>
        /// Ejecuta una secuencia con tiempos de juego (s desde ahora) y registra cada 0,1 s posiciones y estados en
        /// Logs/level3_pilot.txt. Arg: "duración|t:Jugador:acción|..." con acción = número (mover), jump, interact, tp=x;y.
        /// </summary>
        public static string Pilot(string arg)
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var parts = arg.Split('|');
            _duration = float.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
            Steps.Clear();
            foreach (var p in parts.Skip(1))
            {
                var f = p.Split(':');
                Steps.Add(new Step { t = float.Parse(f[0], System.Globalization.CultureInfo.InvariantCulture), player = f[1], action = f[2] });
            }
            _start = Time.time;
            _nextLog = 0f;
            _log = new StringBuilder();
            UnityEditor.EditorApplication.update -= Tick;
            UnityEditor.EditorApplication.update += Tick;
            return $"piloto: {Steps.Count} pasos, {_duration} s";
        }

        static void Tick()
        {
            if (!Application.isPlaying) { UnityEditor.EditorApplication.update -= Tick; return; }
            var t = Time.time - _start;
            for (var i = Steps.Count - 1; i >= 0; i--)
            {
                if (Steps[i].t > t) continue;
                var s = Steps[i];
                if (s.action.StartsWith("jx="))
                {
                    // Salto condicionado: cuando el jugador llega a esa x (saltos en el borde de cada plataforma).
                    var motor = Object.FindObjectsByType<LastDawn.Player.PlayerMotor>(FindObjectsSortMode.None)
                        .FirstOrDefault(m => m.name.StartsWith(s.player));
                    var x = float.Parse(s.action.Substring(3), System.Globalization.CultureInfo.InvariantCulture);
                    if (motor == null || motor.transform.position.x < x) continue;
                    Steps.RemoveAt(i);
                    Probe.Drive($"{s.player},jump");
                    _log.AppendLine($"[{t:F2}] {s.player} salta en x={motor.transform.position.x:F2}");
                    continue;
                }
                Steps.RemoveAt(i);
                if (s.action.StartsWith("tp="))
                {
                    var xy = s.action.Substring(3).Split(';');
                    Probe.Teleport($"{s.player},{xy[0]},{xy[1]}");
                }
                else Probe.Drive($"{s.player},{s.action}");
                _log.AppendLine($"[{t:F2}] {s.player} {s.action}");
            }
            if (t >= _nextLog)
            {
                _nextLog = t + 0.1f;
                _log.Append($"{t:F2} ");
                foreach (var m in Object.FindObjectsByType<LastDawn.Player.PlayerMotor>(FindObjectsSortMode.None).OrderBy(m => m.name))
                    _log.Append($"{m.name[0]}=({m.transform.position.x:F2},{m.transform.position.y:F2}{(m.IsGrounded ? ",g" : "")}) ");
                var blocks = Object.FindObjectsByType<LastDawn.Hazards.ForestFragileBlock>(FindObjectsSortMode.None);
                var active = blocks.Where(b => b.Current != LastDawn.Hazards.ForestFragileBlock.State.Intact)
                    .Select(b => $"{b.name.Replace("Bloque_Fragil_", "B")}:{b.Current}");
                _log.AppendLine(string.Join(" ", active));
            }
            if (t >= _duration)
            {
                UnityEditor.EditorApplication.update -= Tick;
                System.IO.File.WriteAllText("Logs/level3_pilot.txt", _log.ToString());
            }
        }

        static void Write(StringBuilder sb, Transform t, int level, int max)
        {
            var p = t.position;
            var comps = string.Join(",", t.GetComponents<Component>().Where(c => c != null && !(c is Transform))
                .Select(c => c.GetType().Name));
            var col = t.GetComponent<Collider2D>();
            var b = col != null ? $" col=[{col.bounds.min.x:F1},{col.bounds.min.y:F1}..{col.bounds.max.x:F1},{col.bounds.max.y:F1}]" : "";
            var sr = t.GetComponent<SpriteRenderer>();
            var s = sr != null && sr.sprite != null ? $" spr={sr.sprite.name}/{sr.sortingLayerName}:{sr.sortingOrder}" : "";
            sb.AppendLine($"{new string(' ', level * 2)}{t.name} ({p.x:F1},{p.y:F1}) n={t.childCount} [{comps}]{b}{s}");
            if (level < max) foreach (Transform c in t) Write(sb, c, level + 1, max);
        }
    }
}
