using LastDawn.Player;
using LastDawn.UI;
using Unity.Cinemachine;
using UnityEngine;

namespace LastDawn.Hazards
{
    /// <summary>Inicio del colapso: al entrar en la sección 5, la terminal avisa y empiezan las vibraciones.</summary>
    public class CollapseAlarm : MonoBehaviour
    {
        public const string Warning = "INTEGRIDAD ESTRUCTURAL COMPROMETIDA.";

        [SerializeField] float triggerX;
        [SerializeField] float messageDuration = 3f;
        [SerializeField] CinemachineImpulseSource impulse;
        [SerializeField] float rumbleInterval = 4f;
        [SerializeField] float rumbleForce = 0.15f;
        [SerializeField] float endX;

        float _nextRumble;

        public bool Triggered { get; private set; }
        public event System.Action Started;

        public void Configure(float startX, float stopX, CinemachineImpulseSource impulseSource)
        {
            triggerX = startX;
            endX = stopX;
            impulse = impulseSource;
        }

        void Update()
        {
            var anyInside = false;
            foreach (var p in PlayerMotor.Active)
            {
                var x = p.transform.position.x;
                if (x >= triggerX && x <= endX) anyInside = true;
            }
            if (!Triggered && anyInside)
            {
                Triggered = true;
                Started?.Invoke();
                ScreenMessage.Show(Warning, messageDuration);
                Rumble(rumbleForce * 2f);
            }
            if (Triggered && anyInside && Time.time >= _nextRumble) Rumble(rumbleForce);
        }

        void Rumble(float force)
        {
            _nextRumble = Time.time + rumbleInterval * Random.Range(0.7f, 1.3f);
            if (impulse != null) impulse.GenerateImpulse(force);
        }
    }
}
