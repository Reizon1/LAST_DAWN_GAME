using System.Collections;
using LastDawn.Player;
using LastDawn.UI;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LastDawn.Cinematics
{
    /// <summary>
    /// Secuencia de cámara del Nivel 2 (panorámicas y revelaciones, §15.4): cuando los protagonistas entran en la zona,
    /// se pausa su control, una cámara propia recorre una serie de planos (posición, tamaño de vista y tiempos) y vuelve
    /// a encuadrarlos; después recuperan el control. Se reproduce una sola vez (el reinicio del nivel la restablece).
    /// Si un plano aleja la cámara (vista mayor que la normal), la cámara Pixel Perfect se suspende mientras dura.
    /// </summary>
    public class CameraSequence : MonoBehaviour
    {
        [System.Serializable]
        public struct Shot
        {
            [Tooltip("Centro del plano (u).")] public Vector2 position;
            [Tooltip("Semialtura de la vista (5,625 = normal; mayor = más alejada).")] public float orthoSize;
            [Tooltip("Tiempo de desplazamiento hasta este plano (s).")] public float moveTime;
            [Tooltip("Tiempo quieto en este plano (s).")] public float holdTime;
        }

        public const int ActivePriority = 60;

        [SerializeField] CinemachineCamera sequenceCamera;
        [SerializeField] Shot[] shots = new Shot[0];
        [Tooltip("Zona que la inicia. Vacía = solo se inicia desde código.")]
        [SerializeField] BoxCollider2D triggerArea;
        [Tooltip("Exige que estén los dos dentro de la zona (si no, basta con uno).")]
        [SerializeField] bool requireBoth = true;
        [SerializeField] bool hideHud = true;
        [SerializeField] GameObject hud;
        [Tooltip("Tiempo de vuelta a la cámara de juego antes de devolver el control (s).")]
        [SerializeField] float returnTime = 0.8f;
        [Tooltip("Texto opcional al empezar (nombre de la zona).")]
        [SerializeField] string caption;

        public bool Played { get; private set; }
        public bool IsPlaying { get; private set; }
        public event System.Action Started;
        public event System.Action Finished;

        public void Configure(CinemachineCamera cam, Shot[] sequenceShots, BoxCollider2D area, bool both, GameObject hudRoot, string text = null)
        {
            sequenceCamera = cam;
            shots = sequenceShots;
            triggerArea = area;
            requireBoth = both;
            hud = hudRoot;
            caption = text;
        }

        void Awake()
        {
            if (sequenceCamera != null) sequenceCamera.Priority = 0;
            if (triggerArea != null) triggerArea.isTrigger = true;
        }

        void Update()
        {
            if (Played || triggerArea == null) return;
            var b = triggerArea.bounds;
            int count = 0, inside = 0;
            foreach (var p in PlayerMotor.Active)
            {
                count++;
                var pos = p.transform.position;
                if (pos.x >= b.min.x && pos.x <= b.max.x && pos.y >= b.min.y && pos.y <= b.max.y) inside++;
            }
            if (count > 0 && (requireBoth ? inside == count : inside > 0)) Play();
        }

        public void Play()
        {
            if (Played) return;
            Played = true;
            StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            IsPlaying = true;
            Lock(true);
            Started?.Invoke();
            if (hideHud && hud != null) hud.SetActive(false);
            if (!string.IsNullOrEmpty(caption)) ScreenMessage.Show(caption, 3f);

            var main = Camera.main;
            var ppc = main != null ? main.GetComponent<PixelPerfectCamera>() : null;
            var baseSize = main != null ? main.orthographicSize : 5.625f;
            var cam = sequenceCamera;
            if (cam != null && main != null)
            {
                cam.transform.position = new Vector3(main.transform.position.x, main.transform.position.y, -10f);
                SetSize(cam, baseSize);
                cam.Priority = ActivePriority;
            }

            var from = cam != null ? (Vector2)cam.transform.position : Vector2.zero;
            var fromSize = baseSize;
            foreach (var shot in shots)
            {
                var size = shot.orthoSize > 0f ? shot.orthoSize : baseSize;
                if (ppc != null && size > baseSize + 0.01f) ppc.enabled = false;
                for (var t = 0f; t < shot.moveTime; t += Time.deltaTime)
                {
                    var k = Smooth(t / shot.moveTime);
                    if (cam != null)
                    {
                        var p = Vector2.Lerp(from, shot.position, k);
                        cam.transform.position = new Vector3(p.x, p.y, -10f);
                        SetSize(cam, Mathf.Lerp(fromSize, size, k));
                    }
                    yield return null;
                }
                if (cam != null)
                {
                    cam.transform.position = new Vector3(shot.position.x, shot.position.y, -10f);
                    SetSize(cam, size);
                }
                from = shot.position;
                fromSize = size;
                yield return new WaitForSeconds(shot.holdTime);
            }

            // Vuelta al tamaño normal antes de ceder a la cámara de juego.
            if (cam != null && !Mathf.Approximately(fromSize, baseSize))
            {
                for (var t = 0f; t < 0.6f; t += Time.deltaTime)
                {
                    SetSize(cam, Mathf.Lerp(fromSize, baseSize, Smooth(t / 0.6f)));
                    yield return null;
                }
                SetSize(cam, baseSize);
            }
            if (ppc != null) ppc.enabled = true;
            if (cam != null) cam.Priority = 0;
            yield return new WaitForSeconds(returnTime);
            if (hideHud && hud != null) hud.SetActive(true);
            Lock(false);
            IsPlaying = false;
            Finished?.Invoke();
        }

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        static void SetSize(CinemachineCamera cam, float size)
        {
            var lens = cam.Lens;
            lens.OrthographicSize = size;
            cam.Lens = lens;
        }

        static void Lock(bool value)
        {
            foreach (var p in PlayerMotor.Active)
            {
                p.SetControlLocked(value);
                if (value) p.Body.linearVelocity = new Vector2(0f, p.Body.linearVelocity.y);
            }
            var menus = FindFirstObjectByType<GameMenus>();
            if (menus != null) menus.PauseBlocked = value;
        }

        /// <summary>Termina al instante (solo pruebas automáticas).</summary>
        public void FinishImmediatelyForTests()
        {
            var wasPlaying = IsPlaying;
            Played = true;
            if (wasPlaying) StopAllCoroutines();
            var main = Camera.main;
            var ppc = main != null ? main.GetComponent<PixelPerfectCamera>() : null;
            if (ppc != null) ppc.enabled = true;
            if (sequenceCamera != null) sequenceCamera.Priority = 0;
            if (hideHud && hud != null) hud.SetActive(true);
            if (wasPlaying) Lock(false);
            IsPlaying = false;
            if (wasPlaying) Finished?.Invoke();
        }
    }
}
