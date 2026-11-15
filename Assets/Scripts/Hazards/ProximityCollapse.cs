using LastDawn.Config;
using LastDawn.Interaction;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Hazards
{
    public enum CollapseState
    {
        Standing,
        Warning,
        Collapsing,
        Collapsed
    }

    /// <summary>
    /// Derrumbe por proximidad (Nivel 2, sector 3): cuando un protagonista se acerca, la estructura avisa (grietas,
    /// piedras, temblor y crujidos) y colapsa hacia su posición final, cambiando el camino. No hace daño: mientras cae
    /// su colisionador está desactivado y al terminar no atrapa a nadie (se aparta a quien esté dentro).
    /// </summary>
    public class ProximityCollapse : MonoBehaviour
    {
        [SerializeField] CityHazardConfig config;
        [SerializeField] DrivenMotion motion;
        [SerializeField] Collider2D solid;
        [SerializeField] StructureWarning warning;

        float _time;

        public CollapseState State { get; private set; } = CollapseState.Standing;
        public event System.Action<ProximityCollapse> Collapsed;

        public void Configure(CityHazardConfig hazardConfig, DrivenMotion drivenMotion, Collider2D solidCollider, StructureWarning structureWarning)
        {
            config = hazardConfig;
            motion = drivenMotion;
            solid = solidCollider;
            warning = structureWarning;
        }

        void Start() => motion?.SetProgress(0f);

        public void Trigger()
        {
            if (State != CollapseState.Standing) return;
            State = CollapseState.Warning;
            _time = 0f;
            warning?.SetActive(true);
        }

        void Update()
        {
            if (config == null) return;
            switch (State)
            {
                case CollapseState.Standing:
                    foreach (var p in PlayerMotor.Active)
                        if (Mathf.Abs(p.transform.position.x - transform.position.x) <= config.proximityRange) { Trigger(); break; }
                    break;
                case CollapseState.Warning:
                    _time += Time.deltaTime;
                    if (_time >= config.proximityWarning)
                    {
                        warning?.SetActive(false);
                        warning?.KeepCracks(true);
                        if (solid != null) solid.enabled = false;
                        State = CollapseState.Collapsing;
                        _time = 0f;
                        LastDawn.Audio.AudioManager.Play("rumble", transform.position);
                    }
                    break;
                case CollapseState.Collapsing:
                    _time += Time.deltaTime;
                    var t = Mathf.Clamp01(_time / config.proximityFallTime);
                    motion?.SetProgress(t * t);
                    if (t >= 1f) Finish();
                    break;
            }
        }

        void Finish()
        {
            State = CollapseState.Collapsed;
            LastDawn.Audio.AudioManager.Play("debris_crash", transform.position);
            LastDawn.VFX.VfxSpawner.Play(LastDawn.VFX.VfxKind.Dust, solid != null ? solid.bounds.center : transform.position);
            if (solid != null)
            {
                solid.enabled = true;
                // Nadie queda dentro de los restos: se coloca encima.
                var b = solid.bounds;
                foreach (var p in PlayerMotor.Active)
                    if (b.Contains(new Vector3(p.transform.position.x, p.transform.position.y + 0.5f, b.center.z)))
                        p.Body.position = new Vector2(p.Body.position.x, b.max.y + 0.05f);
            }
            Collapsed?.Invoke(this);
        }
    }
}
