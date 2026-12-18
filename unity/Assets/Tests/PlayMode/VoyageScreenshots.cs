using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using PhoenicianJourney.Trade;
using PhoenicianJourney.UI;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace PhoenicianJourney.Tests
{
    /// <summary>
    /// Review aid, not a regression test: renders each step of the voyage screen into PNGs at
    /// 1280 x 720, 1920 x 1080 and a letterboxed 4:3 screen. Run it by name with the Test Runner or
    /// -testFilter VoyageScreenshots. The images go to unity/Logs/VoyageScreenshots, which Git ignores.
    /// </summary>
    [Explicit("Writes review screenshots; run by name.")]
    public sealed class VoyageScreenshots
    {
        private static string Folder => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Logs", "VoyageScreenshots"));

        [UnityTest]
        public IEnumerator Capture1280x720() => Capture(1280, 720);

        [UnityTest]
        public IEnumerator Capture1920x1080() => Capture(1920, 1080);

        [UnityTest]
        public IEnumerator Capture4x3() => Capture(1024, 768);

        private static IEnumerator Capture(int width, int height)
        {
            Directory.CreateDirectory(Folder);
            var texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var host = new GameObject("Voyage screenshots");
            var doc = host.AddComponent<UIDocument>();
            PanelSettings settings;
#if UNITY_EDITOR
            settings = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/UI/HarborPanelSettings.asset"));
#else
            settings = ScriptableObject.CreateInstance<PanelSettings>();
#endif
            settings.targetTexture = texture;
            settings.clearColor = true;
            settings.colorClearValue = Color.black;
            doc.panelSettings = settings;
            yield return null;

            var root = doc.rootVisualElement;
#if UNITY_EDITOR
            root.styleSheets.Add(UnityEditor.AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/UI/Harbor.uss"));
#endif
            root.AddToClassList("story-root");
            var frame = new VisualElement();
            frame.AddToClassList("story-frame");
            root.Add(frame);
            // Same 16:9 fit as HarborStory, letterboxed on other aspect ratios. Percentages keep it
            // independent of the panel's scaling.
            const float art = 1366f / 768f;
            float screenAspect = (float)width / height;
            frame.style.width = Length.Percent(screenAspect >= art ? 100f * art / screenAspect : 100f);
            frame.style.height = Length.Percent(screenAspect >= art ? 100f : 100f * screenAspect / art);

            var session = new VoyageSession();
            session.UpdateWorkshops(true, true);
            var screen = new VoyageScreen(frame, session, () => {});
            screen.Open(() => {});
            string prefix = $"{width}x{height}";
            int shot = 0;

            IEnumerator Snap(string name)
            {
                // A few frames let UI Toolkit lay out and render into the texture. WaitForEndOfFrame
                // never fires in batch mode, so it is not used here.
                for (int i = 0; i < 4; i++)
                {
                    yield return null;
                }

                var previous = RenderTexture.active;
                RenderTexture.active = texture;
                var image = new Texture2D(width, height, TextureFormat.RGBA32, false);
                image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                image.Apply();
                RenderTexture.active = previous;
                File.WriteAllBytes(Path.Combine(Folder, $"{prefix}-{++shot:00}-{name}.png"), image.EncodeToPNG());
                Object.Destroy(image);
            }

            void Click(string name)
            {
                var button = root.Q<Button>(name);
                Assert.That(button, Is.Not.Null, name);
                using var submit = NavigationSubmitEvent.GetPooled();
                submit.target = button;
                button.SendEvent(submit);
            }

            yield return Snap("briefing-48");
            Click("voyage-continue");
            yield return Snap("briefing-49");
            Click("voyage-continue");
            yield return Snap("briefing-50");
            Click("voyage-start-loading");
            yield return Snap("stow-empty");

            Click("piece-ClothA");
            root.Q<Button>("zone-SternLockerFore").Focus();
            yield return Snap("stow-selected-cloth");
            Click("zone-SternLockerFore");
            Click("piece-Cedar");
            Click("zone-Hatch");
            Click("piece-Beads");
            Click("zone-ForwardRack");
            yield return Snap("stow-wrong-drop");
            Click("voyage-letter");
            yield return Snap("letter-overlay");
            Click("voyage-overlay-close");
            foreach (var (piece, slot) in new[] { (CargoPiece.ClothB, CargoSlot.SternLockerAft), (CargoPiece.Wine, CargoSlot.ForwardRack), (CargoPiece.Oil, CargoSlot.BracedRack), (CargoPiece.Beads, CargoSlot.ProtectedChest) })
            {
                Click($"piece-{piece}");
                Click($"zone-{slot}");
            }

            yield return Snap("secure-start");
            Click("ring-Cloth-near");
            Click("ring-Cloth-far");
            Click("ring-Cedar-near");
            yield return Snap("secure-partial");
            Click("ring-Cedar-far");
            foreach (var good in new[] { VoyageGood.Wine, VoyageGood.Oil, VoyageGood.Beads })
            {
                Click($"ring-{good}-near");
                Click($"ring-{good}-far");
            }

            yield return Snap("match-intro");
            Click("voyage-open-map");
            yield return Snap("match-empty");
            Click($"port-{VoyagePort.Gadir}");
            yield return Snap("match-merchant-card");
            Click("voyage-merchant-close");
            foreach (var (good, port) in new[] { (VoyageGood.Beads, VoyagePort.Gadir), (VoyageGood.Cloth, VoyagePort.Kition), (VoyageGood.Cedar, VoyagePort.Egypt), (VoyageGood.Wine, VoyagePort.Caere), (VoyageGood.Oil, VoyagePort.Carthage) })
            {
                Click($"good-{good}");
                Click($"port-{port}");
            }

            Click("voyage-check");
            yield return Snap("match-check-mistakes");
            session.ReviewManifest();
            foreach (var good in new[] { VoyageGood.Wine, VoyageGood.Oil })
            {
                session.Unassign(good);
            }

            session.TryAssign(VoyageGood.Wine, VoyagePort.Carthage);
            session.TryAssign(VoyageGood.Oil, VoyagePort.Caere);
            screen.Close();
            screen.Open(() => {});
            Click("voyage-check");
            Click($"port-{VoyagePort.Kition}");
            Click($"port-{VoyagePort.Egypt}");
            Click($"port-{VoyagePort.Carthage}");
            yield return Snap("route-partial");
            Click($"port-{VoyagePort.Caere}");
            Click($"port-{VoyagePort.Gadir}");
            yield return Snap("route-complete");
            Click("voyage-set-sail");
            yield return new WaitForSecondsRealtime(1.2f);
            yield return Snap("sailing");
            Click("voyage-skip");
            yield return Snap("results");
            Click("voyage-head-home");
            yield return new WaitForSecondsRealtime(0.6f);
            yield return Snap("returning");
            Click("voyage-skip");
            yield return Snap("return-summary");

            Object.Destroy(host);
            texture.Release();
            Debug.Log($"Voyage screenshots written to {Folder}");
        }
    }
}
