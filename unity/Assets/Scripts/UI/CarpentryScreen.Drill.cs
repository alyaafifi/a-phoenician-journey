using UnityEngine;
using UnityEngine.UIElements;

namespace PhoenicianJourney.UI
{
    public sealed partial class CarpentryScreen
    {
        // Travel is measured in percent of the work surface width.
        private const float ReachRing = 42f;
        private const float ReleaseWindow = .5f;
        private const string DrillGuide = "Drag the bow drill to a ring. Hold and slide left and right. Release on green.";
        private readonly float[] drilled = new float[4];
        private readonly VisualElement[] bores = new VisualElement[4];
        private int activeBore = -1;
        private float bowX, lastX, lastStroke, readyAt;
        private VisualElement bow, cutting;
        private IVisualElementScheduledItem spin;
        private AudioSource rasp;
        private AudioClip scrape;

        private void PrepareDrill()
        {
            for (int i = 0; i < 4; i++)
            {
                drilled[i] = 0;
                Vector2 p = targets[i];
                bores[i] = Piece("bore-" + i, p.x - 2.5f, p.y - 4.45f, 5, 8.9f);
                bores[i].AddToClassList("joint-hole");
                bores[i].style.display = DisplayStyle.None;
                guides[i].style.backgroundColor = Color.clear;
                guides[i].BringToFront();
            }
            rest = new Vector2(35, 21);
            tip = new Vector2(14, 31.6f);
            tool = Piece("drill", rest.x, rest.y, 30, 32);
            tool.Add(Piece("spindle", 20, 0, 37, 100, "drill"));
            bow = Piece("bow", 0, 41, 100, 45, "bow");
            tool.Add(bow);
            PrepareSound();
            cutting = Piece("drill-motion", 0, 0, 100, 100);
            cutting.generateVisualContent += DrawCutting;
        }

        private void AimDrill(Vector2 p)
        {
            if (activeBore >= 0)
            {
                MoveBow(p.x);
                return;
            }
            int i = Hit(p);
            if (i < 0)
            {
                tool.style.left = P(p.x - tip.x);
                tool.style.top = P(p.y - tip.y);
                return;
            }
            work.Q("overcut-" + i)?.RemoveFromHierarchy();
            activeBore = i;
            lastX = p.x;
            lastStroke = float.NegativeInfinity;
            readyAt = float.PositiveInfinity;
            tool.style.left = P(targets[i].x - tip.x);
            tool.style.top = P(targets[i].y - tip.y);
            bores[i].style.display = DisplayStyle.Flex;
            hint.text = "Keep holding and slide left and right. Release as soon as the ring turns green.";
            ShowDepth();
            spin = work.schedule.Execute(TurnBit).Every(16);
        }

        private void MoveBow(float x)
        {
            if (drilled[activeBore] >= ReachRing) return;
            float nextX = Mathf.Clamp(bowX + x - lastX, -6, 6);
            float travel = Mathf.Abs(nextX - bowX);
            if (travel < .08f) return;
            lastX = x;
            bowX = nextX;
            bow.style.left = P(bowX * 100 / 30);
            int i = activeBore;
            drilled[i] = Mathf.Min(ReachRing, drilled[i] + travel);
            lastStroke = Time.unscaledTime;
            if (drilled[i] >= ReachRing)
            {
                readyAt = lastStroke;
                guides[i].AddToClassList("aligned");
                hint.text = "Release now!";
            }
            ShowDepth();
            if (!rasp.isPlaying) rasp.Play();
            rasp.volume = .24f + .16f * drilled[i] / ReachRing;
            cutting.MarkDirtyRepaint();
        }

        private void ShowDepth()
        {
            float size = .08f + .92f * drilled[activeBore] / ReachRing;
            bores[activeBore].style.scale = new Scale(new Vector3(size, size, 1));
        }

        private void TurnBit()
        {
            if (activeBore < 0) return;
            if (Time.unscaledTime - readyAt > ReleaseWindow)
            {
                FinishBore();
                Release(pointer);
                return;
            }
            if (Time.unscaledTime - lastStroke > .045f && rasp.isPlaying)
            {
                rasp.volume = Mathf.MoveTowards(rasp.volume, 0, .09f);
                if (rasp.volume == 0) rasp.Stop();
                cutting.MarkDirtyRepaint();
            }
        }

