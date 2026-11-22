using LastDawn.Cinematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastDawn.EditorTools.Builders
{
    /// <summary>Añade la apertura de las cápsulas existentes sin sustituir ni mover sus objetos.</summary>
    public static class IntroArtBuilder
    {
        public const string OpenSpritePath = "Assets/Art/Nivel1_Bunker/Capas/Midground/MG_Capsula_Abierta.png";
        public const string VaporSpritePath = "Assets/Art/Nivel1_Bunker/Capas/FX/FX_VaporDespertar.png";

        public static CapsuleWakeEffect Ensure(SpriteRenderer closed)
        {
            if (closed == null) return null;
            var openedSprite = AssetDatabase.LoadAssetAtPath<Sprite>(OpenSpritePath);
            if (openedSprite == null) throw new System.InvalidOperationException("Falta el sprite de la cápsula abierta: " + OpenSpritePath);
            var vaporSprite = AssetDatabase.LoadAssetAtPath<Sprite>(VaporSpritePath);
            if (vaporSprite == null) throw new System.InvalidOperationException("Falta el sprite de vapor: " + VaporSpritePath);

            var root = closed.transform;
            var opened = root.Find("Puerta_Abierta");
            if (opened == null)
            {
                opened = new GameObject("Puerta_Abierta").transform;
                opened.SetParent(root, false);
            }
            opened.localPosition = Vector3.zero;
            opened.localRotation = Quaternion.identity;
            opened.localScale = Vector3.one;
            var openRenderer = opened.GetComponent<SpriteRenderer>();
            if (openRenderer == null) openRenderer = opened.gameObject.AddComponent<SpriteRenderer>();
            openRenderer.sprite = openedSprite;
            openRenderer.sortingLayerID = closed.sortingLayerID;
            openRenderer.sortingOrder = closed.sortingOrder + 1;
            openRenderer.enabled = false;

            var vaporTransform = root.Find("Vapor_Suave");
            if (vaporTransform == null)
            {
                vaporTransform = new GameObject("Vapor_Suave").transform;
                vaporTransform.SetParent(root, false);
            }
            vaporTransform.localPosition = new Vector3(0.1f, 0.55f, 0f);
            vaporTransform.localRotation = Quaternion.identity;
            vaporTransform.localScale = Vector3.one;
            var vaporRenderer = vaporTransform.GetComponent<SpriteRenderer>();
            if (vaporRenderer == null) vaporRenderer = vaporTransform.gameObject.AddComponent<SpriteRenderer>();
            vaporRenderer.sprite = vaporSprite;
            vaporRenderer.sortingLayerID = closed.sortingLayerID;
            vaporRenderer.sortingOrder = closed.sortingOrder + 2;
            vaporRenderer.enabled = false;

            var lightTransform = root.Find("Luz_Despertar");
            if (lightTransform == null)
            {
                lightTransform = new GameObject("Luz_Despertar").transform;
                lightTransform.SetParent(root, false);
            }
            lightTransform.localPosition = new Vector3(0f, 0.8f, 0f);
            var light = lightTransform.GetComponent<Light2D>();
            if (light == null) light = lightTransform.gameObject.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = new Color(0.25f, 0.85f, 1f);
            light.pointLightInnerRadius = 0.15f;
            light.pointLightOuterRadius = 2.2f;
            light.intensity = 0f;

            var effect = closed.GetComponent<CapsuleWakeEffect>();
            if (effect == null) effect = closed.gameObject.AddComponent<CapsuleWakeEffect>();
            effect.Configure(closed, openRenderer, vaporRenderer, light);
            return effect;
        }
    }
}
