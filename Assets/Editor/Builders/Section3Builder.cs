using System.Collections.Generic;
using LastDawn.Enemies;
using UnityEditor;
using UnityEngine;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>
    /// Sección 3 — Primer contacto. Tramo de entrada sin enemigos (solo restos y marcas) y tres encuentros
    /// progresivos con las nuevas ratas. Cantidades provisionales (se ajustan con pruebas).
    /// </summary>
    public static class Section3Builder
    {
        /// <summary>Longitud del tramo inicial sin criaturas desde la mampara (u).</summary>
        public const float SafeEntranceLength = 14f;

        public readonly struct EncounterSpec
        {
            public readonly string Name;
            public readonly float TriggerX;
            public readonly float[] Enemies;

            public EncounterSpec(string name, float triggerX, params float[] enemies)
            {
                Name = name;
                TriggerX = triggerX;
                Enemies = enemies;
            }
        }

        /// <summary>Posiciones relativas al inicio de la sección.</summary>
        public static readonly EncounterSpec[] Encounters =
        {
            new EncounterSpec("Encuentro1_Ratas", 16f, 23f, 26f, 29f),
            new EncounterSpec("Encuentro2_Ratas", 38f, 45f, 49f),
            new EncounterSpec("Encuentro3_Ratas", 56f, 62f, 64f, 67f),
        };

        public static void Build(Transform sectorRoot, LevelLayout.Sector s, GameObject ratPrefab)
        {
            var decor = Blockout.Group(sectorRoot, "Decor");
            // Tramo inicial: restos de animales y marcas en las paredes (marcadores).
            Blockout.Visual(decor, "RestosAnimales_1", s.XStart + 4f, 0f, 1f, 0.25f, new Color32(150, 140, 120, 255), "Props");
            Blockout.Visual(decor, "RestosAnimales_2", s.XStart + 9.5f, 0f, 0.75f, 0.25f, new Color32(150, 140, 120, 255), "Props");
            Blockout.Visual(decor, "MarcasPared_1", s.XStart + 6f, 2f, 1.5f, 1f, new Color32(60, 30, 30, 255), "BackgroundNear", 1);
            Blockout.Visual(decor, "MarcasPared_2", s.XStart + 11f, 3f, 1f, 1.5f, new Color32(60, 30, 30, 255), "BackgroundNear", 1);

            var encountersRoot = Blockout.Group(sectorRoot, "Encounters");
            foreach (var spec in Encounters)
            {
                var go = new GameObject(spec.Name) { layer = Layer.Trigger };
                go.transform.SetParent(encountersRoot, false);
                go.transform.position = new Vector3(s.XStart + spec.TriggerX, s.Height * 0.5f, 0f);
                var col = go.AddComponent<BoxCollider2D>();
                col.isTrigger = true;
                col.size = new Vector2(1f, s.Height);

                var list = new List<EnemyBrain>();
                foreach (var x in spec.Enemies)
                {
                    var e = (GameObject)PrefabUtility.InstantiatePrefab(ratPrefab, go.transform);
                    e.transform.position = new Vector3(s.XStart + x, 0f, 0f);
                    e.SetActive(false);
                    list.Add(e.GetComponent<EnemyBrain>());
                }
                go.AddComponent<Encounter>().Configure(list);
            }
        }
    }
}
