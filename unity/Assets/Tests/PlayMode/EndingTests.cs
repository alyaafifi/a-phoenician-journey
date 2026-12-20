#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using PhoenicianJourney.Trade;
using PhoenicianJourney.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace PhoenicianJourney.Tests
{
    public class EndingTests
    {
        private HarborStory story;
        private VisualElement root;
        private Scene scene;

        [UnityTest]
        public IEnumerator MissingPlankFollowsRepairAcrossBothViews()
        {
            Click("story-back");
            yield return null;
            Assert.AreEqual(PickingMode.Ignore, root.Q("broken-plank").pickingMode);
            Click("ship");
            Assert.IsNotNull(root.Q("broken-plank"));
            var workshop = typeof(HarborStory).GetField("carpentry",
                BindingFlags.Instance | BindingFlags.NonPublic).GetValue(story);
            workshop.GetType().GetProperty("BestStars").SetValue(workshop, 1);
            Click("story-back");
            Assert.IsNull(root.Q("broken-plank"));
            Click("ship");
            Assert.IsNull(root.Q("broken-plank"));
            Assert.IsNotNull(root.Q("ship-dyer"));
        }

        [UnityTest]
        public IEnumerator HarborMovesBehindHotspotsAndStopsOnShipScreen()
        {
            Click("story-back");
            yield return null;
            var layer = root.Q("harbor-motion");
            yield return null;
            Assert.AreEqual(PickingMode.Ignore, layer.pickingMode);
            var surface = layer.style.backgroundImage.value.renderTexture;
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                Assert.IsNotNull(layer.style.backgroundImage.value.texture);
                yield break;
            }
            Assert.IsTrue(surface.IsCreated());
            var sample = new Texture2D(1366, 768, TextureFormat.RGB24, false);
            Color32[] Read()
            {
                var previous = RenderTexture.active;
                RenderTexture.active = surface;
                sample.ReadPixels(new Rect(0, 0, 1366, 768), 0, 0);
                RenderTexture.active = previous;
                return sample.GetPixels32();
            }
            try
            {
                var before = Read();
                yield return new WaitForSecondsRealtime(.55f);
                var after = Read();
                int Changes(int left, int top, int width, int height)
                {
                    int changed = 0;
                    for (int y = top; y < top + height; y++)
                        for (int x = left; x < left + width; x++)
                        {
                            int i = (767 - y) * 1366 + x;
                            if (before[i].r != after[i].r || before[i].g != after[i].g || before[i].b != after[i].b) changed++;
                        }
                    return changed;
                }
                Assert.Greater(Changes(390, 460, 75, 40), 100, "Sea");
                Assert.Greater(Changes(635, 330, 125, 65), 100, "Sail");
                Assert.Greater(Changes(1200, 360, 65, 50), 100, "Cloth");
                Assert.AreEqual(0, Changes(630, 465, 150, 50), "Hull");
                foreach (string id in new[] { "dye", "cedar", "ship" })
                {
                    var button = root.Q<Button>(id);
                    using var enter = PointerEnterEvent.GetPooled();
                    enter.target = button;
                    button.SendEvent(enter);
                    before = after;
                    after = Read();
                    Assert.Greater(Changes(0, 320, 1366, 300), 500, id);
                }
            }
            finally
            {
                Object.Destroy(sample);
            }
            Click("ship");
            Assert.IsNull(root.Q("harbor-motion"));
            Click("story-back");
            Assert.AreSame(layer, root.Q("harbor-motion"));
        }

        private VoyageSession Session => (VoyageSession)typeof(HarborStory)
            .GetField("voyageSession", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(story);

        [UnitySetUp]
        public IEnumerator LoadStory()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Harbor2D.unity",
                new LoadSceneParameters(LoadSceneMode.Additive));
            scene = SceneManager.GetSceneByName("Harbor2D");
            foreach (var obj in scene.GetRootGameObjects())
            {
                story = obj.GetComponentInChildren<HarborStory>();
                if (story != null) break;
            }
            root = story.GetComponent<UIDocument>().rootVisualElement;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            VoyageScreen.ReduceMotion = false;
            if (scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
        }

        private void Click(string id)
        {
            var button = root.Q<Button>(id);
            Assert.IsNotNull(button, id);
            Assert.IsTrue(button.enabledInHierarchy, id);
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        private void Deliver()
        {
            var s = Session;
            s.UpdateWorkshops(true, true);
            s.TryPlace(CargoPiece.ClothA, CargoSlot.SternLockerFore);
            s.TryPlace(CargoPiece.ClothB, CargoSlot.SternLockerAft);
            s.TryPlace(CargoPiece.Cedar, CargoSlot.Hatch);
            s.TryPlace(CargoPiece.Wine, CargoSlot.ForwardRack);
            s.TryPlace(CargoPiece.Oil, CargoSlot.BracedRack);
            s.TryPlace(CargoPiece.Beads, CargoSlot.ProtectedChest);
            foreach (var good in VoyageOrder.Goods)
                s.TrySecure(new LashingRing(good, false), new LashingRing(good, true));
            foreach (var good in VoyageOrder.Goods)
                s.TryAssign(good, VoyageOrder.Good(good).Destination);
            s.CheckManifest(out _);
            foreach (var port in VoyageOrder.PreferredRoute) s.AppendStop(port);
            Assert.AreEqual(VoyageFailure.None, s.TryDispatch());
            for (int i = 0; i < 5; i++) s.CompleteLeg(out _);
            Click("story-back");
            Click("ship");
            Click("ship-load");
            Click("voyage-head-home");
        }

        [UnityTest]
        public IEnumerator HomewardJourneyPlaysAllFramesAndRestarts()
        {
            Deliver();
            var original = Session;
            var frame = root.Q("story-frame");
            float stormStart = 0;
            for (int page = 63; page <= 75; page++)
            {
                string id = "p" + page;
                float end = Time.realtimeSinceStartup + 7;
                while (frame.style.backgroundImage.value.texture?.name != id && Time.realtimeSinceStartup < end)
                    yield return null;
                Assert.AreEqual(id, frame.style.backgroundImage.value.texture?.name);
                if (page == 63) stormStart = Time.unscaledTime;
                if (page == 66) Assert.That(Time.unscaledTime - stormStart, Is.EqualTo(10f).Within(.5f));
                if (page == 75) Assert.IsNull(root.Q("ending-motion"));
                else if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                {
                    var motion = root.Q("ending-motion");
                    Assert.IsNotNull(motion);
                    Assert.AreEqual(PickingMode.Ignore, motion.pickingMode);
                    Assert.IsTrue(motion.style.backgroundImage.value.renderTexture.IsCreated());
                }
                if (page == 71) StringAssert.Contains("Kition", root.Q<Label>("ending-caption").text);
            }
            Click("ending-replay");
            yield return null;
            Click("ending-skip");
            Assert.IsNull(root.Q("ending-motion"));
            Click("ending-harbor");
            Assert.AreSame(original, Session);
            Assert.AreEqual(5, Session.Receipts.Count);
            Click("ship");
            Click("ship-load");
            Click("voyage-skip");
            Click("ending-skip");
            Assert.IsNull(root.Q("ending-motion"));
            Click("ending-restart");
            yield return null;
            Assert.AreNotSame(original, Session);
            Assert.AreEqual(VoyagePhase.Locked, Session.Phase);
            Assert.AreEqual(0, Session.Receipts.Count);
            Assert.AreEqual("Begin", root.Q<Button>("story-next").text);
        }

        [UnityTest]
        public IEnumerator ReducedMotionCanSkipWithoutDelayedFrames()
        {
            VoyageScreen.ReduceMotion = true;
            Deliver();
            Assert.IsNull(root.Q("ending-motion"));
            Click("ending-skip");
            Assert.IsNull(root.Q("ending-motion"));
            yield return new WaitForSecondsRealtime(1.9f);
            Assert.AreEqual("p75", root.Q("story-frame").style.backgroundImage.value.texture.name);
            Assert.IsNull(root.Q("ending-skip"));
            Assert.IsNotNull(root.Q("ending-actions"));
        }
    }
}
#endif
