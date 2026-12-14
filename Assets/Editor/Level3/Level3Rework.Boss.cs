using System.Linq;
using LastDawn.Cinematics;
using LastDawn.Combat;
using LastDawn.EditorTools.Builders;
using LastDawn.Enemies;
using LastDawn.UI;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastDawn.EditorTools.Level3
{
    /// <summary>
    /// Arena del jefe final del Nivel 3 (El Padre de los Gusanos), a continuación del recorrido original (que acababa en
    /// x 300): suelo llano de 32 u, pared de roca al fondo, muro invisible que cierra la entrada durante el combate,
    /// cámara fija que encuadra la arena entera, barra de vida y la meta del nivel, que se activa cuando el jefe se va.
    /// </summary>
    public static partial class Level3Rework
    {
        const float ArenaLeft = 300f, ArenaRight = 332f, ArenaWallWidth = 3;
        const float GateX = 303f, BossTriggerX = 306f, BossSpawnX = 324f;
        const float ArenaCameraX = 318f, ArenaCameraY = 5f;
        const float LevelEndX = ArenaRight + ArenaWallWidth;

        static void BuildBossArena(Scene scene, Transform level, Transform arena)
        {
            var prefab = WormFatherBuilder.Build();

            // El nivel se alarga hasta la pared del fondo de la arena.
            var bounds = level.Find("CameraBounds")?.GetComponent<PolygonCollider2D>();
            if (bounds != null)
                bounds.SetPath(0, new[] { new Vector2(0, -7), new Vector2(LevelEndX, -7), new Vector2(LevelEndX, 13), new Vector2(0, 13) });
            var abyss = level.Find("Abismo");
            if (abyss != null)
            {
                abyss.position = new Vector3((LevelEndX - 5f) * 0.5f, abyss.position.y);
                var box = abyss.GetComponent<BoxCollider2D>();
                box.size = new Vector2(LevelEndX + 15f, box.size.y);
            }

            Segment(arena, "Arena_Suelo", ArenaLeft, 0f, Mathf.RoundToInt(ArenaRight - ArenaLeft), 5);
            Segment(arena, "Arena_Pared_Fondo", ArenaRight, 13f, Mathf.RoundToInt(ArenaWallWidth), 18);
            Art(arena, "Huesos_Arena_1", P("Huesos_Costillar"), new Vector3(309f, 0f), "Props", 1);
            Art(arena, "Huesos_Arena_2", P("Huesos_Craneo_Grande"), new Vector3(328.5f, 0f), "Props", 1);
            Art(arena, "Roca_Arena", P("Roca_M"), new Vector3(301.5f, 0f), "Props", 1);

            var gate = new GameObject("Muro_Entrada") { layer = Layer.Ground };
            gate.transform.SetParent(arena, false);
            gate.transform.position = new Vector3(GateX, 6f);
            gate.AddComponent<BoxCollider2D>().size = new Vector2(0.6f, 16f);

            var boss = ((GameObject)PrefabUtility.InstantiatePrefab(prefab, arena)).GetComponent<WormFatherBoss>();
            boss.name = "Padre_de_los_Gusanos";
            boss.transform.position = new Vector3(BossSpawnX, 0f);
            boss.SetArena(GateX + 0.8f, ArenaRight - 0.4f, 0f);

            var finish = level.Find("Fin_300m");
            if (finish != null) finish.position = new Vector3(ArenaRight - 3f, 1f);

            var encounter = new GameObject("Combate_Jefe").AddComponent<WormFatherEncounter>();
            encounter.transform.SetParent(arena, false);
            encounter.Configure(boss, BossTriggerX, gate, ArenaCamera(scene), BossBar(scene, boss.GetComponent<Health>()),
                finish != null ? finish.gameObject : null);
        }

        static CinemachineCamera ArenaCamera(Scene scene)
        {
            var systems = scene.GetRootGameObjects().First(go => go.name == "--- Systems ---").transform;
            var old = systems.Find("CM_Jefe");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var coop = systems.Find("CM_Coop").GetComponent<CinemachineCamera>();
            var go = new GameObject("CM_Jefe");
            go.transform.SetParent(systems, false);
            go.transform.position = new Vector3(ArenaCameraX, ArenaCameraY, -10f);
            var cam = go.AddComponent<CinemachineCamera>();
            cam.Lens = coop.Lens;
            cam.Priority = 0;
            go.AddComponent<CinemachineImpulseListener>();
            return cam;
        }

        static GameObject BossBar(Scene scene, Health health)
        {
            // Lienzo propio: UI_Nivel3 está desactivado en la escena (HUD oculto) y no se toca la interfaz general.
            var legacy = scene.GetRootGameObjects().FirstOrDefault(go => go.name == "UI_Nivel3")?.transform.Find("HUD/BarraJefe");
            if (legacy != null) Object.DestroyImmediate(legacy.gameObject);
            foreach (var old in scene.GetRootGameObjects().Where(go => go.name == "UI_Jefe").ToArray()) Object.DestroyImmediate(old);
            var hud = UIBuilder.Canvas("UI_Jefe", 11).transform;
            SceneManager.MoveGameObjectToScene(hud.gameObject, scene);
            // Mismo estilo que la barra de Alfa (Nivel 2): franja inferior con el nombre encima.
            var root = UIBuilder.Panel(hud, "BarraJefe", new Vector2(0.25f, 0f), new Vector2(0.75f, 0f), new Vector2(0, 14), new Vector2(0, 26),
                new Color(0.05f, 0.03f, 0.04f, 0.85f));
            var fill = UIBuilder.Panel(root.transform, "Relleno", Vector2.zero, Vector2.one, new Vector2(2, 2), new Vector2(-2, -2),
                new Color(0.42f, 0.62f, 0.2f));
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.sprite = PlaceholderArt.Load(PlaceholderArt.Block);
            var label = UIBuilder.Label(UIBuilder.Rect(root.transform, "Nombre", new Vector2(0, 1), Vector2.one, new Vector2(0, 0), new Vector2(0, 14)),
                "Texto", WormFatherEncounter.BossName, 10, TextAnchor.LowerCenter, new Color(0.9f, 1f, 0.8f));
            label.raycastTarget = false;
            root.gameObject.AddComponent<BossHealthBar>().Configure(health, fill);
            return root.gameObject;
        }
    }
}
