using LastDawn.Combat;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Enemies
{
    /// <summary>Small forest enemy driven by the supplied walk/fly, attack and dying sequences.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Health), typeof(Collider2D))]
    public sealed class ForestEnemy : MonoBehaviour
    {
        [SerializeField] bool flying;
        [SerializeField] float detectionRange = 6f;
        [SerializeField] float moveSpeed = 2.4f;
        [SerializeField] float attackDamage = 9f;
        [SerializeField] float attackInterval = 1.8f;
        [SerializeField] float attackRange = 0.9f;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer sprite;

        Rigidbody2D _body;
        Health _health;
        Collider2D _collider;
        PlayerMotor _target;
        Vector2 _home;
        float _stateTime;
        float _nextAttack;
        bool _attacking;
        bool _dead;
        bool _hit;

        public bool Flying => flying;

        public void Configure(bool isFlying, float health, float speed, float damage, float interval,
            Animator animation, SpriteRenderer visual)
        {
            flying = isFlying;
            moveSpeed = speed;
            attackDamage = damage;
            attackInterval = interval;
            animator = animation;
            sprite = visual;
            GetComponent<Health>().Configure(Team.Enemies, health, 0f);
        }

        void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _health = GetComponent<Health>();
            _collider = GetComponent<Collider2D>();
            _home = _body.position;
            _body.gravityScale = flying ? 0f : 3f;
            _body.freezeRotation = true;
        }

        void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _health.Died += OnDied;
        }

        void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _health.Died -= OnDied;
        }

        void FixedUpdate()
        {
            if (_dead) return;
            var dt = Time.fixedDeltaTime;
            _stateTime += dt;
            if (!Valid(_target) || Mathf.Abs(_target.transform.position.x - transform.position.x) > detectionRange * 1.6f)
                _target = FindTarget();

            if (_attacking)
            {
                AttackStep();
                return;
            }

            if (_target == null)
            {
                if (flying)
                {
                    var patrol = _home + new Vector2(Mathf.Sin(Time.time * 0.8f) * 1.2f,
                        Mathf.Sin(Time.time * 1.6f) * 0.22f);
                    Seek(patrol, moveSpeed * 0.55f);
                    Play("Move");
                }
                else
                {
                    _body.linearVelocity = new Vector2(0f, _body.linearVelocity.y);
                    Play("Idle");
                }
                return;
            }

            var delta = (Vector2)_target.transform.position - _body.position;
            if (Mathf.Abs(delta.x) > 0.1f && sprite != null) sprite.flipX = delta.x < 0f;
            if (Time.time >= _nextAttack && Mathf.Abs(delta.x) < attackRange + (flying ? 0.8f : 0f) &&
                Mathf.Abs(delta.y) < (flying ? 2.7f : 1.1f))
            {
                _attacking = true;
                _stateTime = 0f;
                _hit = false;
                Play("Attack", true);
                return;
            }

            if (flying)
            {
                var hover = (Vector2)_target.transform.position + new Vector2(delta.x > 0 ? -1.1f : 1.1f, 2.2f);
                Seek(hover, moveSpeed);
            }
            else
            {
                var direction = Mathf.Sign(delta.x);
                var ahead = _body.position + new Vector2(direction * 0.7f, 0.2f);
                var safe = Physics2D.Raycast(ahead, Vector2.down, 1.5f, Layer.Mask(Layer.Ground)).collider != null;
                _body.linearVelocity = new Vector2(safe && Mathf.Abs(delta.y) < 1.5f ? direction * moveSpeed : 0f,
                    _body.linearVelocity.y);
            }
            Play("Move");
        }

        void AttackStep()
        {
            var velocity = _body.linearVelocity;
            _body.linearVelocity = flying ? Vector2.zero : new Vector2(0f, velocity.y);
            if (_stateTime >= 0.3f && !_hit && Valid(_target))
            {
                var chest = (Vector2)_target.transform.position + Vector2.up * 0.8f;
                if (flying) Seek(chest, moveSpeed * 2f);
                // Desde el centro del cuerpo (collider), no desde el pivote: el pivote de los de suelo está en los pies
                // y quedaba fuera de alcance del pecho del jugador aunque estuvieran pegados.
                if (Vector2.Distance(_collider.bounds.center, chest) < (flying ? 0.95f : 1.25f))
                {
                    _hit = true;
                    _target.GetComponent<Health>()?.TakeDamage(
                        new DamageInfo(attackDamage, Team.Enemies, transform.position));
                }
            }
            if (_stateTime < 0.95f) return;
            _attacking = false;
            _nextAttack = Time.time + attackInterval;
            Play("Move", true);
        }

        void Seek(Vector2 destination, float speed)
        {
            var delta = destination - _body.position;
            _body.linearVelocity = delta.sqrMagnitude < 0.04f ? Vector2.zero :
                delta.normalized * Mathf.Min(speed, delta.magnitude / Time.fixedDeltaTime);
        }

        void Play(string state, bool restart = false)
        {
            if (animator == null || animator.runtimeAnimatorController == null) return;
            if (restart || !animator.GetCurrentAnimatorStateInfo(0).IsName(state)) animator.Play(state, 0, 0f);
        }

        PlayerMotor FindTarget()
        {
            PlayerMotor nearest = null;
            var distance = detectionRange;
            foreach (var player in PlayerMotor.Active)
            {
                if (!Valid(player)) continue;
                var dx = Mathf.Abs(player.transform.position.x - transform.position.x);
                var dy = Mathf.Abs(player.transform.position.y - transform.position.y);
                if (dx >= distance || dy > (flying ? 5f : 1.4f)) continue;
                nearest = player;
                distance = dx;
            }
            return nearest;
        }

        static bool Valid(PlayerMotor player) => player != null && player.isActiveAndEnabled &&
            player.GetComponent<Health>() is { IsDead: false };

        void OnDamaged(DamageInfo _)
        {
            if (_dead) return;
            _target = FindTarget();
        }

        void OnDied(Health _)
        {
            _dead = true;
            _collider.enabled = false;
            _body.linearVelocity = Vector2.zero;
            _body.bodyType = RigidbodyType2D.Kinematic;
            Play("Die", true);
            Destroy(gameObject, 1.3f);
        }
    }
}
