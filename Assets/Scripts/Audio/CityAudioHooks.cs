using LastDawn.Combat;
using LastDawn.Enemies;
using LastDawn.Hazards;
using LastDawn.Interaction;
using LastDawn.VFX;
using UnityEngine;

namespace LastDawn.Audio
{
    /// <summary>
    /// Sonidos y efectos de los elementos propios del Nivel 2 (Bat, Alfa, mecanismos y derrumbes). Los protagonistas y
    /// los Slime (EnemyBrain) ya los conectan <see cref="GameAudioHooks"/> y <see cref="GameVfxHooks"/>.
    /// </summary>
    public class CityAudioHooks : MonoBehaviour
    {
        [Tooltip("Ambiente en bucle de la ciudad (la música la pone GameAudioHooks).")]
        [SerializeField] string ambience = "city_wind";

        void Start()
        {
            const FindObjectsInactive all = FindObjectsInactive.Include;
            const FindObjectsSortMode none = FindObjectsSortMode.None;
            if (!string.IsNullOrEmpty(ambience)) AudioManager.StartLoop("city_ambience", ambience);

            foreach (var b in FindObjectsByType<BatBrain>(all, none))
            {
                var bat = b;
                bat.StateChanged += s =>
                {
                    if (s == BatState.Waking || s == BatState.Diving) AudioManager.Play("bat_screech", bat.transform.position);
                };
                bat.Struck += () => AudioManager.Play("hit_flesh", bat.transform.position);
                Hurt(bat.Health, bat.transform);
            }

            foreach (var a in FindObjectsByType<AlphaBoss>(all, none))
            {
                var alpha = a;
                alpha.StateChanged += s =>
                {
                    if (s == AlphaState.Opening) AudioManager.Play("capsule_open", alpha.transform.position);
                    if (s == AlphaState.Walk) AudioManager.Play("alpha_impact", alpha.transform.position, 0.35f);
                };
                alpha.Attacked += kind => AudioManager.Play(kind > 1f ? "roach_charge" : "alpha_attack", alpha.transform.position);
                alpha.Health.Damaged += _ =>
                {
                    VfxSpawner.Play(VfxKind.Sparks, alpha.transform.position + Vector3.up * 1.4f);
                    AudioManager.Play(alpha.Health.IsDead ? "alpha_roar" : "enemy_hurt", alpha.transform.position, 0.8f);
                };
            }

            foreach (var m in FindObjectsByType<CoopDriveMechanism>(all, none))
            {
                var mech = m;
                var isRamp = mech.name.Contains("Rampa");
                mech.PushingChanged += pushing =>
                {
                    if (pushing) AudioManager.StartLoop("mech_" + mech.GetInstanceID(), isRamp ? "metal_ramp" : "car_push");
                    else AudioManager.StopLoop("mech_" + mech.GetInstanceID());
                };
                mech.Completed += () =>
                {
                    AudioManager.Play("coop_complete");
                    AudioManager.Play(isRamp ? "metal_ramp" : "debris_crash", mech.transform.position);
                    VfxSpawner.Play(VfxKind.Dust, mech.transform.position);
                };
            }

            foreach (var w in FindObjectsByType<WeightCollapsePlatform>(all, none))
                w.Broke += p => VfxSpawner.Play(VfxKind.Debris, p.transform.position);
        }

        static void Hurt(Health h, Transform t)
        {
            h.Damaged += _ =>
            {
                AudioManager.Play(h.IsDead ? "enemy_death" : "enemy_hurt", t.position);
                VfxSpawner.Play(VfxKind.Sparks, t.position);
            };
        }
    }
}
