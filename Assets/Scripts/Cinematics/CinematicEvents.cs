using System.Collections;
using System.Collections.Generic;
using LastDawn.Animation;
using LastDawn.Core;
using LastDawn.Environment;
using LastDawn.Player;
using LastDawn.UI;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace LastDawn.Cinematics
{
    /// <summary>
    /// Receptor de los marcadores de las cinemáticas (despertar y salida a la superficie). Bloquea el control
    /// mientras el director reproduce y lo devuelve al terminar. El despertar se puede saltar.
    /// </summary>
    [RequireComponent(typeof(PlayableDirector))]
    public class CinematicEvents : MonoBehaviour, INotificationReceiver
    {
        [Header("Comunes")]
        [SerializeField] ScreenFader fader;
        [SerializeField] GameObject hud;

        [Header("Despertar")]
        [SerializeField] SpriteRenderer capsuleAlex;
        [SerializeField] SpriteRenderer capsuleEva;

        [Header("Salida a la superficie")]
        [SerializeField] BlastDoor finalDoor;
        [SerializeField] Light2D exteriorLight;
        [SerializeField] float exteriorLightIntensity = 1.4f;
        [SerializeField] Vector2 alexExitPosition;
        [SerializeField] Vector2 evaExitPosition;
        [SerializeField] ChapterTitle chapterTitle;
        [SerializeField] LevelCompletion completion;

        PlayableDirector _director;
        bool _locked;
        Transform _introCamera;
        Vector3 _introCameraWide;
        CinemachineCamera _introVirtualCamera;
        LensSettings _introLens;
        PixelPerfectCamera _introPixelPerfect;
        bool _introPixelPerfectWasEnabled;
        bool _introCameraPrepared;
        readonly List<WakePose> _wakePoses = new List<WakePose>();

        sealed class WakePose
        {
            public string PlayerName;
            public Transform Visual;
            public Vector3 Position;
            public Quaternion Rotation;
            public Vector3 Scale;
            public SpriteRenderer[] Sprites;
            public Color[] Colors;
            public PlayerAnimatorDriver Driver;
            public bool DriverWasEnabled;
        }

        public bool IsPlaying => _director != null && _director.state == PlayState.Playing;
        bool IsIntro => capsuleAlex != null && capsuleEva != null;
        public List<string> FiredEvents { get; } = new List<string>();

        public void ConfigureCommon(ScreenFader screenFader, GameObject hudRoot)
        {
            fader = screenFader;
            hud = hudRoot;
        }

        public void ConfigureIntro(SpriteRenderer alexCapsule, SpriteRenderer evaCapsule)
        {
            capsuleAlex = alexCapsule;
            capsuleEva = evaCapsule;
        }

        public void ConfigureEnding(BlastDoor door, Light2D light, Vector2 alexPos, Vector2 evaPos, ChapterTitle title, LevelCompletion levelCompletion)
        {
            finalDoor = door;
            exteriorLight = light;
            alexExitPosition = alexPos;
            evaExitPosition = evaPos;
            chapterTitle = title;
            completion = levelCompletion;
        }

        void Awake()
        {
            _director = GetComponent<PlayableDirector>();
            _director.played += _ => { Lock(true); PrepareIntroCamera(); };
            _director.stopped += _ =>
            {
                if (IsIntro) FinishIntroVisuals();
                RestoreIntroCamera();
                Lock(false);
            };
            if (IsIntro)
            {
                // Los jugadores no deben aparecer ni un fotograma en su posición final.
                SetPlayersVisible(false, false);
                _introCamera = GameObject.Find("CM_Intro_Sala")?.transform;
                if (_introCamera != null)
                {
                    _introCameraWide = _introCamera.position;
                    _introVirtualCamera = _introCamera.GetComponent<CinemachineCamera>();
                    if (_introVirtualCamera != null) _introLens = _introVirtualCamera.Lens;
                }
                _introPixelPerfect = Camera.main != null ? Camera.main.GetComponent<PixelPerfectCamera>() : null;
            }
        }

        void Start()
        {
            if (IsIntro)
            {
                PrepareWakePose("Alex");
                PrepareWakePose("Eva");
                SetPlayersVisible(false, false);
            }
            // playOnAwake puede haber arrancado antes de suscribirse.
            if (_director.state == PlayState.Playing)
            {
                Lock(true);
                PrepareIntroCamera();
            }
        }

        void PrepareIntroCamera()
        {
            if (!IsIntro || _introCameraPrepared) return;
            _introCameraPrepared = true;
            if (_introPixelPerfect == null) return;
            _introPixelPerfectWasEnabled = _introPixelPerfect.enabled;
            _introPixelPerfect.enabled = false;
        }

        void RestoreIntroCamera()
        {
            if (!_introCameraPrepared) return;
            _introCameraPrepared = false;
            if (_introCamera != null) _introCamera.position = _introCameraWide;
            if (_introVirtualCamera != null) _introVirtualCamera.Lens = _introLens;
            if (_introPixelPerfect != null) _introPixelPerfect.enabled = _introPixelPerfectWasEnabled;
        }

        void Update()
        {
            if (!IsIntro || !IsPlaying || _director.time < 0.25) return;
            var keyboard = Keyboard.current;
            var gamepad = Gamepad.current;
            if ((keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame)) ||
                (gamepad != null && (gamepad.buttonSouth.wasPressedThisFrame || gamepad.startButton.wasPressedThisFrame)))
                SkipIntro();
        }

        void LateUpdate()
        {
            if (!IsIntro || !IsPlaying || _introCamera == null) return;
            var time = (float)_director.time;
            var alexFocus = new Vector3(capsuleAlex.transform.position.x + 0.45f, 1.7f, _introCameraWide.z);
            var evaFocus = new Vector3(capsuleEva.transform.position.x + 0.45f, 1.7f, _introCameraWide.z);
            if (time < 1.5f) _introCamera.position = Vector3.Lerp(_introCameraWide, alexFocus, Ease(time / 1.5f));
            else if (time < 3f) _introCamera.position = alexFocus;
            else if (time < 4f) _introCamera.position = Vector3.Lerp(alexFocus, evaFocus, Ease((time - 3f) / 1f));
            else if (time < 5f) _introCamera.position = evaFocus;
            else _introCamera.position = Vector3.Lerp(evaFocus, _introCameraWide, Ease((time - 5f) / 1.8f));
            if (_introVirtualCamera != null)
            {
                var closeSize = 2.9f;
                var size = time < 1.5f ? Mathf.Lerp(_introLens.OrthographicSize, closeSize, Ease(time / 1.5f)) :
                    time < 5f ? closeSize : Mathf.Lerp(closeSize, _introLens.OrthographicSize, Ease((time - 5f) / 1.8f));
                var lens = _introLens;
                lens.OrthographicSize = size;
                _introVirtualCamera.Lens = lens;
            }
        }

        static float Ease(float value) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(value));

        void Lock(bool value)
        {
            if (_locked == value) return;
            _locked = value;
            foreach (var p in PlayerMotor.Active) p.SetControlLocked(value);
            var menus = FindFirstObjectByType<GameMenus>();
            if (menus != null) menus.PauseBlocked = value;
        }

        /// <summary>Termina la cinemática al instante para las pruebas automatizadas.</summary>
        public void FinishImmediatelyForTests()
        {
            if (_director.playableAsset == null) return;
            if (IsIntro) { SkipIntro(); return; }
            _director.time = _director.duration;
            _director.Evaluate();
            _director.Stop();
            Lock(false);
        }

        public void SkipIntro()
        {
            if (!IsIntro || _director == null) return;
            StopAllCoroutines();
            if (IsPlaying) { _director.Stop(); return; }
            FinishIntroVisuals();
            RestoreIntroCamera();
            Lock(false);
        }

        void FinishIntroVisuals()
        {
            RestoreWakePoses();
            capsuleAlex?.GetComponent<CapsuleWakeEffect>()?.CompleteOpen();
            capsuleEva?.GetComponent<CapsuleWakeEffect>()?.CompleteOpen();
            SetPlayersVisible(true, true);
            if (hud != null) hud.SetActive(true);
            fader?.Set(0f);
            LastDawn.Audio.AudioManager.StopLoop("alarm");
        }

        public void OnNotify(Playable origin, INotification notification, object context)
        {
            if (notification is not CinematicEventMarker m) return;
            FiredEvents.Add(m.EventName);
            switch (m.EventName)
            {
                case "FadeFromBlack": fader?.Fade(1f, 0f, m.Value); break;
                case "FadeToBlack": fader?.Fade(0f, 1f, m.Value); break;
                case "Black": fader?.Set(1f); break;
                case "HideHud": if (hud != null) hud.SetActive(false); break;
                case "ShowHud": if (hud != null) hud.SetActive(true); break;
                case "HidePlayers": SetPlayersVisible(false, false); break;
                case "OpenCapsuleAlex": StartCoroutine(WakePlayer(capsuleAlex, "Alex")); break;
                case "OpenCapsuleEva": StartCoroutine(WakePlayer(capsuleEva, "Eva")); break;
                case "OpenFinalDoor": if (finalDoor != null) finalDoor.Open(); break;
                case "ExteriorLight": if (exteriorLight != null) StartCoroutine(RampLight(m.Value)); break;
                case "PlayersAtExit": PlacePlayersAtExit(); break;
                case "Silhouettes": SetSilhouettes(true); break;
                case "ChapterTitle": if (chapterTitle != null) chapterTitle.Show(m.Value); break;
                case "CompleteLevel": if (completion != null) completion.Complete(); break;
                case "ReturnToMenu": SceneManager.LoadScene(SceneNames.MainMenu); break;
                default: HandleAudio(m.EventName); break;
            }
        }

        /// <summary>
        /// Marcadores con argumento: audio («Sfx:nombre», «Music:nombre», «Loop:nombre», «StopLoop:nombre») y
        /// «LoadScene:escena» (continuar en el nivel siguiente: el final del Nivel 1 carga el Nivel 2).
        /// </summary>
        static void HandleAudio(string name)
        {
            var i = name.IndexOf(':');
            if (i < 0) return;
            var arg = name.Substring(i + 1);
            switch (name.Substring(0, i))
            {
                case "LoadScene": SceneManager.LoadScene(arg); break;
                case "Sfx": LastDawn.Audio.AudioManager.Play(arg); break;
                case "Music": LastDawn.Audio.AudioManager.PlayMusic(arg); break;
                case "Loop": LastDawn.Audio.AudioManager.StartLoop(arg, arg); break;
                case "StopLoop": LastDawn.Audio.AudioManager.StopLoop(arg); break;
            }
        }

        void PrepareWakePose(string name)
        {
            foreach (var player in FindObjectsByType<PlayerMotor>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!player.name.StartsWith(name)) continue;
                var visual = player.transform.Find("Visual");
                if (visual == null) return;
                var pose = new WakePose
                {
                    PlayerName = name,
                    Visual = visual,
                    Position = visual.localPosition,
                    Rotation = visual.localRotation,
                    Scale = visual.localScale,
                    Sprites = visual.GetComponentsInChildren<SpriteRenderer>(true),
                    Driver = player.GetComponent<PlayerAnimatorDriver>()
                };
                pose.DriverWasEnabled = pose.Driver != null && pose.Driver.enabled;
                pose.Colors = new Color[pose.Sprites.Length];
                for (var i = 0; i < pose.Sprites.Length; i++) pose.Colors[i] = pose.Sprites[i].color;
                if (pose.Driver != null) pose.Driver.enabled = false;
                visual.localPosition = pose.Position + new Vector3(-0.45f, 0.16f, 0f);
                visual.localRotation = pose.Rotation * Quaternion.Euler(0f, 0f, -5f);
                visual.localScale = pose.Scale * 0.88f;
                _wakePoses.Add(pose);
                return;
            }
        }

        IEnumerator WakePlayer(SpriteRenderer capsule, string name)
        {
            var effect = capsule != null ? capsule.GetComponent<CapsuleWakeEffect>() : null;
            if (effect != null) effect.Open();
            else OpenCapsule(capsule);
            yield return new WaitForSeconds(0.18f);

            var pose = _wakePoses.Find(p => p.PlayerName == name);
            if (pose == null) { SetPlayerVisible(name, true); yield break; }
            for (var i = 0; i < pose.Sprites.Length; i++)
            {
                var color = pose.Colors[i];
                color.a = 0f;
                pose.Sprites[i].color = color;
            }
            SetPlayerVisible(name, true);
            var animator = pose.Visual.GetComponent<Animator>();
            if (animator != null && animator.runtimeAnimatorController != null)
            {
                animator.Play("Land", 0, 0f);
                animator.Update(0f);
            }
            var startPosition = pose.Position + new Vector3(-0.45f, 0.16f, 0f);
            var startRotation = pose.Rotation * Quaternion.Euler(0f, 0f, -5f);

            const float duration = 1.05f;
            for (var time = 0f; time < duration; time += Time.deltaTime)
            {
                var progress = Ease(time / duration);
                pose.Visual.localPosition = Vector3.Lerp(startPosition, pose.Position, progress);
                pose.Visual.localRotation = Quaternion.Slerp(startRotation, pose.Rotation, progress);
                pose.Visual.localScale = Vector3.Lerp(pose.Scale * 0.88f, pose.Scale, progress);
                var opacity = Mathf.Clamp01(time / 0.23f);
                for (var i = 0; i < pose.Sprites.Length; i++)
                {
                    var color = pose.Colors[i];
                    color.a *= opacity;
                    pose.Sprites[i].color = color;
                }
                yield return null;
            }
            RestoreWakePose(pose);
            _wakePoses.Remove(pose);
        }

        void RestoreWakePoses()
        {
            foreach (var pose in _wakePoses) RestoreWakePose(pose);
            _wakePoses.Clear();
        }

        static void RestoreWakePose(WakePose pose)
        {
            pose.Visual.localPosition = pose.Position;
            pose.Visual.localRotation = pose.Rotation;
            pose.Visual.localScale = pose.Scale;
            for (var i = 0; i < pose.Sprites.Length; i++) pose.Sprites[i].color = pose.Colors[i];
            if (pose.Driver != null) pose.Driver.enabled = pose.DriverWasEnabled;
        }

        static void OpenCapsule(SpriteRenderer capsule)
        {
            if (capsule == null) return;
            var c = capsule.color;
            capsule.color = new Color(c.r * 0.4f, c.g * 0.4f, c.b * 0.4f, 0.6f);
        }

        static void SetPlayerVisible(string name, bool visible)
        {
            foreach (var p in FindObjectsByType<PlayerMotor>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (p.name.StartsWith(name))
                {
                    var visual = p.transform.Find("Visual");
                    if (visual != null) visual.gameObject.SetActive(visible);
                    foreach (var sr in p.GetComponentsInChildren<SpriteRenderer>(true)) sr.enabled = visible;
                }
        }

        static void SetPlayersVisible(bool alex, bool eva)
        {
            SetPlayerVisible("Alex", alex);
            SetPlayerVisible("Eva", eva);
        }

        void PlacePlayersAtExit()
        {
            foreach (var p in PlayerMotor.Active)
            {
                var pos = p.name.StartsWith("Alex") ? alexExitPosition : evaExitPosition;
                p.SetHorizontalLimits(float.NegativeInfinity, float.PositiveInfinity);
                p.Body.linearVelocity = Vector2.zero;
                p.Body.position = pos;
                p.transform.position = pos;
            }
        }

        static void SetSilhouettes(bool on)
        {
            foreach (var p in PlayerMotor.Active)
                foreach (var sr in p.GetComponentsInChildren<SpriteRenderer>(true))
                    sr.color = on ? new Color(0.08f, 0.08f, 0.1f) : Color.white;
        }

        IEnumerator RampLight(float duration)
        {
            exteriorLight.enabled = true;
            for (var t = 0f; t < duration; t += Time.deltaTime)
            {
                exteriorLight.intensity = Mathf.Lerp(0f, exteriorLightIntensity, t / duration);
                yield return null;
            }
            exteriorLight.intensity = exteriorLightIntensity;
        }
    }
}
