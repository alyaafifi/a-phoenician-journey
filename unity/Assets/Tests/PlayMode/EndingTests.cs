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
            for (int page = 63; page <= 75; page++)
            {
                string id = "p" + page;
                float end = Time.realtimeSinceStartup + 7;
                while (frame.style.backgroundImage.value.texture?.name != id && Time.realtimeSinceStartup < end)
                    yield return null;
                Assert.AreEqual(id, frame.style.backgroundImage.value.texture?.name);
                if (page == 71) StringAssert.Contains("Kition", root.Q<Label>("ending-caption").text);
            }
            Click("ending-replay");
            yield return null;
            Click("ending-skip");
            Click("ending-harbor");
            Assert.AreSame(original, Session);
            Assert.AreEqual(5, Session.Receipts.Count);
            Click("ship");
            Click("ship-load");
            Click("voyage-skip");
            Click("ending-skip");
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
            Click("ending-skip");
            yield return new WaitForSecondsRealtime(1.9f);
            Assert.AreEqual("p75", root.Q("story-frame").style.backgroundImage.value.texture.name);
            Assert.IsNull(root.Q("ending-skip"));
            Assert.IsNotNull(root.Q("ending-actions"));
        }
    }
}
#endif
