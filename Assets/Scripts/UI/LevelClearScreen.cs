using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LastDawn.UI
{
    /// <summary>Screen-space left-to-right wipe followed by the existing level clear artwork.</summary>
    public static class LevelClearScreen
    {
        public static IEnumerator Show(MonoBehaviour owner, int level, string destination, bool automatic = false)
        {
            var canvasObject = new GameObject("LevelClear", typeof(Canvas), typeof(CanvasScaler));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;
            canvasObject.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1376, 768);

            var wipeObject = new GameObject("BlackWipe", typeof(RectTransform), typeof(Image));
            wipeObject.transform.SetParent(canvasObject.transform, false);
            var wipe = (RectTransform)wipeObject.transform;
            wipe.anchorMin = new Vector2(0, 0);
            wipe.anchorMax = new Vector2(0, 1);
            wipe.pivot = new Vector2(0, 0.5f);
            wipe.offsetMin = wipe.offsetMax = Vector2.zero;
            wipeObject.GetComponent<Image>().color = Color.black;

            for (var elapsed = 0f; elapsed < 0.65f; elapsed += Time.unscaledDeltaTime)
            {
                wipe.anchorMax = new Vector2(Mathf.Clamp01(elapsed / 0.65f), 1);
                yield return null;
            }
            wipe.anchorMax = Vector2.one;

            var texture = Resources.Load<Texture2D>("LevelClear/level" + level);
            if (texture == null)
            {
                Debug.LogError("Missing level clear art for level " + level);
                yield break;
            }
            var artObject = new GameObject("LevelClearedArt", typeof(RectTransform), typeof(RawImage));
            artObject.transform.SetParent(canvasObject.transform, false);
            var rect = (RectTransform)artObject.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var art = artObject.GetComponent<RawImage>();
            art.texture = texture;
            art.raycastTarget = false;

            // Require a fresh press after the artwork appears.
            yield return null;
            if (automatic) yield return new WaitForSecondsRealtime(1.2f);
            else
            {
                while (Keyboard.current != null && Keyboard.current.enterKey.isPressed) yield return null;
                while (Keyboard.current == null || !Keyboard.current.enterKey.wasPressedThisFrame) yield return null;
            }
            Time.timeScale = 1f;
            SceneManager.LoadScene(destination);
        }
    }
}
