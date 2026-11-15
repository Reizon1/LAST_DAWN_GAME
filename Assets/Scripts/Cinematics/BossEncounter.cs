using System.Collections;
using LastDawn.Core;
using LastDawn.Enemies;
using LastDawn.Player;
using LastDawn.UI;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastDawn.Cinematics
{
    /// <summary>
    /// Presentación, combate y cierre contra Alfa (Nivel 2, sector 6):
    /// - Al abrirse el cofre se pausa brevemente el control y la cámara encuadra la arena; suenan rugido y música de jefe.
    /// - Empieza el combate: se devuelve el control y aparece la barra de vida de Alfa.
    /// - Al transformarse: rugido y temblor.
    /// - Derrota: termina DEATH, fundido, título de cierre, se guarda el progreso y se vuelve al menú.
    /// </summary>
    public class BossEncounter : MonoBehaviour
    {
        public const string ClosingTitle = "LA CIUDAD MUERTA — HACIA LA ZONA CONTAMINADA";

        [SerializeField] AlphaBoss boss;
        [SerializeField] GameObject bossBar;
        [SerializeField] CinemachineImpulseSource impulse;
        [SerializeField] ScreenFader fader;
        [SerializeField] ChapterTitle title;
        [SerializeField] GameObject hud;
        [SerializeField] LevelCompletion completion;
        [Tooltip("Espera tras la muerte de Alfa antes del fundido (s).")]
        [SerializeField] float deathHold = 2.2f;
        [SerializeField] float titleTime = 4f;

        bool _locked;

        public bool Ended { get; private set; }

        public void Configure(AlphaBoss alpha, GameObject healthBar, CinemachineImpulseSource impulseSource, ScreenFader screenFader,
            ChapterTitle chapterTitle, GameObject hudRoot, LevelCompletion levelCompletion)
        {
            boss = alpha;
            bossBar = healthBar;
            impulse = impulseSource;
            fader = screenFader;
            title = chapterTitle;
            hud = hudRoot;
            completion = levelCompletion;
        }

        void Awake()
        {
            if (bossBar != null) bossBar.SetActive(false);
        }

        void OnEnable()
        {
            if (boss == null) return;
            boss.OpeningStarted += OnOpening;
            boss.FightBegan += OnFight;
            boss.TransformStarted += OnTransform;
            boss.Defeated += OnDefeated;
        }

        void OnDisable()
        {
            if (boss == null) return;
            boss.OpeningStarted -= OnOpening;
            boss.FightBegan -= OnFight;
            boss.TransformStarted -= OnTransform;
            boss.Defeated -= OnDefeated;
        }

        void OnOpening()
        {
            Lock(true);
            LastDawn.Audio.AudioManager.Play("alpha_roar");
            LastDawn.Audio.AudioManager.PlayMusic("music_boss");
            if (impulse != null) impulse.GenerateImpulse(0.5f);
            ScreenMessage.Show("ALFA", 2f);
        }

        void OnFight()
        {
            Lock(false);
            if (bossBar != null) bossBar.SetActive(true);
        }

        void OnTransform()
        {
            LastDawn.Audio.AudioManager.Play("alpha_roar");
            if (impulse != null) impulse.GenerateImpulse(0.9f);
        }

        void OnDefeated()
        {
            if (Ended) return;
            Ended = true;
            StartCoroutine(Ending());
        }

        IEnumerator Ending()
        {
            LastDawn.Audio.AudioManager.Play("alpha_roar");
            yield return new WaitForSeconds(deathHold);
            Lock(true);
            if (bossBar != null) bossBar.SetActive(false);
            if (hud != null) hud.SetActive(false);
            LastDawn.Audio.AudioManager.PlayMusic("music_reveal");
            if (fader != null) fader.Fade(0f, 1f, 1.5f);
            yield return new WaitForSeconds(1.6f);
            if (title != null) title.Show(ClosingTitle, 1.2f);
            if (completion != null) completion.Complete();
            yield return new WaitForSeconds(titleTime);
            SceneManager.LoadScene(SceneNames.MainMenu);
        }

        void Lock(bool value)
        {
            if (_locked == value) return;
            _locked = value;
            foreach (var p in PlayerMotor.Active)
            {
                p.SetControlLocked(value);
                if (value) p.Body.linearVelocity = new Vector2(0f, p.Body.linearVelocity.y);
            }
            var menus = FindFirstObjectByType<GameMenus>();
            if (menus != null) menus.PauseBlocked = value;
        }
    }
}
