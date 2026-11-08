using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastDawn.VFX
{
    public enum VfxKind
    {
        Muzzle,
        Impact,
        Sparks,
        Dust,
        Slash,
        Debris,
        Steam
    }

    /// <summary>
    /// Lanza efectos de partículas (prefabs con hojas de sprites) y destellos de luz 2D breves.
    /// Una instancia por escena; los prefabs se crean con Last Dawn/VFX.
    /// </summary>
    public class VfxSpawner : MonoBehaviour
    {
        [SerializeField] ParticleSystem[] prefabs = new ParticleSystem[7];

        public static VfxSpawner Instance { get; private set; }
        public int SpawnedCount { get; private set; }

        public void Configure(ParticleSystem[] kindPrefabs) => prefabs = kindPrefabs;

        void Awake() => Instance = this;

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>Efecto en una posición. facing −1 voltea el efecto (filo, fogonazo).</summary>
        public static ParticleSystem Play(VfxKind kind, Vector3 position, int facing = 1, float duration = 0f)
        {
            if (Instance == null) return null;
            var prefab = Instance.prefabs[(int)kind];
            if (prefab == null) return null;
            var ps = Instantiate(prefab, new Vector3(position.x, position.y, 0f), Quaternion.identity);
            var r = ps.GetComponent<ParticleSystemRenderer>();
            if (r != null) r.flip = new Vector3(facing < 0 ? 1f : 0f, 0f, 0f);
            if (facing < 0)
            {
                var shape = ps.shape;
                shape.rotation = new Vector3(shape.rotation.x, shape.rotation.y, 180f - shape.rotation.z);
            }
            if (duration > 0f)
            {
                var main = ps.main;
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                main.duration = duration;
                ps.Play();
            }
            Instance.SpawnedCount++;
            return ps;
        }

        /// <summary>Destello de luz 2D breve (disparo, impacto, chispas).</summary>
        public static void Flash(Vector3 position, Color color, float intensity, float radius, float duration)
        {
            if (Instance == null) return;
            Instance.StartCoroutine(Instance.FlashRoutine(position, color, intensity, radius, duration));
        }

        IEnumerator FlashRoutine(Vector3 position, Color color, float intensity, float radius, float duration)
        {
            var go = new GameObject("Destello");
            go.transform.position = position;
            var l = go.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.color = color;
            l.pointLightOuterRadius = radius;
            l.pointLightInnerRadius = radius * 0.15f;
            for (var t = 0f; t < duration; t += Time.deltaTime)
            {
                l.intensity = intensity * (1f - t / duration);
                yield return null;
            }
            Destroy(go);
        }
    }
}
