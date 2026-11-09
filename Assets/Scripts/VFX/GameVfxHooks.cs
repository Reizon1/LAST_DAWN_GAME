using LastDawn.Animation;
using LastDawn.Combat;
using LastDawn.Enemies;
using LastDawn.Environment;
using LastDawn.Hazards;
using LastDawn.Interaction;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.VFX
{
    /// <summary>Conecta los eventos del juego con efectos de partículas y luz (sin acoplar la lógica).</summary>
    public class GameVfxHooks : MonoBehaviour
    {
        static readonly Color Plasma = new Color(0.4f, 0.93f, 0.96f);
        static readonly Color Spark = new Color(1f, 0.75f, 0.35f);

        void Start()
        {
            const FindObjectsInactive all = FindObjectsInactive.Include;
            const FindObjectsSortMode none = FindObjectsSortMode.None;

            foreach (var m in FindObjectsByType<PlayerMotor>(all, none))
            {
                var motor = m;
                var pistol = motor.GetComponent<PlasmaPistol>();
                if (pistol != null)
                    pistol.Fired += () =>
                    {
                        VfxSpawner.Play(VfxKind.Muzzle, pistol.LastMuzzlePosition, motor.Facing);
                        VfxSpawner.Flash(pistol.LastMuzzlePosition, Plasma, 1.6f, 2.5f, 0.08f);
                    };
                var katana = motor.GetComponent<KatanaAttack>();
                if (katana != null)
                    katana.Slashed += _ => VfxSpawner.Play(VfxKind.Slash, katana.HitBox().center, motor.Facing);
                var relay = motor.GetComponentInChildren<AnimationEventRelay>(true);
                if (relay != null)
                {
                    relay.Footstep += () => VfxSpawner.Play(VfxKind.Dust, motor.transform.position);
                    relay.Land += () => VfxSpawner.Play(VfxKind.Dust, motor.transform.position);
                }
                motor.Jumped += () => VfxSpawner.Play(VfxKind.Dust, motor.transform.position);
            }

            foreach (var e in FindObjectsByType<EnemyBrain>(all, none))
            {
                var brain = e;
                var h = brain.GetComponent<Health>();
                h.Damaged += info =>
                {
                    VfxSpawner.Play(VfxKind.Sparks, brain.transform.position + Vector3.up * 0.4f);
                    if (h.IsDead) VfxSpawner.Play(VfxKind.Dust, brain.transform.position);
                };
            }

            PlasmaProjectile.Impacted += OnImpact;

            foreach (var f in FindObjectsByType<FallingHazard>(all, none))
            {
                f.WarningStarted += hz => VfxSpawner.Play(VfxKind.Dust, hz.transform.position + Vector3.down * 0.2f);
                f.Landed += hz =>
                {
                    VfxSpawner.Play(VfxKind.Debris, hz.transform.position + Vector3.up * 0.3f);
                    VfxSpawner.Play(VfxKind.Dust, hz.transform.position);
                };
            }
            foreach (var p in FindObjectsByType<BreakingPlatform>(all, none))
                p.Broke += bp => VfxSpawner.Play(VfxKind.Debris, bp.transform.position);
            foreach (var v in FindObjectsByType<SteamVent>(all, none))
                v.Burst += sv => VfxSpawner.Play(VfxKind.Steam, sv.transform.position + Vector3.up * 0.4f, 1, 1.4f);
            // Puerta blindada: polvo en la base al moverse y al cerrarse; chispas en la polea al tensarse las cadenas.
            foreach (var bd in FindObjectsByType<BlastDoor>(all, none))
            {
                var door = bd;
                var b = door.GetComponent<Collider2D>() != null ? door.GetComponent<Collider2D>().bounds : new Bounds(door.transform.position, Vector3.one);
                var basePos = new Vector3(b.center.x, b.min.y + 0.1f, 0f);
                door.StartedMoving += () => VfxSpawner.Play(VfxKind.Dust, basePos);
                door.FullyClosed += () => { VfxSpawner.Play(VfxKind.Dust, basePos); VfxSpawner.Play(VfxKind.Debris, basePos + Vector3.up * 0.2f); };
            }
            foreach (var cw in FindObjectsByType<CounterweightPuzzle>(all, none))
            {
                var puzzle = cw;
                var pulley = puzzle.transform.Find("Polea");
                puzzle.StateChanged += s =>
                {
                    if (s == CounterweightState.LeverPulled && pulley != null)
                    {
                        VfxSpawner.Play(VfxKind.Sparks, pulley.position + new Vector3(0.5f, -0.6f, 0f));
                        VfxSpawner.Flash(pulley.position + new Vector3(0.5f, -0.6f, 0f), Spark, 1.2f, 2f, 0.12f);
                    }
                };
            }
            foreach (var cab in FindObjectsByType<ElevatorCabin>(all, none))
            {
                var c = cab;
                c.Arrived += () => VfxSpawner.Play(VfxKind.Sparks, c.transform.position + new Vector3(0.3f, 0.2f, 0f));
            }
        }

        void OnDestroy() => PlasmaProjectile.Impacted -= OnImpact;

        static void OnImpact(Vector3 position, bool hitTarget)
        {
            VfxSpawner.Play(VfxKind.Impact, position);
            VfxSpawner.Play(VfxKind.Sparks, position);
            VfxSpawner.Flash(position, hitTarget ? Plasma : Spark, 1.2f, 2f, 0.12f);
        }
    }
}
