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

        /// <summary>Sustituye la entrada de un jugador por entrada simulada. Arg: "Alex,1" (mover), "Eva,jump", "Alex,attack", "Eva,hold", "Eva,release".</summary>
        public static string Drive(string arg)
        {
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

        /// <summary>Teletransporta a un jugador (solo para pruebas). Arg: "Alex,12.5,0".</summary>
        public static string Teleport(string arg)
        {
            var parts = arg.Split(',');
            var motor = Object.FindObjectsByType<PlayerMotor>(FindObjectsSortMode.None).FirstOrDefault(m => m.name.StartsWith(parts[0]));
            if (motor == null) return "no player " + parts[0];
            var pos = new Vector2(float.Parse(parts[1], CultureInfo.InvariantCulture), float.Parse(parts[2], CultureInfo.InvariantCulture));
            motor.Body.position = pos;
            motor.transform.position = pos;
            return State();
        }
    }
}
