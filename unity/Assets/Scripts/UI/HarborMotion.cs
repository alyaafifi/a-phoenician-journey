using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace PhoenicianJourney.UI
{
    // Reuse a single surface across the four paintings. Detaching the layer
    // with the other harbor controls also suspends its UI Toolkit schedule.
    internal sealed class HarborMotion : VisualElement, IDisposable
    {
        private Material breeze;
        private readonly HullDamage damage = new HullDamage();
        private RenderTexture surface;
        private Texture2D painting;
        private float started;

        public HarborMotion()
        {
            name = "harbor-motion";
            pickingMode = PickingMode.Ignore;
            this.StretchToParentSize();
            style.backgroundSize = new BackgroundSize(Length.Percent(100), Length.Percent(100));
            schedule.Execute(Render).Every(33);
        }

        public void Show(VisualElement controls, bool repaired)
        {
            controls.Add(this);
            if (repaired) damage.RemoveFromHierarchy();
            else if (damage.parent == null) Add(damage);
            if (surface == null && SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                var shader = Resources.Load<Shader>("Harbor2D/HarborBreeze");
                if (shader != null && shader.isSupported)
                {
                    breeze = new Material(shader);
                    surface = new RenderTexture(1366, 768, 0, RenderTextureFormat.ARGB32)
                    {
                        name = "Harbor breeze",
                        wrapMode = TextureWrapMode.Clamp,
                        filterMode = FilterMode.Bilinear
                    };
                    started = Time.unscaledTime;
                    style.backgroundImage = new StyleBackground(Background.FromRenderTexture(surface));
                }
            }
            SetPainting("harbor");
        }

        public void SetPainting(string art)
        {
            damage.SetShipFocus(art == "harbor-ship");
            painting = Resources.Load<Texture2D>("Harbor2D/" + art);
            if (surface == null)
            {
                style.backgroundImage = new StyleBackground(painting);
                return;
            }
            breeze.SetFloat("_ShipFocus", art == "harbor-ship" ? 1f : 0f);
            Render();
        }

        private void Render()
        {
            if (surface == null || !enabledInHierarchy || painting == null) return;
            breeze.SetFloat("_Seconds", Time.unscaledTime - started);
            var previous = RenderTexture.active;
            try
            {
                Graphics.Blit(painting, surface, breeze);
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
            UnityEngine.Object.Destroy(breeze);
        }
    }
}
