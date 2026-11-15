using System.Linq;
using System.Text;
using LastDawn.Cinematics;
using LastDawn.Core;
using LastDawn.EditorTools.Builders;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Timeline;

namespace LastDawn.EditorTools
{
    /// <summary>
    /// Partida continua: Menú principal → Nivel 1 → (final del Nivel 1) → Nivel 2 → (derrota de Alfa) → Menú.
    /// Cada nivel es una escena independiente con sus propios sistemas (no hay objetos persistentes entre escenas: así no
    /// se duplican cámaras, entradas ni gestores). El paso de un nivel al siguiente lo hace el último marcador de la
    /// cinemática final del Nivel 1 («LoadScene:Nivel2_Ciudad») tras un fundido a negro; el Nivel 2 empieza en negro con
    /// la llegada del ascensor y funde a la imagen.
    /// </summary>
    public static class GameFlowSetup
    {
        /// <summary>
        /// Conecta el final del Nivel 1 con el Nivel 2 en la cinemática ya construida (sin reconstruir el nivel) y deja
        /// las escenas del build en el orden de la partida. Se puede repetir sin efectos.
        /// </summary>
        [MenuItem("Last Dawn/Partida/Conectar Nivel 1 con Nivel 2")]
        public static string ConnectLevels()
        {
            var log = new StringBuilder();
            var timeline = AssetDatabase.LoadAssetAtPath<TimelineAsset>(CinematicBuilder.EndingPath);
            if (timeline == null) return "Falta " + CinematicBuilder.EndingPath + ": construye el Nivel 1 primero";
            var markers = timeline.markerTrack != null ? timeline.markerTrack.GetMarkers().OfType<CinematicEventMarker>().ToList() : null;
            if (markers == null || markers.Count == 0) return "La cinemática final no tiene marcadores";

            if (markers.Any(m => m.EventName == CinematicBuilder.NextLevelEvent))
            {
                log.AppendLine("El final del Nivel 1 ya carga el Nivel 2");
            }
            else
            {
                var back = markers.FirstOrDefault(m => m.EventName == "ReturnToMenu");
                if (back != null)
                {
                    back.Set(CinematicBuilder.NextLevelEvent, 0f);
                    back.time = CinematicBuilder.EndingDuration - 0.4;
                }
                else
                {
                    timeline.markerTrack.CreateMarker<CinematicEventMarker>(CinematicBuilder.EndingDuration - 0.4).Set(CinematicBuilder.NextLevelEvent, 0f);
                }
                log.AppendLine("Final del Nivel 1: «ReturnToMenu» → «" + CinematicBuilder.NextLevelEvent + "»");
            }
            if (!markers.Any(m => m.EventName == "FadeToBlack" && m.time > CinematicBuilder.EndingDuration - 3.0))
            {
                timeline.markerTrack.CreateMarker<CinematicEventMarker>(CinematicBuilder.EndingDuration - 1.7).Set("FadeToBlack", 1.2f);
                log.AppendLine("Añadido el fundido a negro antes de cargar el Nivel 2");
            }
            EditorUtility.SetDirty(timeline);
            AssetDatabase.SaveAssets();

            MenuBuilder.RegisterScenes();
            var scenes = EditorBuildSettings.scenes.Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path)).ToArray();
            log.AppendLine("Escenas del build: " + string.Join(" → ", scenes));
            return log.ToString();
        }

        /// <summary>Comprueba el flujo completo sin cambiar nada (para el puente y los tests).</summary>
        public static string Check()
        {
            var sb = new StringBuilder();
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path)).ToArray();
            sb.AppendLine("Build: " + string.Join(" → ", scenes));
            sb.AppendLine(scenes.Length >= 3 && scenes[0] == SceneNames.MainMenu && scenes[1] == SceneNames.Level1 && scenes[2] == SceneNames.Level2
                ? "Orden correcto" : "ORDEN INCORRECTO");
            var timeline = AssetDatabase.LoadAssetAtPath<TimelineAsset>(CinematicBuilder.EndingPath);
            var events = timeline.markerTrack.GetMarkers().OfType<CinematicEventMarker>().OrderBy(m => m.time).Select(m => $"{m.time:F1}:{m.EventName}");
            sb.AppendLine("Final del Nivel 1: " + string.Join(", ", events));
            return sb.ToString();
        }

        /// <summary>Abre el menú principal y entra en Play: la partida empieza como en el ejecutable.</summary>
        [MenuItem("Last Dawn/Partida/Jugar desde el menú principal")]
        public static void PlayFromStart()
        {
            if (EditorApplication.isPlaying) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(MenuBuilder.MainMenuScenePath, OpenSceneMode.Single);
            EditorApplication.isPlaying = true;
        }
    }
}
