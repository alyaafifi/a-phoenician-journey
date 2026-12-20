using System.Collections;
using NUnit.Framework;
using PhoenicianJourney.UI;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace PhoenicianJourney.Tests
{
    public sealed class CarpentryTests
    {
        private GameObject host;
        private VisualElement root, work;
        private CarpentryScreen game;
        private Button Next => root.Q<Button>("carpentry-next");

        [UnitySetUp]
        public IEnumerator Setup()
        {
            host = new GameObject("Shipyard", typeof(AudioListener));
            var doc = host.AddComponent<UIDocument>();
#if UNITY_EDITOR
            doc.panelSettings = UnityEditor.AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/UI/HarborPanelSettings.asset");
#else
            doc.panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
#endif
            yield return null;
            root = doc.rootVisualElement;
#if UNITY_EDITOR
            root.styleSheets.Add(UnityEditor.AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/UI/Harbor.uss"));
#endif
            var frame = new VisualElement();
            frame.style.top = 80;
            frame.style.width = 1024;
            frame.style.height = 576;
            root.Add(frame);
            game = new CarpentryScreen(frame);
            game.Open(() => {});
            work = root.Q("workbench");
            yield return null;
        }

        [TearDown]
        public void Close() => Object.Destroy(host);

        private void Click(Button button)
        {
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        private void Mouse(EventType type, Vector2 pos)
        {
            var evt = new Event { type = type, mousePosition = pos, button = 0 };
            using EventBase input = type switch
            {
                EventType.MouseDown => PointerDownEvent.GetPooled(evt),
                EventType.MouseUp => PointerUpEvent.GetPooled(evt),
                _ => PointerMoveEvent.GetPooled(evt)
            };
            input.target = work;
            work.SendEvent(input);
        }

        private void Drag(string name, float distance)
        {
            var start = work.Q(name).worldBound.center;
            Mouse(EventType.MouseDown, start);
            var end = start + Vector2.right * work.layout.width * distance;
            Mouse(EventType.MouseDrag, end);
            Mouse(EventType.MouseUp, end);
        }

        [UnityTest]
        public IEnumerator CancelAndRestart()
        {
            Click(Next);
            Click(Next);
            yield return null;
            Drag("right", .23f);
            yield return null;
            Assert.That(root.Q<Label>("carpentry-hint").text, Does.Contain("Too far"));
            Click(root.Q<Button>("carpentry-exit"));
            game.Open(() => {});
            Click(Next);
            Click(Next);
            yield return null;
            Drag("right", .17f);
            yield return null;
            Assert.IsNotNull(work.Q("selection"));
            Assert.IsFalse(game.PlankReady);
        }

        private IEnumerator CutBothEdges()
        {
            foreach (var art in new[] { "call","greeting","left","right","hull","cord","timber","saw" })
                Assert.IsNotNull(Resources.Load<Texture2D>("Harbor2D/Carpentry/" + art), art);
            Click(Next);
            Click(Next);
            yield return null;
            Assert.AreEqual(PickingMode.Ignore, work.Q("broken-plank").pickingMode);
            Drag("right", .02f);
            yield return null;
            Assert.IsNotNull(work.Q("right"));
            Drag("right", .15f);
            yield return null;
            Assert.IsNull(work.Q("broken-plank"));
            Assert.IsNotNull(work.Q("selection"));
            Assert.IsFalse(Next.enabledSelf);
            Drag("selection", .4f);
            yield return null;
            Assert.IsFalse(Next.enabledSelf);
            Drag("selection", -.11f);
            yield return null;
            Assert.IsTrue(Next.enabledSelf);
            Click(Next);
            yield return null;
            for (int cut = 0; cut < 2; cut++)
            {
                Assert.IsFalse(game.PlankReady);
                var start = work.Q("saw").worldBound.center;
                Mouse(EventType.MouseDown, start);
                var blade = work.Q("saw");
                Assert.Greater(blade.worldBound.height, blade.worldBound.width);
                Mouse(EventType.MouseDrag, start + Vector2.right * work.layout.width * .1f);
                yield return null;
                Assert.That(blade.worldBound.center.x, Is.EqualTo(start.x).Within(1));
                Assert.That(root.Q<Label>(className: "story-speaker").text, Does.Contain("0/6 strokes"));
                for (int i = 0; i < 6; i++)
                {
                    Mouse(EventType.MouseDrag, start + Vector2.up * work.layout.height * (i % 2 == 0 ? .08f : 0));
                    yield return null;
                }
                Mouse(EventType.MouseUp, start);
                yield return null;
            }
            Assert.IsTrue(game.PlankReady);
            Click(Next);
            yield return null;
            Assert.IsNotNull(work.Q("scribe"));
        }

        private void Drop(string id, Vector2 end)
        {
            var item = work.Q(id);
            Assert.IsNotNull(item, id);
            Mouse(EventType.MouseDown, item.worldBound.center);
            Mouse(EventType.MouseDrag, end);
            Mouse(EventType.MouseUp, end);
        }

        private void Place(string id, int index) => Drop(id, work.Q("target-" + index).worldBound.center);

        private IEnumerator StartCarving()
        {
            yield return CutBothEdges();
            Drop("scribe", work.worldBound.center);
            yield return null;
            Assert.IsNull(work.Q("scratch"));
            Place("scribe", 1);
            yield return null;
            Place("scribe", 1);
            yield return null;
            Assert.AreEqual(1, work.Query("scratch").ToList().Count);
            Place("scribe", 0);
            Assert.AreEqual("Lift the plank", Next.text, root.Q<Label>("carpentry-hint").text);
            yield return null;
            Click(Next);
            Click(Next);
            yield return null;
            Place("connector", 0);
            yield return null;
            Assert.IsNotNull(work.Q("tenon-0"));
            Place("connector", 1);
            yield return null;
            Click(Next);
            float started = Time.realtimeSinceStartup;
            float deadline = started + 9;
            while (work.Q("mortise-0") == null && Time.realtimeSinceStartup < deadline)
                yield return null;
            Assert.IsNotNull(work.Q("mortise-0"));
            Assert.GreaterOrEqual(Time.realtimeSinceStartup - started, 4.7f);
        }

        private void Chop(string name, int times)
        {
            for (int i = 0; i < times; i++) Click(work.Q<Button>(name));
        }

        private IEnumerator Lower()
        {
            Click(Next);
            yield return null;
            Drop("moving-plank", work.worldBound.center);
            yield return null;
        }

        private Vector2 StartDrilling(int index)
        {
            var pos = work.Q("target-" + index).worldBound.center;
            Mouse(EventType.MouseDown, work.Q("drill").worldBound.center);
            Mouse(EventType.MouseDrag, pos);
            return pos;
        }

        private IEnumerator StrokeUntilGreen(int index, Vector2 pos)
        {
            var ring = work.Q("target-" + index);
            var shift = Vector2.right * work.worldBound.width * .05f;
            for (int stroke = 0; stroke < 8 && !ring.ClassListContains("aligned"); stroke++)
            {
                Mouse(EventType.MouseDrag, pos + shift);
                shift = -shift;
                yield return null;
            }
            Assert.IsTrue(ring.ClassListContains("aligned"), "Hole " + index);
        }

        private IEnumerator Secure(int expected, bool overshoot = false)
        {
            var early = StartDrilling(3);
            var audio = GameObject.Find("Wood drill").GetComponent<AudioSource>();
            Assert.IsFalse(audio.loop);
            Assert.IsFalse(audio.isPlaying);
            var bore = work.Q("bore-3");
            float initial = bore.style.scale.value.value.x;
            Mouse(EventType.MouseDrag, early + Vector2.right * work.worldBound.width * .05f);
            float partialDepth = bore.style.scale.value.value.x;
            Assert.Greater(partialDepth, initial);
            yield return new WaitForSecondsRealtime(.4f);
            Assert.AreEqual(partialDepth, bore.style.scale.value.value.x);
            Assert.IsFalse(audio.isPlaying);
            Mouse(EventType.MouseUp, early);
            yield return null;
            Assert.IsNull(work.Q("hole-3"));
            Assert.That(work.Q("bore-3").style.display.value, Is.EqualTo(DisplayStyle.Flex));
            Assert.IsFalse(GameObject.Find("Wood drill").GetComponent<AudioSource>().isPlaying);
            if (overshoot)
            {
                var pos = StartDrilling(2);
                yield return StrokeUntilGreen(2, pos);
                yield return new WaitForSecondsRealtime(.7f);
                Mouse(EventType.MouseUp, pos);
                Assert.IsNull(work.Q("hole-2"));
                Assert.That(root.Q<Label>("carpentry-hint").text, Does.Contain("Too wide"));
                yield return null;
            }
            for (int i = 3; i >= 0; i--)
            {
                var pos = StartDrilling(i);
                yield return StrokeUntilGreen(i, pos);
                Mouse(EventType.MouseUp, pos);
                yield return null;
                Assert.IsNotNull(work.Q("hole-" + i));
            }
            Assert.IsNull(GameObject.Find("Wood drill"));
            for (int i = 3; i >= 0; i--)
            {
                Place("peg", i);
                yield return null;
            }
            for (int i = 0; i < 4; i++)
            {
                Assert.IsFalse(game.Repaired);
                var location = work.Q("target-" + i).worldBound.center;
                if (i == 0) location.x = work.Q("pin-0").worldBound.xMax - 2;
                Mouse(EventType.MouseDown, location);
                Mouse(EventType.MouseUp, location);
                yield return null;
            }
            Assert.IsTrue(game.Repaired);
            Assert.IsNull(work.Q("shadow-0"));
            Assert.AreEqual(4, work.Query(className: "flush").ToList().Count);
            Click(Next);
            Assert.AreEqual(PickingMode.Ignore, work.Q("finished-joints").pickingMode);
            Click(Next);
            Assert.AreEqual(PickingMode.Ignore, work.Q("finished-joints").pickingMode);
            yield return null;
            Assert.AreEqual(expected, game.BestStars);
            Assert.AreEqual(expected, root.Query(className: "is-earned").ToList().Count);
            Click(Next);
            Assert.AreEqual("Come closer", Next.text);
            Assert.IsNull(work.Q("finished-joints"));
            Click(root.Q<Button>("carpentry-exit"));
            Assert.AreEqual(DisplayStyle.None, root.Q("carpentry").style.display.value);
        }

        [UnityTest]
        public IEnumerator OvershootCostsOneStar()
        {
            yield return PerfectFit();
            yield return Secure(2, true);
        }

        [UnityTest]
        public IEnumerator FirstFit()
        {
            yield return PerfectFit();
            yield return Secure(3);
        }

        private IEnumerator PerfectFit()
        {
            yield return StartCarving();
            for (int j = 0; j < 2; j++)
            {
                Chop("Widen" + j, 2);
                Chop("Deepen" + j, 2);
            }
            yield return Lower();
        }

        [UnityTest]
        public IEnumerator AdjustBothJoints()
        {
            yield return StartCarving();
            yield return Lower();
            Click(Next);
            for (int j = 0; j < 2; j++)
            {
                Chop("Widen" + j, 2);
                Chop("Deepen" + j, 2);
            }
            yield return Lower();
            yield return Secure(1);
        }

        [UnityTest]
        public IEnumerator AdjustOneJoint()
        {
            yield return StartCarving();
            Chop("Widen0", 2);
            Chop("Deepen0", 2);
            yield return Lower();
            Assert.That(root.Q<Label>("carpentry-hint").text, Does.Contain("too narrow"));
            Click(Next);
            Chop("Widen1", 2);
            yield return Lower();
            Assert.That(root.Q<Label>("carpentry-hint").text, Does.Contain("too shallow"));
            Click(Next);
            Chop("Deepen1", 3);
            yield return Lower();
            Assert.That(root.Q<Label>("carpentry-hint").text, Does.Contain("oversized"));
            Click(Next);
            Click(root.Q<Button>("undo"));
            yield return Lower();
            yield return Secure(2);
        }
    }
}
