using System.Collections;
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
    /// Drives the Sprint 4 voyage screen through its real buttons and pointer events: a clean
    /// three-star playthrough, a playthrough with mistakes, dragging, and closing and reopening.
    /// </summary>
    public sealed class VoyageScreenTests
    {
        private GameObject host;
        private VisualElement root;
        private VoyageSession session;
        private VoyageScreen screen;
        private int dispatched;
        private int closed;

        [UnitySetUp]
        public IEnumerator Setup()
        {
            host = new GameObject("Voyage", typeof(AudioListener));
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
            frame.style.width = 1024;
            frame.style.height = 576;
            root.Add(frame);
            session = new VoyageSession();
            session.UpdateWorkshops(true, true);
            dispatched = 0;
            closed = 0;
            screen = new VoyageScreen(frame, session, () => dispatched++);
            screen.Open(() => closed++);
            yield return null;
        }

        [TearDown]
        public void Close()
        {
            VoyageScreen.ReduceMotion = false;
            Object.Destroy(host);
        }

        private Button Find(string name)
        {
            var button = root.Q<Button>(name);
            Assert.That(button, Is.Not.Null, $"button {name}");
            return button;
        }

        private void Click(string name)
        {
            var button = Find(name);
            Assert.That(button.enabledInHierarchy, Is.True, $"{name} should be enabled");
            using var submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }

        private string Hint => root.Q<Label>("voyage-hint").text;
        private string Counter => root.Q<Label>("voyage-count").text;

        private void Escape()
        {
            var target = root.Q("voyage").Query<Button>().ToList().First(b => b.enabledInHierarchy);
            using var key = KeyDownEvent.GetPooled('\0', KeyCode.Escape, EventModifiers.None);
            key.target = target;
            target.SendEvent(key);
        }

        private void Pointer(EventType type, VisualElement target, Vector2 position)
        {
            var evt = new Event { type = type, mousePosition = position, button = 0 };
            using EventBase input = type switch
            {
                EventType.MouseDown => PointerDownEvent.GetPooled(evt),
                EventType.MouseUp => PointerUpEvent.GetPooled(evt),
                _ => PointerMoveEvent.GetPooled(evt),
            };
            input.target = target;
            target.SendEvent(input);
        }

        private IEnumerator Drag(string from, Vector2 to)
        {
            var source = Find(from);
            var start = source.worldBound.center;
            Pointer(EventType.MouseDown, source, start);
            yield return null;
            Pointer(EventType.MouseDrag, source, Vector2.Lerp(start, to, 0.5f));
            Pointer(EventType.MouseDrag, source, to);
            Pointer(EventType.MouseUp, source, to);
            yield return null;
        }

        private IEnumerator PassBriefing()
        {
            Click("voyage-continue");
            yield return null;
            Click("voyage-continue");
            yield return null;
            Click("voyage-start-loading");
            yield return null;
        }

        private IEnumerator StowAll()
        {
            var plan = new (CargoPiece, CargoSlot)[]
            {
                (CargoPiece.ClothB, CargoSlot.SternLockerFore),
                (CargoPiece.ClothA, CargoSlot.SternLockerAft),
                (CargoPiece.Cedar, CargoSlot.Hatch),
                (CargoPiece.Wine, CargoSlot.ForwardRack),
                (CargoPiece.Oil, CargoSlot.BracedRack),
                (CargoPiece.Beads, CargoSlot.ProtectedChest),
            };
            foreach (var (piece, slot) in plan)
            {
                Click($"piece-{piece}");
                yield return null;
                Click($"zone-{slot}");
                yield return null;
            }
        }

        private IEnumerator SecureAll()
        {
            foreach (var good in VoyageOrder.Goods)
            {
                Click($"ring-{good}-near");
                yield return null;
                Click($"ring-{good}-far");
                yield return null;
            }
        }

        private IEnumerator Assign(VoyageGood good, VoyagePort port)
        {
            Click($"good-{good}");
            yield return null;
            Click($"port-{port}");
            yield return null;
        }

        private IEnumerator Route(params VoyagePort[] stops)
        {
            foreach (var stop in stops)
            {
                Click($"port-{stop}");
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator EachStepSpeaksOnceAndMerchantsSpeakTheirRequests()
        {
            screen.Close();
            root.Clear();
            var frame = new VisualElement();
            frame.style.width = 1024;
            frame.style.height = 576;
            root.Add(frame);
            var audio = host.AddComponent<Audio.StoryAudio>();
            yield return null;
            session = new VoyageSession();
            session.UpdateWorkshops(true, true);
            screen = new VoyageScreen(frame, session, () => dispatched++, null, audio);
            screen.Open(() => closed++);
            yield return null;

            Assert.That(audio.CurrentVoice, Is.EqualTo("voyage-briefing-1"), "the foreman greets the player as loading opens");
            Click("voyage-continue");
            yield return null;
            Assert.That(audio.CurrentVoice, Is.EqualTo("voyage-briefing-2"));
            Click("voyage-continue");
            yield return null;
            Assert.That(audio.CurrentVoice, Is.EqualTo("voyage-briefing-3"));
            Click("voyage-start-loading");
            yield return null;
            Assert.That(audio.CurrentVoice, Is.EqualTo("voyage-load"));
            yield return StowAll();
            Assert.That(audio.CurrentVoice, Is.EqualTo("voyage-tie"));
            yield return SecureAll();
            Assert.That(audio.CurrentVoice, Is.EqualTo("voyage-match"));
            Click("voyage-open-map");
            yield return null;
            Assert.That(audio.CurrentVoice, Is.EqualTo("voyage-match"));

            Click($"port-{VoyagePort.Gadir}");
            yield return null;
            Assert.That(audio.CurrentVoice, Is.EqualTo("merchant-gadir"));
            Click($"good-{VoyageGood.Beads}");
            yield return null;
            foreach (var good in VoyageOrder.Goods.Where(g => g != VoyageGood.Beads))
            {
                yield return Assign(good, VoyageOrder.Good(good).Destination);
            }

            Click("voyage-check");
            yield return null;
            Assert.That(audio.CurrentVoice, Is.EqualTo("voyage-route"));
            yield return Route(VoyageOrder.PreferredRoute.Take(4).ToArray());
            Assert.That(audio.CurrentVoice, Is.EqualTo("voyage-route"), "choosing stops stays quiet");
            yield return Route(VoyageOrder.PreferredRoute.Last());
            Assert.That(audio.CurrentVoice, Is.EqualTo("voyage-route-ready"));

            Click("voyage-set-sail");
            yield return null;
            Assert.That(audio.CurrentVoice, Is.Null, "sailing cuts the foreman off");
            Click("voyage-skip");
            yield return null;
            Assert.That(audio.CurrentVoice, Is.EqualTo("voyage-results"));
            Click("voyage-head-home");
            yield return null;
            Assert.That(audio.CurrentVoice, Is.EqualTo("voyage-head-home"));
            screen.Close();
            Assert.That(audio.CurrentVoice, Is.Null, "closing the screen stops speech");
        }

        [UnityTest]
        public IEnumerator PerfectPlayEarnsThreeStarsAndReturnsOnce()
        {
            foreach (var art in new[] { "p48-greeting", "p49-briefing", "p50-instructions", "p52-map", "p58-deck", "vessel", "cloth", "cedar", "wine", "oil", "beads" })
            {
                Assert.IsNotNull(Resources.Load<Texture2D>("Harbor2D/Voyage/" + art), art);
            }

            int returns = 0;
            session.ReturnStarted += _ => returns++;
            yield return PassBriefing();
            Assert.That(Counter, Is.EqualTo("Loaded 0 / 6"));
            yield return StowAll();
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Secure));
            Assert.That(Counter, Is.EqualTo("Secured 0 / 5"));
            yield return SecureAll();
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Match));

            Click("voyage-open-map");
            yield return null;
            foreach (var good in VoyageOrder.Goods)
            {
                yield return Assign(good, VoyageOrder.Good(good).Destination);
            }

            Assert.That(Counter, Is.EqualTo("Matched 5 / 5"));
            Click("voyage-check");
            yield return null;
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Route));

            Assert.That(Find("voyage-set-sail").enabledSelf, Is.False);
            yield return Route(VoyageOrder.PreferredRoute.ToArray());
            Assert.That(Hint, Does.Contain("extra sailing 0"));
            Click("voyage-set-sail");
            yield return null;
            Assert.That(dispatched, Is.EqualTo(1));
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Sailing));

            Click("voyage-skip");
            yield return null;
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Delivered));
            Assert.That(session.Receipts.Count, Is.EqualTo(5));
            for (int i = 1; i <= 3; i++)
            {
                Assert.That(root.Q($"voyage-star-{i}").ClassListContains("is-earned"), Is.True, $"star {i}");
            }

            Click("voyage-head-home");
            yield return null;
            Click("voyage-skip");
            yield return null;
            Assert.That(returns, Is.EqualTo(1));
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Returning));
            Assert.That(root.Q<Label>("voyage-heading").text, Is.EqualTo("Homeward bound"));
            Click("voyage-exit");
            Assert.That(closed, Is.EqualTo(1));
            Assert.That(dispatched, Is.EqualTo(1), "deliveries never dispatch twice");
        }

        [UnityTest]
        public IEnumerator MistakesAreRecoverableAndCostOnlyStars()
        {
            yield return PassBriefing();

            // A wrong drop explains itself and leaves the cloth on the quay.
            Click("piece-ClothA");
            yield return null;
            Click("zone-Hatch");
            yield return null;
            Assert.That(Hint, Does.Contain("Where does the letter say to keep the cloth dry"));
            Assert.That(session.PlacedCount, Is.Zero);

            // Reading the letter keeps the view and progress.
            Click("piece-Wine");
            yield return null;
            Click("zone-ForwardRack");
            yield return null;
            Click("voyage-letter");
            yield return null;
            Assert.That(root.Q("voyage-letter-overlay"), Is.Not.Null);
            Assert.That(root.Q<Label>("voyage-letter-line-3").ClassListContains("is-relevant"), Is.True);
            Click("voyage-overlay-close");
            yield return null;
            Assert.That(root.Q("voyage-letter-overlay"), Is.Null);
            Assert.That(Counter, Is.EqualTo("Loaded 1 / 6"));

            // Closing and reopening resumes loading without the briefing.
            Click("voyage-exit");
            Assert.That(closed, Is.EqualTo(1));
            screen.Open(() => closed++);
            yield return null;
            Assert.That(root.Q<Label>("voyage-heading").text, Is.EqualTo("Load the ship"));
            Assert.That(Counter, Is.EqualTo("Loaded 1 / 6"));

            session.Remove(CargoPiece.Wine);
            screen.Close();
            screen.Open(() => {});
            yield return null;
            yield return StowAll();

            // A rope dropped on empty deck slips back; the tie isn't made.
            var empty = root.Q("voyage-stage").worldBound.center + new Vector2(0, 200);
            yield return Drag("ring-Cedar-near", empty);
            Assert.That(Hint, Does.Contain("slipped back"));
            Assert.That(session.Secured.Count, Is.Zero);
            Click("ring-Wine-near");
            yield return null;
            Click("ring-Oil-far");
            yield return null;
            Assert.That(Hint, Does.Contain("different cargo"));
            Assert.That(session.Secured.Count, Is.Zero);
            yield return SecureAll();

            Click("voyage-open-map");
            yield return null;
            yield return Assign(VoyageGood.Cloth, VoyagePort.Kition);
            yield return Assign(VoyageGood.Cedar, VoyagePort.Egypt);
            yield return Assign(VoyageGood.Wine, VoyagePort.Caere);
            yield return Assign(VoyageGood.Oil, VoyagePort.Carthage);
            yield return Assign(VoyageGood.Beads, VoyagePort.Gadir);
            Click("voyage-check");
            yield return null;
            Assert.That(Hint, Does.Contain("marked in red"));
            Assert.That(root.Q($"port-{VoyagePort.Caere}").ClassListContains("is-wrong"), Is.True);
            Assert.That(root.Q($"port-{VoyagePort.Kition}").ClassListContains("is-wrong"), Is.False);
            Assert.That(Hint, Does.Not.Contain("Carthage wants"), "hints never give the answer away");

            // Remove still empties a merchant, and the cargo goes back to the tray.
            Click($"port-{VoyagePort.Gadir}");
            yield return null;
            Click("voyage-merchant-remove");
            yield return null;
            Assert.That(session.AssignmentOf(VoyageGood.Beads), Is.Null);
            yield return Assign(VoyageGood.Beads, VoyagePort.Gadir);

            // One drop on a red port swaps the two wrong cargoes; the other matches stay.
            yield return Assign(VoyageGood.Oil, VoyagePort.Caere);
            Assert.That(Hint, Does.Contain("wine moved to Carthage"));
            Assert.That(session.AssignmentOf(VoyageGood.Wine), Is.EqualTo(VoyagePort.Carthage));
            Assert.That(session.AssignmentOf(VoyageGood.Cloth), Is.EqualTo(VoyagePort.Kition));
            Click("voyage-check");
            yield return null;
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Route));

            yield return Route(VoyagePort.Carthage, VoyagePort.Kition, VoyagePort.Kition);
            Assert.That(Hint, Does.Contain("already on the route"));
            yield return Route(VoyagePort.Egypt, VoyagePort.Caere, VoyagePort.Gadir);
            Assert.That(Hint, Does.Contain("extra sailing 4"));
            Click("voyage-set-sail");
            yield return null;
            Click("voyage-skip");
            yield return null;
            Assert.That(root.Q("voyage-star-1").ClassListContains("is-earned"), Is.True);
            Assert.That(root.Q("voyage-star-2").ClassListContains("is-earned"), Is.False);
            Assert.That(root.Q("voyage-star-3").ClassListContains("is-earned"), Is.False);
            Assert.That(session.Result.Stars, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator DropZonesAreVisibleBeforeSelectionAndAfterUndo()
        {
            yield return PassBriefing();
            void CheckZones()
            {
                var zones = root.Query<Button>(className: "voyage-zone").ToList();
                Assert.That(zones.Count, Is.EqualTo(VoyageOrder.PieceCount));
                foreach (var zone in zones)
                {
                    Assert.That(zone.resolvedStyle.borderTopColor.a, Is.GreaterThan(0.5f), zone.name);
                    Assert.That(zone.resolvedStyle.borderTopWidth, Is.Positive, zone.name);
                    var label = zone.Q<Label>(className: "voyage-zone-label");
                    Assert.That(label.text, Is.EqualTo(zone.tooltip));
                    Assert.That(label.worldBound.height, Is.Positive, zone.name);
                    Assert.That(label.pickingMode, Is.EqualTo(PickingMode.Ignore));
                }
            }

            CheckZones();
            Click("piece-Cedar");
            Click("zone-Hatch");
            yield return null;
            Assert.That(Find("zone-Hatch").Q(className: "voyage-zone-label"), Is.Null);
            Assert.That(root.Query(className: "voyage-zone-label").ToList().Count, Is.EqualTo(5));
            Click("voyage-undo");
            yield return null;
            CheckZones();
        }

        [UnityTest]
        public IEnumerator DraggingPlacesOnlyOnAZone()
        {
            yield return PassBriefing();
            var stage = root.Q("voyage-stage").worldBound;
            yield return Drag("piece-Beads", new Vector2(stage.xMin + 5, stage.yMin + 5));
            Assert.That(session.PlacedCount, Is.Zero, "releasing off the ship never places cargo");
            Assert.That(Hint, Does.Contain("back on the quay"));

            yield return Drag("piece-Beads", Find("zone-ProtectedChest").worldBound.center);
            Assert.That(session.SlotOf(CargoPiece.Beads), Is.EqualTo(CargoSlot.ProtectedChest));
            Assert.That(Counter, Is.EqualTo("Loaded 1 / 6"));

            yield return Drag("piece-Cedar", Find("zone-ForwardRack").worldBound.center);
            Assert.That(session.SlotOf(CargoPiece.Cedar), Is.Null);
            Assert.That(Hint, Does.Contain("Where does the letter say to lash the cedar"));
        }

        [UnityTest]
        public IEnumerator EscapeClosesOverlayThenSelectionThenScreen()
        {
            yield return PassBriefing();
            Click("voyage-letter");
            yield return null;
            Escape();
            yield return null;
            Assert.That(root.Q("voyage-letter-overlay"), Is.Null, "the overlay closes first");
            Assert.That(closed, Is.Zero);

            Click("piece-Oil");
            yield return null;
            Assert.That(root.Q("piece-Oil").ClassListContains("is-selected"), Is.True);
            Escape();
            yield return null;
            Assert.That(root.Q("piece-Oil").ClassListContains("is-selected"), Is.False);
            Assert.That(closed, Is.Zero);

            Escape();
            yield return null;
            Assert.That(closed, Is.EqualTo(1));
            Assert.That(screen.IsOpen, Is.False);
        }

        [UnityTest]
        public IEnumerator SailingResumesFromTheLastDeliveredStop()
        {
            yield return PassBriefing();
            yield return StowAll();
            yield return SecureAll();
            Click("voyage-open-map");
            yield return null;
            foreach (var good in VoyageOrder.Goods)
            {
                yield return Assign(good, VoyageOrder.Good(good).Destination);
            }

            Click("voyage-check");
            yield return null;
            yield return Route(VoyageOrder.PreferredRoute.ToArray());
            Click("voyage-set-sail");
            yield return null;

            // Let the ship reach at least one stop, then leave mid-voyage.
            float waited = 0;
            while (session.Delivered == 0 && waited < 8f)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }

            Assert.That(session.Delivered, Is.GreaterThan(0), "the ship reaches Kition");
            int delivered = session.Delivered;
            Click("voyage-exit");
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.That(session.Delivered, Is.EqualTo(delivered), "no deliveries while the screen is closed");

            screen.Open(() => {});
            yield return null;
            Assert.That(root.Q<Label>("voyage-heading").text, Is.EqualTo("Under sail"));
            Click("voyage-skip");
            yield return null;
            Assert.That(session.Receipts.Count, Is.EqualTo(5));
            Assert.That(session.Receipts.Distinct().Count(), Is.EqualTo(5), "each stop is delivered once");
            Assert.That(dispatched, Is.EqualTo(1));
        }
    }
}
