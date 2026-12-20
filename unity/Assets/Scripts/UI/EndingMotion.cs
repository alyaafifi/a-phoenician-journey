using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace PhoenicianJourney.UI
{
    // Keep the original page beneath this non-interactive layer for reduced motion
    // and platforms where the cinematic shader cannot run.
    internal sealed class EndingMotion : VisualElement, IDisposable
    {
        private readonly Material material;
        private readonly RenderTexture surface;
        private Texture2D source;
        private int page;
        private float duration;

        public static EndingMotion Attach(VisualElement controls)
        {
            if (VoyageScreen.ReduceMotion || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
                return null;
            var shader = Resources.Load<Shader>("Harbor2D/Ending/EndingMotion");
            if (shader == null || !shader.isSupported) return null;
            var motion = new EndingMotion(shader);
            controls.Insert(0, motion);
            return motion;
        }

        private EndingMotion(Shader shader)
        {
            name = "ending-motion";
            pickingMode = PickingMode.Ignore;
            this.StretchToParentSize();
            material = new Material(shader);
            surface = new RenderTexture(1366, 768, 0, RenderTextureFormat.ARGB32)
            {
                name = "Homeward journey",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            style.backgroundSize = new BackgroundSize(Length.Percent(100), Length.Percent(100));
            style.backgroundImage = new StyleBackground(Background.FromRenderTexture(surface));
        }

        public void SetShot(int number, Texture2D painting, float seconds)
        {
            page = number;
            duration = seconds;
            material.SetTexture("_Previous", source ?? painting);
            // Keep the same pose behind both animated eyelids. Bring up the
            // original end lettering during the last black frame.
            if (page == 74) source = Resources.Load<Texture2D>("Harbor2D/Ending/p75");
            else if (page != 72 && page != 73) source = painting;
        }

        public void Render(float elapsed, float clock)
        {
            material.SetVector("_Shot", new Vector4(page, elapsed, Mathf.Clamp01(elapsed / duration), clock));
            var previous = RenderTexture.active;
            try
            {
                Graphics.Blit(source, surface, material);
            }
            finally
            {
                RenderTexture.active = previous;
            }
            MarkDirtyRepaint();
        }

        public void Dispose()
        {
            RemoveFromHierarchy();
            UnityEngine.Object.Destroy(surface);
            UnityEngine.Object.Destroy(material);
        }
    }
}
