using LastDawn.Animation;
using LastDawn.Combat;
using LastDawn.Enemies;
using LastDawn.Environment;
using LastDawn.Hazards;
using LastDawn.Interaction;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Audio
{
    /// <summary>
    /// Conecta los eventos del juego con el audio sin que la lógica dependa del sonido.
    /// Se suscribe al empezar la escena (incluidos los enemigos todavía inactivos).
    /// </summary>
    public class GameAudioHooks : MonoBehaviour
    {
        [SerializeField] string levelMusic = "music_bunker";
        [SerializeField] string collapseMusic = "music_collapse";

        float _lastTick;

        void Start()
        {
            AudioManager.PlayMusic(levelMusic);
            const FindObjectsInactive all = FindObjectsInactive.Include;
            const FindObjectsSortMode none = FindObjectsSortMode.None;

            foreach (var m in FindObjectsByType<PlayerMotor>(all, none))
            {
                var motor = m;
                motor.Jumped += () => AudioManager.Play("jump", motor.transform.position);
                var health = motor.GetComponent<Health>();
                health.Damaged += _ => { if (!health.IsDead) AudioManager.Play("player_hurt", motor.transform.position); };
                health.Died += _ => AudioManager.Play("player_death", motor.transform.position);
                var pistol = motor.GetComponent<PlasmaPistol>();
                if (pistol != null) pistol.Fired += () => AudioManager.Play("plasma_shot", motor.transform.position);
                var katana = motor.GetComponent<KatanaAttack>();
                if (katana != null) katana.Slashed += _ => AudioManager.Play("katana_slash", motor.transform.position);
                var relay = motor.GetComponentInChildren<AnimationEventRelay>(true);
                if (relay != null)
                {
                    relay.Footstep += () => AudioManager.Play("footstep", motor.transform.position);
                    relay.Land += () => AudioManager.Play("land", motor.transform.position);
                }
            }

            foreach (var e in FindObjectsByType<EnemyBrain>(all, none))
            {
                var brain = e;
                var isRat = brain.Config != null && brain.Config.lungeSpeed <= 0f;
                // Sonidos propios del enemigo (Slime, Nivel 2) o, si no tiene, los de la rata o la cucaracha.
                var strike = brain.Config != null && !string.IsNullOrEmpty(brain.Config.strikeSound) ? brain.Config.strikeSound : isRat ? "rat_bite" : "hit_flesh";
                var attack = brain.Config != null && !string.IsNullOrEmpty(brain.Config.attackSound) ? brain.Config.attackSound : isRat ? "" : "roach_charge";
                brain.Struck += () => AudioManager.Play(strike, brain.transform.position);
                brain.StateChanged += s => { if (s == EnemyState.Attack && attack.Length > 0) AudioManager.Play(attack, brain.transform.position); };
                var h = brain.GetComponent<Health>();
                h.Damaged += _ => AudioManager.Play(h.IsDead ? "enemy_death" : "enemy_hurt", brain.transform.position);
            }

            PlasmaProjectile.Impacted += OnImpact;

            foreach (var i in FindObjectsByType<Interactable>(all, none))
            {
                var it = i;
                var isTerminal = it.GetComponent<TerminalMessage>() != null;
                it.Interacted += _ => AudioManager.Play(isTerminal ? "terminal_text" : "interact_beep", it.transform.position);
            }
            foreach (var c in FindObjectsByType<CoopHoldInteraction>(all, none))
            {
                var coop = c;
                coop.ProgressChanged += k =>
                {
                    if (k > 0f && Time.time - _lastTick > 0.5f) { _lastTick = Time.time; AudioManager.Play("coop_tick"); }
                };
                coop.Completed += () => AudioManager.Play("coop_complete");
            }
            foreach (var d in FindObjectsByType<SlidingDoor>(all, none))
            {
                var door = d;
                door.OpeningStarted += () => AudioManager.Play("door_heavy", door.transform.position);
            }
            // Puzle del contrapeso (sección 6): solo sonidos que ya existen.
            foreach (var cw in FindObjectsByType<CounterweightPuzzle>(all, none))
            {
                var puzzle = cw;
                var plate = puzzle.Plate != null ? puzzle.Plate.position : puzzle.transform.position;
                var lever = puzzle.Lever != null ? puzzle.Lever.transform.position : puzzle.transform.position;
                puzzle.PlateChanged += pressed => AudioManager.Play(pressed ? "elevator_clunk" : "interact_beep", plate, pressed ? 0.5f : 0.4f);
                puzzle.LeverDenied += () => AudioManager.Play("ui_back", lever);
                puzzle.StateChanged += s =>
                {
                    if (s == CounterweightState.LeverPulled) AudioManager.Play("elevator_clunk", lever); // las cadenas se tensan
                    if (s == CounterweightState.Completed) AudioManager.Play("coop_complete");
                };
                puzzle.WarningBeep += () => AudioManager.Play("coop_tick");
            }
            foreach (var bd in FindObjectsByType<BlastDoor>(all, none))
            {
                var door = bd;
                door.StartedMoving += () => { AudioManager.Play("door_heavy", door.transform.position); AudioManager.Play("rumble", door.transform.position, 0.5f); };
                door.FullyClosed += () => AudioManager.Play("debris_crash", door.transform.position, 0.5f);
            }
            foreach (var cab in FindObjectsByType<ElevatorCabin>(all, none))
            {
                cab.Started += () => { AudioManager.Play("elevator_clunk"); AudioManager.StartLoop("elevator", "elevator_hum"); AudioManager.StopLoop("alarm"); };
                cab.Arrived += () => { AudioManager.StopLoop("elevator"); AudioManager.Play("elevator_clunk"); AudioManager.PlayMusic(levelMusic); };
            }
            foreach (var a in FindObjectsByType<CollapseAlarm>(all, none))
                a.Started += () => { AudioManager.StartLoop("alarm", "alarm"); AudioManager.Play("rumble"); AudioManager.PlayMusic(collapseMusic); };
            foreach (var f in FindObjectsByType<FallingHazard>(all, none))
            {
                f.WarningStarted += hz => AudioManager.Play("rumble", hz.transform.position, 0.6f);
                f.Landed += hz => AudioManager.Play("debris_crash", hz.transform.position);
            }
            foreach (var p in FindObjectsByType<BreakingPlatform>(all, none))
                p.Broke += bp => AudioManager.Play("platform_crack", bp.transform.position);
            foreach (var v in FindObjectsByType<SteamVent>(all, none))
                v.Burst += sv => AudioManager.Play("steam_hiss", sv.transform.position, sv.DealsDamage ? 1f : 0.4f);
        }

        void OnDestroy() => PlasmaProjectile.Impacted -= OnImpact;

        static void OnImpact(Vector3 position, bool hitTarget) =>
            AudioManager.Play(hitTarget ? "plasma_impact" : "spark", position, hitTarget ? 1f : 0.6f);
    }
}
