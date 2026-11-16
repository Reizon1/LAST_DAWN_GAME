using LastDawn.Cinematics;
using LastDawn.Core;
using LastDawn.Environment;
using LastDawn.Interaction;
using LastDawn.UI;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;
using UnityEngine.UI;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>
    /// Cinemáticas con Timeline + Cinemachine: despertar (sección 1) y apertura de la puerta, revelación de la
    /// ciudad destruida y título del capítulo 2 (sección 6). Los eventos usan <see cref="CinematicEventMarker"/>.
    /// </summary>
    public static class CinematicBuilder
    {
        public const string Folder = "Assets/Timelines";
        public const string IntroPath = Folder + "/Cinematica_Despertar.playable";
        public const string EndingPath = Folder + "/Cinematica_Salida.playable";
        /// <summary>Tiempos del final del Nivel 1: guardado, fundido y carga del Nivel 2 (tras salir por la puerta).</summary>
        public const double CompleteAt = 4.8, FadeAt = 5.0, LoadAt = 6.1;
        public const float FadeDuration = 1f;

        /// <summary>Último marcador del final del Nivel 1: carga el Nivel 2.</summary>
        public const string NextLevelEvent = "LoadScene:" + LastDawn.Core.SceneNames.Level2;
        public const float IntroDuration = 12.5f;
        public const float EndingDuration = 21.5f;

        public class UIRefs
        {
            public ScreenFader Fader;
            public ChapterTitle Title;
            public GameObject Hud;
        }

        public static UIRefs BuildUI(Transform canvas)
        {
            var title = UIBuilder.Label(UIBuilder.Rect(canvas, "TituloCapitulo", new Vector2(0, 0.35f), new Vector2(1, 0.65f), Vector2.zero, Vector2.zero),
                "Texto", ChapterTitle.Text, 22, TextAnchor.MiddleCenter, new Color(0.92f, 0.9f, 0.85f));
            var titleComp = canvas.gameObject.AddComponent<ChapterTitle>();
            titleComp.Configure(title);

            var overlay = UIBuilder.Panel(canvas, "Fundido", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, Color.black);
            overlay.raycastTarget = false;
            var fader = canvas.gameObject.AddComponent<ScreenFader>();
            fader.Configure(overlay);
            return new UIRefs { Fader = fader, Title = titleComp, Hud = canvas.Find("HUD")?.gameObject };
        }

        static TimelineAsset NewTimeline(string path)
        {
            ProjectSetup.EnsureFolder(Folder);
            AssetDatabase.DeleteAsset(path);
            var t = ScriptableObject.CreateInstance<TimelineAsset>();
            AssetDatabase.CreateAsset(t, path);
            t.CreateMarkerTrack();
            return t;
        }

        static void Marker(TimelineAsset t, double time, string name, float value = 0f)
        {
            var m = t.markerTrack.CreateMarker<CinematicEventMarker>(time);
            m.Set(name, value);
        }

        static void Shot(PlayableDirector director, CinemachineTrack track, CinemachineCamera cam, double start, double duration)
        {
            var clip = track.CreateClip<CinemachineShot>();
            clip.start = start;
            clip.duration = duration;
            clip.displayName = cam.name;
            var shot = (CinemachineShot)clip.asset;
            shot.VirtualCamera.exposedName = GUID.Generate().ToString();
            director.SetReferenceValue(shot.VirtualCamera.exposedName, cam);
        }

        static PlayableDirector Director(Transform parent, string name, TimelineAsset timeline, bool playOnAwake, out CinematicEvents events)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var d = go.AddComponent<PlayableDirector>();
            d.playableAsset = timeline;
            d.playOnAwake = playOnAwake;
            d.extrapolationMode = DirectorWrapMode.None;
            d.timeUpdateMode = DirectorUpdateMode.GameTime;
            events = go.AddComponent<CinematicEvents>();
            return d;
        }

        /// <summary>Cinemática inicial del despertar (se reproduce al cargar el nivel).</summary>
        public static PlayableDirector BuildIntro(Transform systems, CinemachineBrain brain, UIRefs ui, SpriteRenderer capsuleAlex, SpriteRenderer capsuleEva)
        {
            var t = NewTimeline(IntroPath);
            var cam = CoopBuilder.FixedCamera(systems, "CM_Intro_Sala", new Vector3(9.5f, 3.625f, 0f));
            var d = Director(systems, "Cinematica_Despertar", t, true, out var events);
            events.ConfigureCommon(ui.Fader, ui.Hud);
            events.ConfigureIntro(capsuleAlex, capsuleEva);

            var track = t.CreateTrack<CinemachineTrack>(null, "Cámara");
            d.SetGenericBinding(track, brain);
            Shot(d, track, cam, 0, IntroDuration);

            Marker(t, 0.01, "Black");
            Marker(t, 0.01, "HidePlayers");
            Marker(t, 0.01, "HideHud");
            Marker(t, 0.05, "Loop:alarm"); // alarmas e interferencias
            Marker(t, 0.06, "Music:music_bunker");
            Marker(t, 1.0, "FadeFromBlack", 3f);
            Marker(t, 3.0, "TerminalInfo", 4f);
            Marker(t, 3.0, "Sfx:terminal_text");
            Marker(t, 6.0, "OpenCapsuleAlex");
            Marker(t, 6.0, "Sfx:capsule_open");
            Marker(t, 8.5, "OpenCapsuleEva");
            Marker(t, 8.5, "Sfx:capsule_open");
            Marker(t, 11.0, "StopLoop:alarm");
            Marker(t, 12.0, "ShowHud");
            EditorUtility.SetDirty(t);
            return d;
        }

        /// <summary>Apertura de la puerta, revelación del exterior, título y guardado.</summary>
        public static PlayableDirector BuildEnding(Transform systems, CinemachineBrain brain, UIRefs ui, BlastDoor door, Light2D exteriorLight,
            Vector2 alexExit, Vector2 evaExit, LevelCompletion completion, float doorX, float floorY)
        {
            var t = NewTimeline(EndingPath);
            var camY = floorY - 1.5f + LevelBuilder.OrthoSize;
            var mech = CoopBuilder.FixedCamera(systems, "CM_Final_Mecanismo", new Vector3(doorX - 3f, camY, 0f));
            var silhouettes = CoopBuilder.FixedCamera(systems, "CM_Final_Siluetas", new Vector3(doorX - 1f, camY, 0f));
            var exterior = CoopBuilder.FixedCamera(systems, "CM_Final_Exterior", new Vector3(doorX + 12f, camY + 0.5f, 0f));
            var panorama = CoopBuilder.FixedCamera(systems, "CM_Final_Panoramica", new Vector3(doorX + 34f, camY + 2f, 0f));

            var d = Director(systems, "Cinematica_Salida", t, false, out var events);
            events.ConfigureCommon(ui.Fader, ui.Hud);
            events.ConfigureEnding(door, exteriorLight, alexExit, evaExit, ui.Title, completion);

            var track = t.CreateTrack<CinemachineTrack>(null, "Cámara");
            d.SetGenericBinding(track, brain);
            Shot(d, track, mech, 0, 3.5);
            Shot(d, track, silhouettes, 3.5, 4.5);
            Shot(d, track, exterior, 6.5, 6.5);       // fundido desde las siluetas (6,5–8)
            Shot(d, track, panorama, 9, EndingDuration - 9); // alejamiento lento hacia la panorámica (9–13)

            Marker(t, 0.0, "HideHud");
            Marker(t, 0.1, "Sfx:rumble");
            Marker(t, 0.5, "OpenFinalDoor");
            Marker(t, 2.0, "ExteriorLight", 4f);
            Marker(t, 3.5, "PlayersAtExit");
            Marker(t, 3.5, "Silhouettes");
            // Partida continua: los dos cruzan la puerta y la partida sigue en el Nivel 2, que empieza en esa misma puerta
            // con la ciudad destruida (la revelación y el título «CAPÍTULO 2» se ven allí).
            Marker(t, CompleteAt, "CompleteLevel");
            Marker(t, FadeAt, "FadeToBlack", FadeDuration);
            Marker(t, LoadAt, NextLevelEvent);
            EditorUtility.SetDirty(t);
            return d;
        }

        public static Light2D ExteriorLight(Transform parent, Vector3 position)
        {
            var go = new GameObject("LuzExterior");
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            var l = go.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.color = new Color(0.85f, 0.88f, 0.95f);
            l.intensity = 0f;
            l.pointLightOuterRadius = 30f;
            l.pointLightInnerRadius = 8f;
            l.enabled = false;
            return l;
        }

        /// <summary>Ciudad destruida con marcadores visuales (sin arte definitivo).</summary>
        public static void BuildCity(Transform parent, float x0, float x1, float groundY)
        {
            var city = Blockout.Group(parent, "CiudadDestruida_Marcador");
            var sky = Blockout.Visual(city, "CieloGrisNublado", x0, groundY - 1f, x1 - x0 + 20f, 16f, new Color32(118, 122, 128, 255), "BackgroundFar", -10);
            Retile(sky, "bg_sky", x1 - x0 + 20f, 16f);
            var ruins = Blockout.Visual(city, "SiluetaCiudadDestruida", x0, groundY, x1 - x0 + 20f, 6f, Color.white, "BackgroundFar", -7);
            Retile(ruins, "bg_city_ruins", x1 - x0 + 20f, 6f);
            ruins.AddComponent<ParallaxLayer>().Configure(0.6f, new Vector2(x0 + 22f, groundY + 4.6f));
            var far = Blockout.Group(city, "EdificiosLejanos");
            far.gameObject.AddComponent<ParallaxLayer>().Configure(0.4f, new Vector2(x0 + 22f, groundY + 4.6f));
            float[] heights = { 7f, 10f, 5f, 12f, 8f, 6f, 11f, 9f, 4f, 10f };
            for (var i = 0; i < heights.Length; i++)
            {
                var bx = x0 + 2f + i * 5f;
                var b = Blockout.Visual(far, "EdificioDerrumbado_" + i, bx, groundY, 3.5f, heights[i], new Color32(70, 72, 76, 255), "BackgroundFar", -5);
                for (var w = 1f; w < heights[i] - 1f; w += 2f)
                    Blockout.Visual(b.transform, "Ventana", 0f, 0f, 0.5f, 0.5f, new Color32(35, 36, 40, 255), "BackgroundFar", -4).transform.localPosition = new Vector3(-0.8f, w - heights[i] / 2f, 0f);
                // Parte superior rota.
                Blockout.Visual(far, "Rotura_" + i, bx + 2.25f, groundY + heights[i] - 1.5f, 1.25f, 1.5f, new Color32(118, 122, 128, 255), "BackgroundFar", -4);
            }
            var near = Blockout.Group(city, "PrimerPlanoExterior");
            for (var i = 0; i < 6; i++)
            {
                var cx = x0 + 4f + i * 7.5f;
                Blockout.Visual(near, "VehiculoAbandonado_" + i, cx, groundY, 2.25f, 0.9f, new Color32(80, 60, 50, 255), "Props", 0);
                Blockout.Visual(near, "Escombros_" + i, cx + 3f, groundY, 1.5f, 0.6f, new Color32(95, 88, 80, 255), "Props", 0);
                Blockout.Visual(near, "Vegetacion_" + i, cx + 5f, groundY, 0.75f, 1f, new Color32(60, 110, 50, 255), "Props", 1);
            }
            Blockout.Visual(near, "SenalMilitar_Poste", x0 + 9f, groundY, 0.15f, 2.5f, new Color32(60, 60, 60, 255), "Props", 0);
            Blockout.Visual(near, "SenalMilitar", x0 + 8.5f, groundY + 2f, 1.25f, 0.75f, new Color32(150, 130, 40, 255), "Props", 1);
            for (var i = 0; i < 3; i++)
                Smoke(city, new Vector3(x0 + 15f + i * 14f, groundY + 4f, 0f));
        }

        static void Retile(GameObject go, string sprite, float w, float h)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>($"Assets/Art/Environment/Backgrounds/{sprite}.png");
            if (s == null) return;
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.color = Color.white;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(w, h);
        }

        static void Smoke(Transform parent, Vector3 pos)
        {
            var go = new GameObject("HumoLejano");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = 6f;
            main.startSpeed = 0.6f;
            main.startSize = 1.5f;
            main.startColor = new Color(0.25f, 0.25f, 0.27f, 0.6f);
            main.maxParticles = 60;
            var emission = ps.emission;
            emission.rateOverTime = 6f;
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 8f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sortingLayerName = "BackgroundFar";
            r.sortingOrder = -6;
            r.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Default-ParticleSystem.mat");
        }
    }
}
