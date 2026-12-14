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

        /// <summary>Estado del jefe: estado de IA, estado del Animator, vida, posición, orientación y jugadores.</summary>
        public static string Boss()
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var sb = new StringBuilder();
            var boss = Object.FindObjectsByType<LastDawn.Enemies.WormFatherBoss>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
            var enc = Object.FindFirstObjectByType<LastDawn.Cinematics.WormFatherEncounter>();
            if (boss == null) return "sin jefe";
            var anim = boss.GetComponentInChildren<Animator>(true);
            var animState = "-";
            if (anim == null) animState = "sin animator"; else if (anim.runtimeAnimatorController == null) animState = "sin controller"; else if (anim.isActiveAndEnabled)
            {
                var info = anim.GetCurrentAnimatorStateInfo(0);
                var clips = anim.GetCurrentAnimatorClipInfo(0);
                animState = $"{(clips.Length > 0 ? clips[0].clip.name : "?")} {info.normalizedTime:F2}";
            }
            var bar = Resources.FindObjectsOfTypeAll<LastDawn.UI.BossHealthBar>().Select(b => b.gameObject).FirstOrDefault(g => g.scene.IsValid());
            sb.AppendLine($"jefe activo={boss.gameObject.activeInHierarchy} estado={boss.State} anim={animState} vida={boss.Health.Current:F0}/{boss.Health.Max:F0} " +
                $"pos=({boss.transform.position.x:F2},{boss.transform.position.y:F2}) mira={boss.Facing} vulnerable={boss.IsVulnerable} " +
                $"combate={(enc != null && enc.Started)} fin={(enc != null && enc.Finished)} barra={(bar != null && bar.activeInHierarchy)}");
            foreach (var m in Object.FindObjectsByType<LastDawn.Player.PlayerMotor>(FindObjectsSortMode.None).OrderBy(m => m.name))
                sb.AppendLine($"{m.name}: ({m.transform.position.x:F2},{m.transform.position.y:F2}) vida={m.GetComponent<LastDawn.Combat.Health>().Current:F0}");
            return sb.ToString();
        }

        /// <summary>Pausa y abre Opciones desde la pausa (pruebas del menú). Devuelve el tamaño del lienzo de opciones.</summary>
        public static string PauseOptions(string page)
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var menus = Object.FindFirstObjectByType<LastDawn.UI.GameMenus>();
            if (menus == null) return "sin GameMenus";
            if (!menus.IsPaused) menus.TogglePause();
            menus.OpenOptions();
            if (page == "keys" || page == "controls")
            {
                var view = Object.FindObjectsByType<LastDawn.UI.MainMenu>(FindObjectsSortMode.None).FirstOrDefault();
                var method = page == "keys" ? "OpenConfigure" : "ShowControls";
                view?.GetType().GetMethod(method, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic)?.Invoke(view, null);
            }
            var root = GameObject.Find("PauseReferenceOptions");
            return root == null ? "sin lienzo" : $"lienzo de opciones = {((RectTransform)root.transform).rect.size}";
        }

        /// <summary>Captura la vista de juego con la interfaz (ScreenCapture) en ClaudeBridge/nombre.png.</summary>
        public static string Capture(string name)
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            ScreenCapture.CaptureScreenshot($"ClaudeBridge/{name}.png");
            return "captura pedida";
        }

        /// <summary>Solo pruebas: golpe de jugador sobre el jefe. Arg: "daño,cabeza" (cabeza = 1 para el punto débil).</summary>
        public static string BossHit(string arg)
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var parts = arg.Split(',');
            var amount = float.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
            var weak = parts.Length > 1 && parts[1] == "1";
            var hitbox = Object.FindObjectsByType<LastDawn.Enemies.BossHitbox>(FindObjectsSortMode.None).FirstOrDefault(h => h.IsWeakPoint == weak);
            if (hitbox == null) return "sin hitbox";
            var before = Object.FindFirstObjectByType<LastDawn.Enemies.WormFatherBoss>().Health.Current;
            var ok = hitbox.TakeDamage(new LastDawn.Combat.DamageInfo(amount, LastDawn.Combat.Team.Players, new Vector2(Random.value * 100f, 0f)));
            var after = Object.FindFirstObjectByType<LastDawn.Enemies.WormFatherBoss>().Health.Current;
            return $"aplicado={ok} vida {before:F0} -> {after:F0}";
        }

        /// <summary>Registra en Logs/level3_boss.txt el estado del jefe cada 0,1 s durante los segundos indicados.</summary>
        public static string BossTrace(string seconds)
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            _traceEnd = Time.time + float.Parse(seconds, System.Globalization.CultureInfo.InvariantCulture);
            _traceNext = 0f;
            _trace = new StringBuilder();
            var boss = Object.FindObjectsByType<LastDawn.Enemies.WormFatherBoss>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault();
            if (boss != null)
            {
                boss.Health.Damaged -= LogHit;
                boss.Health.Damaged += LogHit;
            }
            UnityEditor.EditorApplication.update -= TraceTick;
            UnityEditor.EditorApplication.update += TraceTick;
            return "traza iniciada";
        }

        static float _traceEnd, _traceNext;

        static void LogHit(LastDawn.Combat.DamageInfo info) =>
            _trace?.AppendLine($"  GOLPE {Time.time:F2} daño={info.Amount:F1} desde=({info.SourcePosition.x:F1},{info.SourcePosition.y:F1}) frame={Time.frameCount}");
        static StringBuilder _trace;

        static void TraceTick()
        {
            if (!Application.isPlaying) { UnityEditor.EditorApplication.update -= TraceTick; return; }
            if (Time.time >= _traceNext)
            {
                _traceNext = Time.time + 0.1f;
                _trace.Append($"{Time.time:F1} ").Append(Boss().Replace("\r", "").Replace("\n", " | ")).AppendLine();
            }
            if (Time.time >= _traceEnd)
            {
                UnityEditor.EditorApplication.update -= TraceTick;
                System.IO.File.WriteAllText("Logs/level3_boss.txt", _trace.ToString());
            }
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
