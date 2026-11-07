using System;
using System.Collections;
using LastDawn.Config;
using LastDawn.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastDawn.Core
{
    /// <summary>
    /// Flujo del nivel: si cualquiera de los dos muere o cae a un abismo, el nivel se reinicia completo (sin checkpoints).
    /// Si hay una pantalla de reintento suscrita a <see cref="Defeated"/>, ella decide; si no, se reinicia solo.
    /// </summary>
    public class LevelFlow : MonoBehaviour
    {
        [SerializeField] LevelFlowConfig config;

        /// <summary>Se lanza tras la espera de derrota. Devolver true en algún suscriptor = lo gestiona la interfaz.</summary>
        public event Func<bool> Defeated;
        public event Action DefeatStarted;

        public static LevelFlow Instance { get; private set; }
        public bool IsDefeated { get; private set; }

        /// <summary>Acción de reinicio; por defecto recarga la escena activa. Sustituible en tests.</summary>
        public Action RestartAction;

        public void Configure(LevelFlowConfig flowConfig) => config = flowConfig;

        void Awake()
        {
            Instance = this;
            RestartAction ??= ReloadActiveScene;
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void OnEnable() => PlayerDeath.AnyPlayerDied += OnPlayerDied;
        void OnDisable() => PlayerDeath.AnyPlayerDied -= OnPlayerDied;

        void OnPlayerDied(PlayerDeath _)
        {
            if (IsDefeated) return;
            IsDefeated = true;
            DefeatStarted?.Invoke();
            StartCoroutine(DefeatSequence());
        }

        IEnumerator DefeatSequence()
        {
            yield return new WaitForSeconds(config != null ? config.defeatDelay : 1.5f);
            var handled = false;
            if (Defeated != null)
                foreach (Func<bool> handler in Defeated.GetInvocationList())
                    handled |= handler();
            if (!handled) Restart();
        }

        /// <summary>Reinicia el nivel completo.</summary>
        public void Restart()
        {
            Time.timeScale = 1f;
            RestartAction?.Invoke();
        }

        public static void ReloadActiveScene()
        {
            var scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.buildIndex >= 0 ? scene.buildIndex : 0);
        }
    }
}
