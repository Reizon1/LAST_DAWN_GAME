using LastDawn.Enemies;
using LastDawn.Player;
using LastDawn.UI;
using Unity.Cinemachine;
using UnityEngine;

namespace LastDawn.Cinematics
{
    /// <summary>
    /// Combate contra El Padre de los Gusanos (final del Nivel 3):
    /// - Cuando Alex y Eva han entrado en la arena se cierra la entrada, la cámara encuadra la arena fija y el jefe
    ///   sale del suelo.
    /// - Al terminar de emerger aparece la barra de vida.
    /// - Derrotado: la barra se oculta; cuando termina de retirarse se libera la cámara, se abre la entrada y se
    ///   activa la meta del nivel (la progresión existente: «NIVEL 3 SUPERADO»).
    /// Si muere un jugador, el nivel se recarga entero (<see cref="LastDawn.Core.LevelFlow"/>) y el combate se reinicia.
    /// </summary>
    public sealed class WormFatherEncounter : MonoBehaviour
    {
        public const string BossName = "THE FATHER OF WORMS";

        [SerializeField] WormFatherBoss boss;
        [Tooltip("Ambos jugadores a la derecha de esta x: empieza el combate.")]
        [SerializeField] float triggerX;
        [Tooltip("Muro invisible que cierra la entrada durante el combate.")]
        [SerializeField] GameObject gate;
        [Tooltip("Cámara fija de la arena (sube de prioridad durante el combate).")]
        [SerializeField] CinemachineCamera arenaCamera;
        [SerializeField] int activePriority = 30;
        [SerializeField] GameObject bossBar;
        [Tooltip("Meta del nivel: se activa cuando el jefe se ha ido.")]
        [SerializeField] GameObject finish;
        [SerializeField] string levelMusic = "music_dead_forest_loop";

        public bool Started { get; private set; }
        public bool Finished { get; private set; }

        public void Configure(WormFatherBoss wormFather, float startX, GameObject gateWall, CinemachineCamera camera,
            GameObject healthBar, GameObject levelFinish)
        {
            boss = wormFather;
            triggerX = startX;
            gate = gateWall;
            arenaCamera = camera;
            bossBar = healthBar;
            finish = levelFinish;
        }

        void Awake()
        {
            if (gate != null) gate.SetActive(false);
            if (bossBar != null) bossBar.SetActive(false);
            if (finish != null) finish.SetActive(false);
            if (arenaCamera != null) arenaCamera.Priority = 0;
            if (boss != null) boss.gameObject.SetActive(false);
        }

        void OnEnable()
        {
            if (boss == null) return;
            boss.FightBegan += OnFight;
            boss.DefeatStarted += OnDefeat;
            boss.Left += OnLeft;
        }

        void OnDisable()
        {
            if (boss == null) return;
            boss.FightBegan -= OnFight;
            boss.DefeatStarted -= OnDefeat;
            boss.Left -= OnLeft;
        }

        void FixedUpdate()
        {
            if (Started || boss == null) return;
            var inside = 0;
            foreach (var p in PlayerMotor.Active)
                if (p.transform.position.x >= triggerX) inside++;
            if (inside < 2) return;
            Begin();
        }

        /// <summary>Empieza el combate (también para pruebas).</summary>
        public void Begin()
        {
            if (Started) return;
            Started = true;
            if (gate != null) gate.SetActive(true);
            if (arenaCamera != null) arenaCamera.Priority = activePriority;
            LastDawn.Audio.AudioManager.PlayMusic("music_boss");
            ScreenMessage.Show(BossName, 2.5f);
            boss.Emerge();
        }

        void OnFight()
        {
            if (bossBar != null) bossBar.SetActive(true);
        }

        void OnDefeat()
        {
            if (bossBar != null) bossBar.SetActive(false);
            LastDawn.Audio.AudioManager.PlayMusic(levelMusic);
        }

        void OnLeft()
        {
            Finished = true;
            if (arenaCamera != null) arenaCamera.Priority = 0;
            if (gate != null) gate.SetActive(false);
            if (finish != null)
            {
                finish.SetActive(true);
                finish.GetComponent<LastDawn.Environment.ForestLevelFinish>()?.BeginTransition();
            }
        }
    }
}
