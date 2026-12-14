using System.Collections.Generic;
using System.Linq;
using LastDawn.Combat;
using LastDawn.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>HUD, pausa, reintento y escena del menú principal (Nivel1Bunker.md §13).</summary>
    public static class MenuBuilder
    {
        public const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";

        public const string ControlsText =
            "CONTROLES (mismo teclado)\n\n" +
            "Acción                    Alex (J1)        Eva (J2)\n" +
            "Mover izq. / der.         A / D            ← / →\n" +
            "Saltar                    Espacio          Enter\n" +
            "Atacar / Disparar         F                L\n" +
            "Agacharse (mantener)      S                ↓\n" +
            "Interactuar (mantener)    E                Mayús derecha\n" +
            "Pausa                     Esc              Esc\n\n" +
            "Alex dispara agachado con S + F (alcanza a los enemigos bajos)\n\n" +
            "Enter o Esc para volver";

        static readonly Color PanelColor = new Color(0.03f, 0.04f, 0.06f, 0.9f);
        static readonly Color Title = new Color(0.9f, 0.3f, 0.25f);

        static InputActionAsset Actions() => AssetDatabase.LoadAssetAtPath<InputActionAsset>(PrefabFactory.InputAsset);

        static MenuList Options(Transform parent, string[] labels, float top, out List<Text> texts, float row = 22f, int fontSize = 14)
        {
            texts = new List<Text>();
            for (var i = 0; i < labels.Length; i++)
            {
                var rt = UIBuilder.Rect(parent, "Opcion_" + labels[i], new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(0, top - row * (i + 1)), new Vector2(0, top - row * i));
                var t = UIBuilder.Label(rt, "Texto", labels[i], fontSize, TextAnchor.MiddleCenter, Color.white);
                texts.Add(t);
            }
            var list = parent.gameObject.AddComponent<MenuList>();
            list.Configure(Actions(), texts);
            return list;
        }

        public static void HealthBar(Transform canvas, string name, Health health, bool right)
        {
            var anchor = right ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
            var root = UIBuilder.Rect(canvas, "HUD_" + name, anchor, anchor,
                right ? new Vector2(-136, -34) : new Vector2(8, -34), right ? new Vector2(-8, -8) : new Vector2(136, -8));
            UIBuilder.Label(UIBuilder.Rect(root, "Nombre", new Vector2(0, 0.5f), Vector2.one, Vector2.zero, Vector2.zero), "Texto", name.ToUpperInvariant(), 10,
                right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft, right ? new Color(0.45f, 0.85f, 0.5f) : new Color(0.45f, 0.65f, 1f));
            var bg = UIBuilder.Panel(root, "Fondo", Vector2.zero, new Vector2(1f, 0.5f), new Vector2(0, 2), new Vector2(0, -1), new Color(0.1f, 0.1f, 0.12f, 0.9f));
            var fill = UIBuilder.Panel(bg.transform, "Relleno", Vector2.zero, Vector2.one, new Vector2(1, 1), new Vector2(-1, -1),
                right ? new Color(0.25f, 0.75f, 0.35f) : new Color(0.25f, 0.5f, 0.95f));
            root.gameObject.AddComponent<HealthBarUI>().Configure(health, fill.rectTransform, right);
            root.gameObject.SetActive(false);
        }

        /// <summary>Panel de opciones (volúmenes y teclas) con su submenú de reasignación.</summary>
        public static OptionsMenu OptionsPanel(Transform canvas)
        {
            var panel = UIBuilder.Panel(canvas, "Opciones", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.75f));
            var box = UIBuilder.Panel(panel.transform, "Caja", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-150, -90), new Vector2(150, 100), PanelColor);
            UIBuilder.Label(UIBuilder.Rect(box.transform, "Titulo", new Vector2(0, 1), Vector2.one, new Vector2(0, -30), Vector2.zero), "Texto", "OPCIONES", 18, TextAnchor.MiddleCenter, Title);
            var list = Options(box.transform, new[] { "Volumen general", "Música", "Efectos", "Controles", "Restablecer controles", "Volver" }, -36, out _);
            UIBuilder.Label(UIBuilder.Rect(box.transform, "Ayuda", Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 18)), "Texto",
                "← → ajustar · Enter elegir · Esc volver", 9, TextAnchor.MiddleCenter, new Color(0.6f, 0.65f, 0.7f));

            var rpanel = UIBuilder.Panel(canvas, "Reasignacion", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.85f));
            var rbox = UIBuilder.Panel(rpanel.transform, "Caja", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-170, -170), new Vector2(170, 170), PanelColor);
            UIBuilder.Label(UIBuilder.Rect(rbox.transform, "Titulo", new Vector2(0, 1), Vector2.one, new Vector2(0, -24), Vector2.zero), "Texto", "CONTROLES", 16, TextAnchor.MiddleCenter, Title);
            var labels = new List<string>();
            for (var i = 0; i < 12; i++) labels.Add("-");
            labels.Add("Volver");
            var rlist = Options(rbox.transform, labels.ToArray(), -26, out _, 20f, 11);
            var hint = UIBuilder.Label(UIBuilder.Rect(rbox.transform, "Ayuda", Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 20)), "Texto",
                "", 10, TextAnchor.MiddleCenter, new Color(1f, 0.82f, 0.35f));
            var rebind = rpanel.gameObject.AddComponent<RebindMenu>();
            rebind.Configure(Actions(), rpanel.gameObject, rlist, hint);

            var options = panel.gameObject.AddComponent<OptionsMenu>();
            options.Configure(panel.gameObject, list, rebind);
            return options;
        }

        public static GameMenus GameMenus(Transform canvas)
        {
            var pause = UIBuilder.Panel(canvas, "Pausa", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.6f));
            var pauseBox = UIBuilder.Panel(pause.transform, "Caja", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-110, -75), new Vector2(110, 70), PanelColor);
            UIBuilder.Label(UIBuilder.Rect(pauseBox.transform, "Titulo", new Vector2(0, 1), Vector2.one, new Vector2(0, -32), Vector2.zero), "Texto", "PAUSA", 18, TextAnchor.MiddleCenter, Title);
            var pauseList = Options(pauseBox.transform, new[] { "Continuar", "Opciones", "Reiniciar nivel", "Menú principal" }, -40, out _);

            var retry = UIBuilder.Panel(canvas, "Reintento", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.15f, 0f, 0f, 0.7f));
            var retryBox = UIBuilder.Panel(retry.transform, "Caja", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-110, -50), new Vector2(110, 60), PanelColor);
            UIBuilder.Label(UIBuilder.Rect(retryBox.transform, "Titulo", new Vector2(0, 1), Vector2.one, new Vector2(0, -32), Vector2.zero), "Texto", "HABÉIS CAÍDO", 18, TextAnchor.MiddleCenter, Title);
            var retryList = Options(retryBox.transform, new[] { "Reintentar", "Menú principal" }, -40, out _);

            var options = OptionsPanel(canvas);
            var menus = canvas.gameObject.AddComponent<GameMenus>();
            menus.Configure(Actions(), pause.gameObject, pauseList, retry.gameObject, retryList, options);
            return menus;
        }

        [MenuItem("Last Dawn/Construir menú principal")]
        public static string BuildMainMenu()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(10, 10, 14, 255);
            camGo.transform.position = new Vector3(0, 0, -10);
            camGo.AddComponent<AudioListener>();

            AudioTools.AudioBuilder.AddManager(null);
            var canvas = UIBuilder.Canvas("UI_MenuPrincipal", 0);
            UIBuilder.Label(UIBuilder.Rect(canvas.transform, "Titulo", new Vector2(0, 0.62f), new Vector2(1, 0.9f), Vector2.zero, Vector2.zero),
                "Texto", "LAST DAWN", 36, TextAnchor.MiddleCenter, Title);
            var box = UIBuilder.Rect(canvas.transform, "ListaPrincipal", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-100, -100), new Vector2(100, 20));
            var list = Options(box, new[] { "Jugar", "Nivel 2", "Opciones", "Controles", "Salir" }, 0, out _);
            var hint = UIBuilder.Label(UIBuilder.Rect(canvas.transform, "AvisoNivel2", new Vector2(0, 0.08f), new Vector2(1, 0.18f), Vector2.zero, Vector2.zero),
                "Texto", "Completa el Nivel 1 para desbloquear el Nivel 2", 12, TextAnchor.MiddleCenter, new Color(1f, 0.7f, 0.5f));

            var controls = UIBuilder.Panel(canvas.transform, "Controles", Vector2.zero, Vector2.one, new Vector2(40, 30), new Vector2(-40, -30), PanelColor);
            var label = UIBuilder.Label(controls.transform, "Tabla", ControlsText, 12, TextAnchor.MiddleCenter, Color.white);
            label.font = UIBuilder.DefaultFont();

            var menu = canvas.gameObject.AddComponent<MainMenu>();
            var options = OptionsPanel(canvas.transform);
            menu.Configure(Actions(), list, controls.gameObject, options, hint);

            EditorSceneManager.SaveScene(scene, MainMenuScenePath);
            return "Menú guardado en " + MainMenuScenePath;
        }

        /// <summary>Menú principal primero (índice 0) y el nivel 1 después.</summary>
        public static void RegisterScenes()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainMenuScenePath, true),
                new EditorBuildSettingsScene(LevelBuilder.ScenePath, true),
                // El Nivel 2 se añade si ya se ha construido (Last Dawn/Construir nivel 2).
            }.Concat(System.IO.File.Exists(Level2.Level2Builder.ScenePath)
                ? new[] { new EditorBuildSettingsScene(Level2.Level2Builder.ScenePath, true) }
                  : new EditorBuildSettingsScene[0])
                  .Concat(System.IO.File.Exists("Assets/Scenes/Nivel3_BosqueMuerto.unity")
                      ? new[] { new EditorBuildSettingsScene("Assets/Scenes/Nivel3_BosqueMuerto.unity", true) }
                      : new EditorBuildSettingsScene[0]).ToArray();
        }
    }
}
