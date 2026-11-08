using UnityEngine;

namespace LastDawn.Combat
{
    /// <summary>Proyectil de plasma: avanza en horizontal, daña al primer enemigo, se destruye contra el escenario o al salir de pantalla.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class PlasmaProjectile : MonoBehaviour
    {
        [SerializeField] SpriteRenderer visual;

        Rigidbody2D _body;
        float _damage;
        float _dieAt;
        Team _team;
        bool _spent;
        bool _launched;

        public float Damage => _damage;

        /// <summary>Punto de impacto de cualquier proyectil (para sonido y efectos).</summary>
        public static event System.Action<Vector3, bool> Impacted;

        void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _body.bodyType = RigidbodyType2D.Kinematic;
            _body.useFullKinematicContacts = true;
            GetComponent<Collider2D>().isTrigger = true;
        }

        public void Launch(int direction, float speed, float damage, float lifetime, Team team)
        {
            _launched = true;
            _damage = damage;
            _team = team;
            _dieAt = Time.time + lifetime;
            _body.linearVelocity = new Vector2(direction * speed, 0f);
            if (visual != null) visual.flipX = direction < 0;
        }

        void Update()
        {
            if (!_launched) return;
            if (Time.time >= _dieAt || IsOffScreen()) Destroy(gameObject);
        }

        bool IsOffScreen()
        {
            var cam = Camera.main;
            if (cam == null || !cam.orthographic) return false;
            var half = cam.orthographicSize * cam.aspect + 0.5f;
            var dx = Mathf.Abs(transform.position.x - cam.transform.position.x);
            return dx > half;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (_spent || !_launched) return;
            if (other.gameObject.layer == Layer.Ground)
            {
                _spent = true;
                Impacted?.Invoke(transform.position, false);
                Destroy(gameObject);
                return;
            }
            var target = other.GetComponentInParent<IDamageable>();
            if (target == null || target.Team == _team || target.IsDead) return;
            target.TakeDamage(new DamageInfo(_damage, _team, transform.position));
            _spent = true;
            Impacted?.Invoke(transform.position, true);
            Destroy(gameObject);
        }
    }
}
