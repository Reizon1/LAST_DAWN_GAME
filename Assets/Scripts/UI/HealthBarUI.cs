using LastDawn.Combat;
using LastDawn.Player;
using UnityEngine;
using UnityEngine.UI;

namespace LastDawn.UI
{
    /// <summary>Barra de vida del HUD: ajusta el ancho del relleno según la vida actual.</summary>
    public class HealthBarUI : MonoBehaviour
    {
        [SerializeField] Health health;
        [SerializeField] RectTransform fill;
        [Tooltip("La barra de Eva se vacía hacia la derecha (está en la esquina derecha).")]
        [SerializeField] bool rightAligned;
        bool _pixelHud;
        RawImage[] _hearts;
        Texture2D _heartFull;
        Texture2D _heartEmpty;

        public float Shown { get; private set; } = 1f;

        public void Configure(Health target, RectTransform fillRect, bool alignRight)
        {
            health = target;
            fill = fillRect;
            rightAligned = alignRight;
        }

        void Awake()
        {
            var frameArt = Resources.Load<Texture2D>("HUD/hud_bar_frame");
            var fillArt = Resources.Load<Texture2D>("HUD/hud_bar_fill_orange");
            var isAlex = name.Contains("Alex");
            var portraitArt = Resources.Load<Texture2D>(isAlex ? "HUD/alex_icon" : "HUD/eva_icon");
            if (frameArt == null || fillArt == null || portraitArt == null) return;

            foreach (var graphic in GetComponentsInChildren<Graphic>(true)) graphic.enabled = false;
            var root = (RectTransform)transform;
            rightAligned = isAlex;
            root.pivot = isAlex ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
            root.anchorMin = root.anchorMax = isAlex ? Vector2.one : new Vector2(0f, 1f);
            root.anchoredPosition = new Vector2(isAlex ? -8f : 8f, -8f);
            root.sizeDelta = new Vector2(192f, 64f);

            RawImage Art(string objectName, Texture2D texture, Vector2 position, Vector2 size)
            {
                texture.filterMode = FilterMode.Point;
                var item = new GameObject(objectName, typeof(RectTransform), typeof(RawImage));
                item.transform.SetParent(root, false);
                var rect = (RectTransform)item.transform;
                rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
                rect.pivot = new Vector2(0f, 1f);
                rect.anchoredPosition = new Vector2(position.x, -position.y);
                rect.sizeDelta = size;
                var image = item.GetComponent<RawImage>();
                image.texture = texture;
                image.raycastTarget = false;
                return image;
            }

            Art("Frame", frameArt, new Vector2(0, 16), new Vector2(192, 48));
            fill = (RectTransform)Art("OrangeFill", fillArt, new Vector2(43, 44), new Vector2(139, 8)).transform;
            _pixelHud = true;
            Art("Portrait", portraitArt, new Vector2(9, 28), new Vector2(24, 24));
            var label = new GameObject("PlayerName", typeof(RectTransform), typeof(Text));
            label.transform.SetParent(root, false);
            var nameRect = (RectTransform)label.transform;
            nameRect.anchorMin = nameRect.anchorMax = new Vector2(0f, 1f);
            nameRect.pivot = new Vector2(0f, 1f);
            nameRect.anchoredPosition = new Vector2(44, 0);
            nameRect.sizeDelta = new Vector2(130, 21);
            var text = label.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 17;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.text = isAlex ? "ALEX" : "EVA";
            text.raycastTarget = false;

            _heartFull = Resources.Load<Texture2D>("HUD/heart_full");
            _heartEmpty = Resources.Load<Texture2D>("HUD/heart_empty");
            if (_heartFull != null && _heartEmpty != null)
            {
                _hearts = new RawImage[3];
                for (var i = 0; i < _hearts.Length; i++)
                    _hearts[i] = Art("Heart_" + (i + 1), _heartFull,
                        new Vector2(130 + i * 19, 1), new Vector2(16, 16));
            }
        }

        void LateUpdate()
        {
            if (health == null || fill == null) return;
            Shown = Mathf.Clamp01(health.Normalized);
            var lives = health.GetComponent<PlayerLives>();
            if (_hearts != null && lives != null)
                for (var i = 0; i < _hearts.Length; i++)
                    _hearts[i].texture = i < lives.HeartsRemaining ? _heartFull : _heartEmpty;
            if (_pixelHud)
            {
                fill.sizeDelta = new Vector2(139f * Shown, 8f);
                fill.anchoredPosition = new Vector2(rightAligned ? 43f + 139f * (1f - Shown) : 43f, -44f);
                return;
            }
            if (rightAligned)
            {
                fill.anchorMin = new Vector2(1f - Shown, 0f);
                fill.anchorMax = Vector2.one;
            }
            else
            {
                fill.anchorMin = Vector2.zero;
                fill.anchorMax = new Vector2(Shown, 1f);
            }
        }
    }
}
