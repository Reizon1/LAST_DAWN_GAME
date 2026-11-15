using System.Collections;
using System.Collections.Generic;
using LastDawn.Config;
using LastDawn.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace LastDawn.Hazards
{
    /// <summary>
    /// Gran derrumbe final de la autopista (Nivel 2, sector 5, §9.7-9.8). Al cruzar el disparador: crujidos fuertes,
    /// grietas, fragmentos que se desprenden y temblor; después los tramos de carretera caen uno tras otro detrás de los
    /// protagonistas, que tienen que escapar hacia delante (quien caiga al vacío muere y el nivel se reinicia).
    /// Durante la secuencia aparecen los indicios de Alfa: rugidos, impactos que sacuden la estructura y su silueta.
    /// </summary>
    public class CollapseChase : MonoBehaviour
    {
        [System.Serializable]
        public class Segment
        {
            public Collider2D solid;
            public Transform visual;
            public StructureWarning warning;
        }

        [SerializeField] CityHazardConfig config;
        [SerializeField] float triggerX;
        [SerializeField] List<Segment> segments = new List<Segment>();
        [SerializeField] CinemachineImpulseSource impulse;
        [Tooltip("Silueta de Alfa entre el polvo (se muestra un momento).")]
        [SerializeField] SpriteRenderer alphaSilhouette;
        [Tooltip("Si se asigna, empieza al terminar esta secuencia de cámara (la que muestra la autopista debilitándose).")]
        [SerializeField] LastDawn.Cinematics.CameraSequence startAfter;

        public bool Started { get; private set; }
        public bool Finished { get; private set; }
        public int FallenSegments { get; private set; }
        public event System.Action ChaseStarted;
        public event System.Action ChaseFinished;

        public void Configure(CityHazardConfig hazardConfig, float activationX, List<Segment> roadSegments,
            CinemachineImpulseSource impulseSource, SpriteRenderer silhouette, LastDawn.Cinematics.CameraSequence afterSequence = null)
        {
            startAfter = afterSequence;
            config = hazardConfig;
            triggerX = activationX;
            segments = roadSegments;
            impulse = impulseSource;
            alphaSilhouette = silhouette;
        }

        void Awake()
        {
            if (alphaSilhouette != null) alphaSilhouette.color = new Color(0f, 0f, 0f, 0f);
            if (startAfter != null) startAfter.Finished += Begin;
        }

        void OnDestroy()
        {
            if (startAfter != null) startAfter.Finished -= Begin;
        }

        void Update()
        {
            if (Started || config == null || startAfter != null) return;
            foreach (var p in PlayerMotor.Active)
                if (p.transform.position.x >= triggerX) { Begin(); break; }
        }

        public void Begin()
        {
            if (Started) return;
            Started = true;
            ChaseStarted?.Invoke();
            StartCoroutine(Sequence());
        }

        IEnumerator Sequence()
        {
            LastDawn.Audio.AudioManager.StartLoop("collapse_rumble", "rumble");
            LastDawn.Audio.AudioManager.PlayMusic("music_collapse");
            foreach (var s in segments) s.warning?.SetActive(true);
            Shake(0.4f);
            StartCoroutine(AlphaHints());
            yield return new WaitForSeconds(config.chaseWarning);

            foreach (var s in segments)
            {
                yield return new WaitForSeconds(config.chaseSegmentWarning);
                StartCoroutine(Drop(s));
                FallenSegments++;
                yield return new WaitForSeconds(Mathf.Max(0f, config.chaseSegmentInterval - config.chaseSegmentWarning));
            }
            LastDawn.Audio.AudioManager.StopLoop("collapse_rumble");
            Finished = true;
            ChaseFinished?.Invoke();
        }

        IEnumerator Drop(Segment s)
        {
            s.warning?.SetActive(false);
            if (s.solid != null) s.solid.enabled = false;
            Shake(0.6f);
            LastDawn.Audio.AudioManager.Play("debris_crash", s.visual != null ? s.visual.position : transform.position);
            if (s.visual == null) yield break;
            var start = s.visual.position;
            for (var t = 0f; t < 1.4f; t += Time.deltaTime)
            {
                s.visual.position = start + Vector3.down * (0.5f * 25f * t * t);
                yield return null;
            }
            s.visual.gameObject.SetActive(false);
        }

        /// <summary>Indicios de Alfa: rugido, impactos que sacuden la estructura y su silueta un instante.</summary>
        IEnumerator AlphaHints()
        {
            yield return new WaitForSeconds(0.8f);
            LastDawn.Audio.AudioManager.Play("alpha_roar");
            for (var i = 0; i < 3; i++)
            {
                yield return new WaitForSeconds(0.9f);
                Shake(0.8f);
                LastDawn.Audio.AudioManager.Play("alpha_impact");
            }
            if (alphaSilhouette == null) yield break;
            for (var t = 0f; t < 1f; t += Time.deltaTime)
            {
                alphaSilhouette.color = new Color(0f, 0f, 0f, t * 0.85f);
                yield return null;
            }
            LastDawn.Audio.AudioManager.Play("alpha_roar");
            yield return new WaitForSeconds(1.2f);
            for (var t = 1f; t > 0f; t -= Time.deltaTime)
            {
                alphaSilhouette.color = new Color(0f, 0f, 0f, t * 0.85f);
                yield return null;
            }
            alphaSilhouette.color = new Color(0f, 0f, 0f, 0f);
        }

        void Shake(float force)
        {
            if (impulse != null) impulse.GenerateImpulse(force);
        }
    }
}
