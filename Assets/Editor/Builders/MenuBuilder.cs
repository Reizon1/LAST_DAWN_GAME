using System.Collections.Generic;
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

        static MenuList Options(Transform parent, string[] labels, float top, out List<Text> texts)
        {
            texts = new List<Text>();
            for (var i = 0; i < labels.Length; i++)
            {
                var rt = UIBuilder.Rect(parent, "Opcion_" + labels[i], new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(0, top - 22 * (i + 1)), new Vector2(0, top - 22 * i));
                var t = UIBuilder.Label(rt, "Texto", labels[i], 14, TextAnchor.MiddleCenter, Color.white);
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
        }

        public static GameMenus GameMenus(Transform canvas)
        {
            var pause = UIBuilder.Panel(canvas, "Pausa", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.6f));
            var pauseBox = UIBuilder.Panel(pause.transform, "Caja", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-110, -60), new Vector2(110, 70), PanelColor);
            UIBuilder.Label(UIBuilder.Rect(pauseBox.transform, "Titulo", new Vector2(0, 1), Vector2.one, new Vector2(0, -32), Vector2.zero), "Texto", "PAUSA", 18, TextAnchor.MiddleCenter, Title);
            var pauseList = Options(pauseBox.transform, new[] { "Continuar", "Reiniciar nivel", "Menú principal" }, -40, out _);

            var retry = UIBuilder.Panel(canvas, "Reintento", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.15f, 0f, 0f, 0.7f));
            var retryBox = UIBuilder.Panel(retry.transform, "Caja", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-110, -50), new Vector2(110, 60), PanelColor);
            UIBuilder.Label(UIBuilder.Rect(retryBox.transform, "Titulo", new Vector2(0, 1), Vector2.one, new Vector2(0, -32), Vector2.zero), "Texto", "HABÉIS CAÍDO", 18, TextAnchor.MiddleCenter, Title);
            var retryList = Options(retryBox.transform, new[] { "Reintentar", "Menú principal" }, -40, out _);

            var menus = canvas.gameObject.AddComponent<GameMenus>();
            menus.Configure(Actions(), pause.gameObject, pauseList, retry.gameObject, retryList);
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

            var canvas = UIBuilder.Canvas("UI_MenuPrincipal", 0);
            UIBuilder.Label(UIBuilder.Rect(canvas.transform, "Titulo", new Vector2(0, 0.62f), new Vector2(1, 0.9f), Vector2.zero, Vector2.zero),
                "Texto", "LAST DAWN", 36, TextAnchor.MiddleCenter, Title);
            var box = UIBuilder.Rect(canvas.transform, "Opciones", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-100, -60), new Vector2(100, 20));
            var list = Options(box, new[] { "Jugar", "Controles", "Salir" }, 0, out _);

            var controls = UIBuilder.Panel(canvas.transform, "Controles", Vector2.zero, Vector2.one, new Vector2(40, 30), new Vector2(-40, -30), PanelColor);
            var label = UIBuilder.Label(controls.transform, "Tabla", ControlsText, 12, TextAnchor.MiddleCenter, Color.white);
            label.font = UIBuilder.DefaultFont();

            var menu = canvas.gameObject.AddComponent<MainMenu>();
            menu.Configure(Actions(), list, controls.gameObject);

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
            };
        }
    }
}
