using System.Globalization;
using System.Linq;
using System.Text;
using LastDawn.CameraSystem;
using LastDawn.Input;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.EditorTools
{
    /// <summary>Utilidades de inspección y control para pruebas en Play Mode a través del puente.</summary>
    public static class Probe
    {
        /// <summary>Estado de jugadores y cámara.</summary>
        public static string State()
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var sb = new StringBuilder();
            sb.AppendLine($"t={Time.time:F2} playing={Application.isPlaying}");
            foreach (var m in Object.FindObjectsByType<PlayerMotor>(FindObjectsSortMode.None).OrderBy(m => m.name))
            {
                var p = m.transform.position;
                sb.AppendLine($"{m.name}: pos=({p.x:F2},{p.y:F2}) vel=({m.Velocity.x:F2},{m.Velocity.y:F2}) grounded={m.IsGrounded} facing={m.Facing}");
                foreach (var c in m.GetComponents<Component>())
                    if (c is IHealthReport h) sb.AppendLine("   " + h.Report());
            }
            var limiter = Object.FindFirstObjectByType<CoopSeparationLimiter>();
            if (limiter != null) sb.AppendLine($"separation={limiter.CurrentSeparation:F2}");
            var cam = Camera.main;
            if (cam != null) sb.AppendLine($"camera=({cam.transform.position.x:F2},{cam.transform.position.y:F2}) ortho={cam.orthographicSize:F3}");
            return sb.ToString();
        }

        /// <summary>Sustituye la entrada de un jugador por entrada simulada. Arg: "Alex,1" (mover), "Eva,jump", "Alex,attack", "Eva,hold", "Eva,release", "Alex,crouch"/"stand", "Alex,firehold"/"firerelease".</summary>
        public static string Drive(string arg)
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var parts = arg.Split(',');
            var motor = Object.FindObjectsByType<PlayerMotor>(FindObjectsSortMode.None).FirstOrDefault(m => m.name.StartsWith(parts[0]));
            if (motor == null) return "no player " + parts[0];
            var scripted = motor.GetComponent<ScriptedPlayerInput>();
            if (scripted == null)
            {
                scripted = motor.gameObject.AddComponent<ScriptedPlayerInput>();
                motor.SetInputSource(scripted);
                foreach (var c in motor.GetComponents<MonoBehaviour>())
                    if (c is IInputSourceUser u) u.SetInputSource(scripted);
            }
            switch (parts[1])
            {
                case "jump": scripted.PressJump(); break;
                case "attack": scripted.PressAttack(); break;
                case "interact": scripted.PressInteract(); break;
                case "hold": scripted.interactHeld = true; break;
                case "release": scripted.interactHeld = false; break;
                case "crouch": scripted.crouchHeld = true; break;
                case "stand": scripted.crouchHeld = false; break;
                case "firehold": scripted.attackHeld = true; break;
                case "firerelease": scripted.attackHeld = false; break;
                default: scripted.move = float.Parse(parts[1], CultureInfo.InvariantCulture); break;
            }
            return State();
        }

        static readonly System.Collections.Generic.Dictionary<string, float> PeakY = new System.Collections.Generic.Dictionary<string, float>();

        /// <summary>Empieza a registrar la altura máxima de cada jugador (muestreo en cada tick del editor).</summary>
        public static string TrackStart()
        {
            PeakY.Clear();
            UnityEditor.EditorApplication.update -= Sample;
            UnityEditor.EditorApplication.update += Sample;
            return "tracking";
        }

        /// <summary>Devuelve la altura máxima registrada y deja de registrar.</summary>
        public static string TrackReport()
        {
            UnityEditor.EditorApplication.update -= Sample;
            return string.Join("\n", PeakY.Select(kv => $"{kv.Key}: peakY={kv.Value:F2}"));
        }

        static void Sample()
        {
            if (!Application.isPlaying) return;
            foreach (var m in Object.FindObjectsByType<PlayerMotor>(FindObjectsSortMode.None))
            {
                var y = m.Body.position.y;
                PeakY[m.name] = PeakY.TryGetValue(m.name, out var p) ? Mathf.Max(p, y) : y;
            }
        }

        /// <summary>Teletransporta a los dos jugadores juntos (Alex en x, Eva en x+1.5). Arg: "96.5" o "96.5,2".</summary>
        public static string TeleportBoth(string arg)
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var parts = arg.Split(',');
            var x = float.Parse(parts[0], CultureInfo.InvariantCulture);
            var y = parts.Length > 1 ? float.Parse(parts[1], CultureInfo.InvariantCulture) : 0.05f;
            foreach (var m in Object.FindObjectsByType<PlayerMotor>(FindObjectsSortMode.None))
            {
                var pos = new Vector2(m.name.StartsWith("Alex") ? x : x + 1.5f, y);
                m.SetHorizontalLimits(float.NegativeInfinity, float.PositiveInfinity);
                m.Body.position = pos;
                m.transform.position = pos;
            }
            return State();
        }

        /// <summary>Estado del colisionador compuesto del suelo (Tilemap).</summary>
        public static string Ground()
        {
            var sb = new StringBuilder();
            foreach (var c in Object.FindObjectsByType<CompositeCollider2D>(FindObjectsSortMode.None))
                sb.AppendLine($"{c.name} paths={c.pathCount} points={c.pointCount} shapes={c.shapeCount} bounds={c.bounds} enabled={c.enabled} layer={c.gameObject.layer}");
            foreach (var t in Object.FindObjectsByType<UnityEngine.Tilemaps.TilemapCollider2D>(FindObjectsSortMode.None))
                sb.AppendLine($"tilemapCollider {t.name} op={t.compositeOperation} shapes={t.shapeCount}");
            return sb.ToString();
        }

        public static string GroundDebug()
        {
            var t = Object.FindFirstObjectByType<UnityEngine.Tilemaps.TilemapCollider2D>();
            var map = t.GetComponent<UnityEngine.Tilemaps.Tilemap>();
            var cell = new Vector3Int(10, -1, 0);
            var data = new UnityEngine.Tilemaps.TileData();
            var tile = map.GetTile(cell);
            tile.GetTileData(cell, map, ref data);
            var sb = new StringBuilder($"tile={tile?.name} colliderType={map.GetColliderType(cell)} dataCollider={data.colliderType} sprite={map.GetSprite(cell)} ");
            t.compositeOperation = Collider2D.CompositeOperation.None;
            t.ProcessTilemapChanges();
            Physics2D.SyncTransforms();
            sb.Append($"sinComposite shapes={t.shapeCount} ");
            t.compositeOperation = Collider2D.CompositeOperation.Merge;
            t.ProcessTilemapChanges();
            var comp = t.GetComponent<CompositeCollider2D>();
            comp.GenerateGeometry();
            sb.Append($"conComposite paths={comp.pathCount} shapes={comp.shapeCount} type={comp.geometryType} gen={comp.generationType}");
            return sb.ToString();
        }

        /// <summary>Lista los enemigos activos con su estado.</summary>
        public static string Enemies()
        {
            var sb = new StringBuilder();
            foreach (var e in Object.FindObjectsByType<LastDawn.Enemies.EnemyBrain>(FindObjectsSortMode.None).OrderBy(e => e.transform.position.x))
                sb.AppendLine($"{e.name} x={e.transform.position.x:F2} state={e.State} hp={e.Health.Current:F0}");
            return sb.Length == 0 ? "sin enemigos activos" : sb.ToString();
        }

        /// <summary>Teletransporta a un jugador (solo para pruebas). Arg: "Alex,12.5,0".</summary>
        public static string Teleport(string arg)
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var parts = arg.Split(',');
            var motor = Object.FindObjectsByType<PlayerMotor>(FindObjectsSortMode.None).FirstOrDefault(m => m.name.StartsWith(parts[0]));
            if (motor == null) return "no player " + parts[0];
            var pos = new Vector2(float.Parse(parts[1], CultureInfo.InvariantCulture), float.Parse(parts[2], CultureInfo.InvariantCulture));
            motor.Body.position = pos;
            motor.transform.position = pos;
            return State();
        }

        /// <summary>Termina al instante las cinemáticas en curso (pruebas desde el puente).</summary>
        public static string SkipCinematics()
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var n = 0;
            foreach (var c in Object.FindObjectsByType<LastDawn.Cinematics.CinematicEvents>(FindObjectsSortMode.None))
                if (c.IsPlaying) { c.FinishImmediatelyForTests(); n++; }
            // Nivel 2: llegada a la superficie y secuencias de cámara.
            foreach (var a in Object.FindObjectsByType<LastDawn.Cinematics.SurfaceArrival>(FindObjectsSortMode.None))
                if (!a.Done) { a.FinishImmediatelyForTests(); n++; }
            foreach (var s in Object.FindObjectsByType<LastDawn.Cinematics.CameraSequence>(FindObjectsSortMode.None))
                if (s.IsPlaying) { s.FinishImmediatelyForTests(); n++; }
            return $"cinemáticas terminadas: {n}";
        }

        /// <summary>Estado del Nivel 2: Alfa, mecanismos, derrumbes y encuentros activos.</summary>
        public static string City()
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var sb = new StringBuilder();
            foreach (var a in Object.FindObjectsByType<LastDawn.Enemies.AlphaBoss>(FindObjectsSortMode.None))
                sb.AppendLine($"Alfa: {a.State} anim={a.CurrentAnimation} transformado={a.Transformed} vida={a.Health.Current:F0}/{a.Health.Max:F0} x={a.transform.position.x:F2}");
            foreach (var m in Object.FindObjectsByType<LastDawn.Interaction.CoopDriveMechanism>(FindObjectsSortMode.None))
                sb.AppendLine($"{m.name}: progreso={m.Normalized:F2} completo={m.IsComplete} empujando={m.BothHolding}");
            foreach (var b in Object.FindObjectsByType<LastDawn.Interaction.BeamGate>(FindObjectsSortMode.None))
                sb.AppendLine($"{b.name}: {b.State} lift={b.Lift:F2} sujeta={b.Held}");
            foreach (var b in Object.FindObjectsByType<LastDawn.Enemies.BatBrain>(FindObjectsSortMode.None))
                sb.AppendLine($"{b.name}: {b.State} pos=({b.transform.position.x:F1},{b.transform.position.y:F1}) vida={b.Health.Current:F0}");
            foreach (var g in Object.FindObjectsByType<LastDawn.Enemies.EnemyGroup>(FindObjectsSortMode.None))
                if (g.Activated) sb.AppendLine($"{g.name}: activo, despejado={g.Cleared}");
            foreach (var ch in Object.FindObjectsByType<LastDawn.Hazards.CollapseChase>(FindObjectsSortMode.None))
                sb.AppendLine($"{ch.name}: empezado={ch.Started} caidos={ch.FallenSegments} terminado={ch.Finished}");
            sb.Append(State());
            return sb.ToString();
        }

        /// <summary>Estado del puzle del contrapeso (sección 6) y del ascensor.</summary>
        public static string Puzzle()
        {
            if (!Application.isPlaying) return "NOT PLAYING";
            var sb = new StringBuilder();
            var p = Object.FindFirstObjectByType<LastDawn.Interaction.CounterweightPuzzle>();
            if (p != null)
                sb.AppendLine($"puzle={p.State} t={p.StateTime:F2} placa={p.PlateHeld} alineacion={p.Alignment:F2} palanca={p.LeverProgress:F2} " +
                              $"puerta={p.DoorOpenness:F2} escape={p.EscapeRemaining:F1} lineaEscape={p.EscapeLineX:F2}");
            var cabin = Object.FindFirstObjectByType<LastDawn.Environment.ElevatorCabin>();
            if (cabin != null) sb.AppendLine($"ascensor={cabin.State} y={cabin.transform.position.y:F2}");
            sb.Append(State());
            return sb.ToString();
        }
    }
}
