using UnityEngine;
using UnityEngine.Rendering;

namespace PhoenicianJourney.UI
{
    /// <summary>
    /// Uses the designed gold arrow (Harbor2D/pointer-icon) as the mouse cursor while the 2D story runs.
    /// The artwork is imported as an ordinary UI texture, so a small readable copy is made on the GPU
    /// instead of changing its import settings.
    /// </summary>
    public sealed partial class HarborStory
    {
        private const int CursorHeight = 40;
        private Texture2D storyCursor;

        private void UseStoryCursor()
        {
            if (storyCursor == null)
            {
                var art = Resources.Load<Texture2D>("Harbor2D/pointer-icon");
                if (art == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
                    return;
                int width = Mathf.RoundToInt(CursorHeight * (float)art.width / art.height);
                var target = RenderTexture.GetTemporary(width, CursorHeight, 0, RenderTextureFormat.ARGB32);
                var previous = RenderTexture.active;
                Graphics.Blit(art, target);
                RenderTexture.active = target;
                storyCursor = new Texture2D(width, CursorHeight, TextureFormat.RGBA32, false) { name = "Story cursor" };
                storyCursor.ReadPixels(new Rect(0, 0, width, CursorHeight), 0, 0);
                storyCursor.Apply();
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
            }

            // The arrow's tip sits at the top-left corner of the artwork.
            Cursor.SetCursor(storyCursor, new Vector2(1, 2), CursorMode.Auto);
        }

        private void RestoreCursor()
        {
            Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
            if (storyCursor != null)
                Destroy(storyCursor);
            storyCursor = null;
        }
    }
}
