using UnityEngine;

namespace LastDawn.Environment
{
    /// <summary>
    /// Una pieza de suelo del bosque. Su posición marca el borde izquierdo de la
    /// superficie; el ancho y la profundidad ajustan juntos arte y colisión.
    /// Con estilo (<see cref="ConfigureStyle"/>) dibuja la cornisa de piedra arriba, el relleno de tierra y raíces
    /// debajo y, en los extremos que dan a un hueco, un borde irregular de 1 u.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(BoxCollider2D))]
    public class ForestGroundSegment : MonoBehaviour
    {
        [SerializeField, Min(1)] int width = 8;
        [SerializeField, Min(2)] int depth = 5;
        [SerializeField] SpriteRenderer surface;
        [SerializeField] SpriteRenderer interior;
        [SerializeField] BoxCollider2D solidCollider;

        [Header("Estilo (arte del Nivel 3)")]
        [SerializeField] bool styled;
        [SerializeField] SpriteRenderer leftEdge;
        [SerializeField] SpriteRenderer rightEdge;
        [Tooltip("Alto (u) de la cornisa de piedra de la superficie.")]
        [SerializeField, Min(0.1f)] float capHeight = 0.6f;
        [Tooltip("Cuánto sobresale (u) la cornisa por encima de la colisión.")]
        [SerializeField] float capLift = 0.06f;
        [SerializeField] bool showLeftEdge;
        [SerializeField] bool showRightEdge;

        public int Width => width;
        public int Depth => depth;
        public float Left => transform.position.x;
        public float Top => transform.position.y;

        public void Configure(Sprite surfaceSprite, Sprite interiorSprite, int newWidth, int newDepth)
        {
            surface = Renderer("Superficie", surfaceSprite, 1);
            interior = Renderer("Interior", interiorSprite, 0);
            solidCollider = GetComponent<BoxCollider2D>();
            SetDimensions(newWidth, newDepth);
        }

        /// <summary>Arte del Nivel 3: cornisa, relleno y bordes (pivote superior-izquierdo / superior-derecho).</summary>
        public void ConfigureStyle(Sprite cap, Sprite fill, Sprite edgeLeft, Sprite edgeRight, bool leftOpen, bool rightOpen,
            float capSize, float lift)
        {
            styled = true;
            capHeight = capSize;
            capLift = lift;
            showLeftEdge = leftOpen;
            showRightEdge = rightOpen;
            surface = Renderer("Superficie", cap, 1);
            interior = Renderer("Interior", fill, 0);
            leftEdge = Renderer("Borde_Izq", edgeLeft, 2, SpriteDrawMode.Simple);
            rightEdge = Renderer("Borde_Der", edgeRight, 2, SpriteDrawMode.Simple);
            solidCollider = GetComponent<BoxCollider2D>();
            ApplyLayout();
        }

        SpriteRenderer Renderer(string childName, Sprite sprite, int order, SpriteDrawMode mode = SpriteDrawMode.Tiled)
        {
            var child = transform.Find(childName);
            if (child == null)
            {
                child = new GameObject(childName).transform;
                child.SetParent(transform, false);
            }
            var result = child.GetComponent<SpriteRenderer>();
            if (result == null) result = child.gameObject.AddComponent<SpriteRenderer>();
            result.sprite = sprite;
            result.drawMode = mode;
            result.sortingLayerName = "Default";
            result.sortingOrder = order;
            return result;
        }

        public void SetDimensions(int newWidth, int newDepth)
        {
            width = Mathf.Max(1, newWidth);
            depth = Mathf.Max(2, newDepth);
            ApplyLayout();
        }

        public void ApplyLayout()
        {
            if (surface == null || interior == null) return;
            if (solidCollider == null) solidCollider = GetComponent<BoxCollider2D>();
            width = Mathf.Max(1, width);
            depth = Mathf.Max(2, depth);

            solidCollider.offset = new Vector2(width * 0.5f, -depth * 0.5f);
            solidCollider.size = new Vector2(width, depth);
            solidCollider.isTrigger = false;

            if (!styled)
            {
                surface.transform.localPosition = new Vector3(width * 0.5f, -0.5f, 0f);
                surface.size = new Vector2(width, 1f);
                interior.transform.localPosition = new Vector3(width * 0.5f, -(depth + 1f) * 0.5f, 0f);
                interior.size = new Vector2(width, depth - 1f);
                return;
            }

            // Los bordes miden 1 u; el resto del ancho lo cubren la cornisa y el relleno.
            var left = showLeftEdge && width >= 2 ? 1f : 0f;
            var right = showRightEdge && width >= 2 ? 1f : 0f;
            var inner = Mathf.Max(0f, width - left - right);
            surface.enabled = interior.enabled = inner > 0f;
            surface.transform.localPosition = new Vector3(left + inner * 0.5f, capLift - capHeight * 0.5f, 0f);
            surface.size = new Vector2(inner, capHeight);
            var fillTop = -capHeight * 0.6f + capLift;
            var fillHeight = depth + fillTop;
            interior.transform.localPosition = new Vector3(left + inner * 0.5f, fillTop - fillHeight * 0.5f, 0f);
            interior.size = new Vector2(inner, fillHeight);
            if (leftEdge != null)
            {
                leftEdge.enabled = left > 0f;
                leftEdge.transform.localPosition = new Vector3(0f, capLift, 0f);
            }
            if (rightEdge != null)
            {
                rightEdge.enabled = right > 0f;
                rightEdge.transform.localPosition = new Vector3(width, capLift, 0f);
            }
        }
    }
}