        private void StopTurning()
        {
            if (activeBore < 0) return;
            spin?.Pause();
            if (rasp != null) rasp.Stop();
            guides[activeBore].RemoveFromClassList("aligned");
            activeBore = -1;
            bowX = 0;
            bow.style.left = P(0);
            cutting.MarkDirtyRepaint();
            ResetTool();
        }

        private void FinishBore()
        {
            int i = activeBore;
            if (i < 0)
            {
                ResetTool();
                hint.text = DrillGuide;
                return;
            }
            float t = drilled[i];
            StopTurning();
            if (t < ReachRing)
            {
                hint.text = "A little early. Drag the drill back to this hole and slide left and right.";
                return;
            }
            bores[i].style.display = DisplayStyle.None;
            if (Time.unscaledTime - readyAt > ReleaseWindow)
            {
                var p = targets[i];
                var overcut = Piece("overcut-" + i, p.x - 3.1f, p.y - 5.5f, 6.2f, 11);
                overcut.AddToClassList("joint-hole");
                overcut.style.backgroundColor = new Color(.73f, .18f, .11f);
                overcut.schedule.Execute(overcut.RemoveFromHierarchy).StartingIn(400);
                drilled[i] = 0;
                corrected[i / 2] = true;
                hint.text = "Too wide! Retry this hole. Release as soon as the ring turns green.";
                return;
            }
            filled |= 1 << i;
            guides[i].style.display = DisplayStyle.None;
            Hole(i, false);
            if (filled == 15)
            {
                DisposeDrill();
                Lock(Step.Peg);
            }
            else hint.text = "Clean hole! Drag to another ring, slide left and right, then release on green.";
        }

        private void DrawCutting(MeshGenerationContext context)
        {
            if (activeBore < 0) return;
            float t = drilled[activeBore] / ReachRing;
            float unit = work.layout.width / 100;
            Vector2 origin = Vector2.Scale(targets[activeBore], work.layout.size / 100);
            var pen = context.painter2D;
            void Line(Vector2 a, Vector2 b, float width, Color color)
            {
                pen.BeginPath();
                pen.MoveTo(origin + a * unit);
                pen.LineTo(origin + b * unit);
                pen.strokeColor = color;
                pen.lineWidth = width * unit;
                pen.Stroke();
            }

            float phase = bowX * 1.65f;
            float glint = Mathf.Sin(phase) * .3f;
            Line(new Vector2(glint, -3), new Vector2(glint, -1.55f), .13f,
                new Color32(255, 200, 107, 205));
            if (Time.unscaledTime - lastStroke > .08f) return;
            for (int n = 0; n < 14; n++)
            {
                float age = Mathf.Repeat(t * 1.9f + n * .37f, 1);
                float speed = 5 + n % 5;
                Vector2 chip = new Vector2((n % 3 == 0 ? 1 : -1) * age * speed,
                    age * (11 * age - speed - 2));
                float angle = phase + n;
                Line(chip, chip + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * .55f,
                    .26f * (1 - age), new Color32(255, 200, 107, 255));
            }
        }

        private void PrepareSound()
        {
            // Uneven fibres excite a short, damped wooden resonance. No sustained tone.
            const int rate = 24000;
            var samples = new float[rate * 2];
            var random = new System.Random(301);
            float low = 0, high = 0, grain = 0, wood = 0, previous = 0;
            for (int i = 0; i < samples.Length; i++)
            {
                float n = (float)random.NextDouble() * 2 - 1;
                if (random.NextDouble() < .004) grain = (float)random.NextDouble();
                grain *= .993f;
                low += .05f * (n - low);
                high += .38f * (n - high);
                float vibration = 1.948f * wood - .96f * previous + .012f * n;
                previous = wood;
                wood = vibration;
                samples[i] = Mathf.Clamp((high - low + wood) * (.23f + grain), -1, 1);
            }
            scrape = AudioClip.Create("Bow friction", samples.Length, 1, rate, false);
            scrape.SetData(samples, 0);
            rasp = new GameObject("Wood drill").AddComponent<AudioSource>();
            rasp.clip = scrape;
            rasp.playOnAwake = false;
        }

        private void DisposeDrill()
        {
            StopTurning();
            if (rasp != null) Object.Destroy(rasp.gameObject);
            if (scrape != null) Object.Destroy(scrape);
            rasp = null;
            scrape = null;
        }
    }
}
