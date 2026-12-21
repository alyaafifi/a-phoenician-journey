using PhoenicianJourney.Audio;
using UnityEngine;
using UnityEngine.UIElements;

namespace PhoenicianJourney.UI
{
    /// <summary>
    /// A short burst of gold sparkles and a cheer when a harbor minigame ends with two or three stars.
    /// The sparkles are drawn around the result's star row, pulse the earned stars, and remove themselves.
    /// </summary>
    internal static class StarCelebration
    {
        internal const string SparkleClass = "star-sparkle";
        private const float Duration = 1.3f;

        /// <summary>Celebrates a result of two or three stars. Fewer stars stay quiet.</summary>
        internal static void Play(VisualElement starRow, int stars, StoryAudio audio)
        {
            if (starRow == null || stars < 2)
                return;

            audio?.PlayEffect(stars >= 3 ? "stars-great" : "stars-good", .7f);
            int count = stars >= 3 ? 26 : 12;
            float reach = stars >= 3 ? 115f : 75f;
            var random = new System.Random(starRow.GetHashCode());
            for (int i = 0; i < count; i++)
            {
                float angle = (i + (float)random.NextDouble() * .6f) / count * Mathf.PI * 2f;
                float distance = reach * (.45f + .55f * (float)random.NextDouble());
                float delay = (float)random.NextDouble() * .35f;
                float size = 7f + 9f * (float)random.NextDouble();
                Sparkle(starRow, new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance, delay, size);
            }

            int index = 0;
            foreach (var star in starRow.Children())
            {
                if (star.ClassListContains("is-earned"))
                    Pulse(star, .12f * index++);
            }
        }

        private static void Sparkle(VisualElement row, Vector2 travel, float delay, float size)
        {
            var sparkle = new VisualElement { pickingMode = PickingMode.Ignore };
            sparkle.AddToClassList(SparkleClass);
            sparkle.style.position = Position.Absolute;
            sparkle.style.width = size;
            sparkle.style.height = size;
            sparkle.style.left = Length.Percent(50);
            sparkle.style.top = Length.Percent(50);
            sparkle.style.opacity = 0;
            sparkle.generateVisualContent += DrawSparkle;
            row.Add(sparkle);

            float start = Time.unscaledTime + delay;
            IVisualElementScheduledItem tick = null;
            tick = sparkle.schedule.Execute(() =>
            {
                float t = (Time.unscaledTime - start) / Duration;
                if (t < 0)
                    return;
                if (t >= 1)
                {
                    tick.Pause();
                    sparkle.RemoveFromHierarchy();
                    return;
                }

                float ease = 1f - (1f - t) * (1f - t);
                Vector2 at = travel * ease + Vector2.down * 18f * Mathf.Sin(t * Mathf.PI);
                sparkle.style.translate = new Translate(at.x - size / 2, at.y - size / 2);
                sparkle.style.scale = new Scale(Vector2.one * Mathf.Sin(t * Mathf.PI) * 1.3f);
                sparkle.style.rotate = new Rotate(new Angle(t * 140f, AngleUnit.Degree));
                sparkle.style.opacity = t < .2f ? t / .2f : 1f - (t - .2f) / .8f;
            }).Every(16);
        }

        private static void Pulse(VisualElement star, float delay)
        {
            float start = Time.unscaledTime + delay;
            IVisualElementScheduledItem tick = null;
            tick = star.schedule.Execute(() =>
            {
                float t = (Time.unscaledTime - start) / .55f;
                if (t < 0)
                    return;
                if (t >= 1)
                {
                    tick.Pause();
                    star.style.scale = StyleKeyword.Null;
                    return;
                }

                star.style.scale = new Scale(Vector2.one * (1f + .4f * Mathf.Sin(t * Mathf.PI)));
            }).Every(16);
        }

        // A four-pointed gold twinkle.
        private static void DrawSparkle(MeshGenerationContext context)
        {
            var rect = context.visualElement.contentRect;
            Vector2 c = rect.center;
            float r = Mathf.Min(rect.width, rect.height) / 2f;
            if (r <= 0)
                return;
            float w = r * .28f;
            var painter = context.painter2D;
            painter.BeginPath();
            painter.MoveTo(c + new Vector2(0, -r));
            painter.LineTo(c + new Vector2(w, -w));
            painter.LineTo(c + new Vector2(r, 0));
            painter.LineTo(c + new Vector2(w, w));
            painter.LineTo(c + new Vector2(0, r));
            painter.LineTo(c + new Vector2(-w, w));
            painter.LineTo(c + new Vector2(-r, 0));
            painter.LineTo(c + new Vector2(-w, -w));
            painter.ClosePath();
            painter.fillColor = new Color32(255, 226, 140, 255);
            painter.Fill();
        }
    }
}
