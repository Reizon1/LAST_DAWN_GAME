using System.Collections.Generic;
using LastDawn.Cinematics;
using LastDawn.Combat;
using LastDawn.Enemies;
using LastDawn.Environment;
using LastDawn.Hazards;
using LastDawn.Interaction;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Ctx = LastDawn.EditorTools.Level2.Level2Builder.Context;

namespace LastDawn.EditorTools.Level2
{
    /// <summary>
    /// Los seis sectores del Nivel 2 (Docs/NIVEL2). Cada sector tiene su grupo con subgrupos por categoría (§15.2):
    /// Environment, Platforms, Obstacles, Enemies, Interactions, Hazards y Cinematics. Este archivo reúne las ayudas
    /// comunes; cada sector está en su propio archivo (CitySectors.S1.cs…).
    /// </summary>
    public static partial class CitySectors
    {
        public static void BuildAll(Ctx c)
        {
            Sector1(c, Root(c, 0));
            Sector2(c, Root(c, 1));
            Sector3(c, Root(c, 2));
            Sector4(c, Root(c, 3));
            Sector5(c, Root(c, 4));
            Sector6(c, Root(c, 5));
        }

        static Transform Root(Ctx c, int i) => CityKit.Group(c.Level, CityLayout.SectorName(i));

        static Transform Sub(Transform sector, string name)
        {
            var t = sector.Find(name);
            return t != null ? t : CityKit.Group(sector, name);
        }

        // ------------------------------------------------------------------------------------------------ enemigos

        static Health Slime(Ctx c, Transform parent, float x, float y = 0f, string name = "Slime")
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(c.SlimePrefab, parent);
            go.name = name;
            go.transform.position = new Vector3(x, y + 0.02f, 0f);
            return go.GetComponent<Health>();
        }

        /// <summary>Bat colgado boca abajo de una estructura (y = posición de su cuerpo).</summary>
        static Health Bat(Ctx c, Transform parent, float x, float y, string name = "Bat")
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(c.BatPrefab, parent);
            go.name = name;
            go.transform.position = new Vector3(x, y, 0f);
            return go.GetComponent<Health>();
        }

        /// <summary>Encuentro: sus enemigos aparecen cuando un protagonista cruza x = triggerX.</summary>
        static EnemyGroup Encounter(Transform parent, string name, float triggerX, params Health[] members)
        {
            var go = new GameObject(name) { layer = Layer.Trigger };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(triggerX + 0.5f, 8f, 0f);
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(1f, 40f);
            var group = go.AddComponent<EnemyGroup>();
            group.Configure(new List<Health>(members));
            return group;
        }

        // ------------------------------------------------------------------------------------------ interacción

        /// <summary>Puesto de interacción: zona trigger con su aviso encima. (x, y) = base de la zona.</summary>
        static Interactable Station(Transform parent, string name, float x, float y, float w, float h,
            InteractorFilter filter = InteractorFilter.Any)
        {
            var go = new GameObject(name) { layer = Layer.Interactable };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, y + h * 0.5f, 0f);
            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(w, h);
            var marker = CityKit.Fill(go.transform, "Aviso", 0f, 0f, 0.25f, 0.25f, new Color(1f, 0.92f, 0.6f), "Effects", 0);
            marker.transform.localPosition = new Vector3(0f, h * 0.5f + 0.4f, 0f);
            var i = go.AddComponent<Interactable>();
            i.Configure(filter, name, marker.gameObject);
            return i;
        }

        /// <summary>Avisos de derrumbe (grietas, piedras, temblor y crujidos) sobre una estructura.</summary>
        static StructureWarning Warning(Ctx c, Transform host, Transform shakeTarget, Vector2 crackCenter, Vector2 crackSize,
            float pebbleWidth, float pebbleHeight)
        {
            var crackSprite = AssetDatabase.LoadAssetAtPath<Sprite>(CityArt.Root + "FX/FX_Grietas.png");
            SpriteRenderer cracks = null;
            if (crackSprite != null)
            {
                var go = new GameObject("Grietas");
                go.transform.SetParent(shakeTarget != null ? shakeTarget : host, false);
                go.transform.position = new Vector3(crackCenter.x, crackCenter.y, 0f);
                cracks = go.AddComponent<SpriteRenderer>();
                cracks.sprite = crackSprite;
                cracks.drawMode = SpriteDrawMode.Tiled;
                cracks.size = crackSize;
                cracks.sortingLayerName = CityKit.LayerProps;
                cracks.sortingOrder = 20;
            }
            var w = host.gameObject.AddComponent<StructureWarning>();
            w.Configure(c.Hazards, shakeTarget, cracks, pebbleWidth, pebbleHeight);
            return w;
        }

        // ---------------------------------------------------------------------------------------- ambientación

        static void Glow(Transform parent, float x, float y, Color color, float radius, float intensity, bool flicker = false)
        {
            var go = new GameObject("Luz");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(x, y, 0f);
            var light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.pointLightOuterRadius = radius;
            light.pointLightInnerRadius = radius * 0.25f;
            light.falloffIntensity = 0.7f;
            if (flicker) go.AddComponent<LightFlicker>().Configure(intensity * 0.6f, intensity * 1.15f, 7f, 0.6f);
        }

        static readonly Color FireLight = new Color(1f, 0.55f, 0.25f);
        static readonly Color LampLight = new Color(1f, 0.8f, 0.55f);

        /// <summary>Barril en llamas: barril + luz anaranjada que parpadea.</summary>
        static void BurningBarrel(Transform parent, float x, float y)
        {
            CityKit.Piece(parent, "S2_PG_50", x, y, CityKit.LayerProps, 3);
            Glow(parent, x, y + 1.2f, FireLight, 4.5f, 1.1f, true);
        }

        /// <summary>Secuencia de cámara que se inicia al entrar en la zona (x0..x1).</summary>
        static CameraSequence Sequence(Ctx c, Transform parent, string name, float x0, float x1, float yMin, float yMax, bool both,
            CameraSequence.Shot[] shots, string caption = null)
        {
            var go = new GameObject(name) { layer = Layer.Trigger };
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((x0 + x1) * 0.5f, (yMin + yMax) * 0.5f, 0f);
            var box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(x1 - x0, yMax - yMin);
            var seq = go.AddComponent<CameraSequence>();
            seq.Configure(Level2Builder.SequenceCamera(c.Systems, "CM_" + name), shots, box, both, c.Hud, caption);
            return seq;
        }

        static CameraSequence.Shot Shot(float x, float y, float size, float move, float hold) =>
            new CameraSequence.Shot { position = new Vector2(x, y), orthoSize = size, moveTime = move, holdTime = hold };
    }
}
