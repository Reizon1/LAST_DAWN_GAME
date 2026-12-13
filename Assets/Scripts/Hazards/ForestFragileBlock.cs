using System.Collections;
using LastDawn.Audio;
using LastDawn.Player;
using UnityEngine;

namespace LastDawn.Hazards
{
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public class ForestFragileBlock : MonoBehaviour
    {
        [SerializeField] Sprite intact;
        [SerializeField] Sprite cracked;
        [SerializeField] Sprite broken;
        [SerializeField, Min(0.1f)] float collapseDelay = 0.8f;

        BoxCollider2D _collider;
        SpriteRenderer _renderer;
        Coroutine _collapse;

        public bool IsBroken { get; private set; }
        public bool IsCracked => _collapse != null && !IsBroken;

        public void Configure(Sprite intactSprite, Sprite crackedSprite, Sprite brokenSprite, float delay)
        {
            intact = intactSprite;
            cracked = crackedSprite;
            broken = brokenSprite;
            collapseDelay = Mathf.Max(0.1f, delay);
            GetComponent<SpriteRenderer>().sprite = intact;
        }

        void Awake()
        {
            _collider = GetComponent<BoxCollider2D>();
            _renderer = GetComponent<SpriteRenderer>();
            _renderer.sprite = intact;
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (_collapse != null) return;
            var playerCollider = collision.collider.GetComponentInParent<PlayerMotor>() != null
                ? collision.collider
                : collision.otherCollider.GetComponentInParent<PlayerMotor>() != null
                    ? collision.otherCollider
                    : null;
            if (playerCollider != null && playerCollider.bounds.min.y >= _collider.bounds.max.y - 0.2f)
                _collapse = StartCoroutine(Collapse());
        }

        IEnumerator Collapse()
        {
            _renderer.sprite = cracked;
            AudioManager.Play("forest_wood_ground_crack", transform.position);
            yield return new WaitForSeconds(collapseDelay);
            _collider.enabled = false;
            IsBroken = true;
            _renderer.sprite = broken;
            yield return new WaitForSeconds(0.35f);
            _renderer.enabled = false;
        }
    }
}
