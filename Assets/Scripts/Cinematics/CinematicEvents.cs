using System.Collections;
using System.Collections.Generic;
using LastDawn.Core;
using LastDawn.Environment;
using LastDawn.Player;
using LastDawn.UI;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace LastDawn.Cinematics
{
    /// <summary>
    /// Receptor de los marcadores de las cinemáticas (despertar y salida a la superficie). Bloquea el control
    /// mientras el director reproduce y lo devuelve al terminar. Las cinemáticas no se pueden saltar (PENDIENTE).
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

        public bool IsPlaying => _director != null && _director.state == PlayState.Playing;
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
            _director.played += _ => Lock(true);
            _director.stopped += _ => Lock(false);
        }

        void Start()
        {
            // playOnAwake puede haber arrancado antes de suscribirse.
            if (_director.state == PlayState.Playing) Lock(true);
        }

        void Lock(bool value)
        {
            if (_locked == value) return;
            _locked = value;
            foreach (var p in PlayerMotor.Active) p.SetControlLocked(value);
            var menus = FindFirstObjectByType<GameMenus>();
            if (menus != null) menus.PauseBlocked = value;
        }

        /// <summary>Termina la cinemática al instante (solo pruebas automáticas; saltar cinemáticas está PENDIENTE).</summary>
        public void FinishImmediatelyForTests()
        {
            if (_director.playableAsset == null) return;
            _director.time = _director.duration;
            _director.Evaluate();
            _director.Stop();
            Lock(false);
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
                case "TerminalInfo": ScreenMessage.Show(LastDawn.Interaction.TerminalTexts.Project, Mathf.Max(1f, m.Value)); break;
                case "OpenCapsuleAlex": OpenCapsule(capsuleAlex); SetPlayerVisible("Alex", true); break;
                case "OpenCapsuleEva": OpenCapsule(capsuleEva); SetPlayerVisible("Eva", true); break;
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

        static void OpenCapsule(SpriteRenderer capsule)
        {
            if (capsule == null) return;
            var c = capsule.color;
            capsule.color = new Color(c.r * 0.4f, c.g * 0.4f, c.b * 0.4f, 0.6f);
        }

        static void SetPlayerVisible(string name, bool visible)
        {
            foreach (var p in PlayerMotor.Active)
                if (p.name.StartsWith(name))
                    foreach (var sr in p.GetComponentsInChildren<SpriteRenderer>(true)) sr.enabled = visible;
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
