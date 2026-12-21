using System.Collections.Generic;
using System.Linq;
using PhoenicianJourney.Trade;
using UnityEngine;
using UnityEngine.UIElements;

namespace PhoenicianJourney.UI
{
    public sealed partial class VoyageScreen
    {
        private const string StowPrompt = "Drag cargo from the quay to a gold outline on the ship. Select a piece for a clue.";
        private const string SecurePrompt = "Pull the rope from the first ring across the cargo to the matching ring.";

        // Page 58 layout in percentages of the stage, measured from the top left. The bow points left.
        private static readonly Dictionary<CargoPiece, Vector2> QuayCenters = new Dictionary<CargoPiece, Vector2>
        {
            [CargoPiece.ClothA] = new Vector2(15, 75),
            [CargoPiece.ClothB] = new Vector2(15, 87),
            [CargoPiece.Oil] = new Vector2(33, 84),
            [CargoPiece.Cedar] = new Vector2(51, 76),
            [CargoPiece.Beads] = new Vector2(68, 85),
            [CargoPiece.Wine] = new Vector2(82, 76),
        };

        private static readonly Dictionary<CargoSlot, Rect> SlotAreas = new Dictionary<CargoSlot, Rect>
        {
            // Rect(center x, center y, width, height)
            [CargoSlot.SternLockerFore] = new Rect(86, 17, 9, 9),
            [CargoSlot.SternLockerAft] = new Rect(86, 27, 9, 9),
            [CargoSlot.Hatch] = new Rect(66, 39, 14, 10),
            [CargoSlot.ForwardRack] = new Rect(46, 40, 9, 11),
            [CargoSlot.BracedRack] = new Rect(36, 43, 9, 10),
            [CargoSlot.ProtectedChest] = new Rect(76, 29, 8, 8),
        };

        private static readonly Dictionary<CargoSlot, string> SlotNames = new Dictionary<CargoSlot, string>
        {
            [CargoSlot.SternLockerFore] = "Dry stern locker",
            [CargoSlot.SternLockerAft] = "Dry stern locker",
            [CargoSlot.Hatch] = "Hatch to the lower hold",
            [CargoSlot.ForwardRack] = "Padded jar rack",
            [CargoSlot.BracedRack] = "Braced jar rack",
            [CargoSlot.ProtectedChest] = "Protected chest",
        };

        // One pair of rings per cargo group. Both rolls of cloth share one lashing.
        private static readonly Dictionary<VoyageGood, (Vector2 Near, Vector2 Far)> Rings = new Dictionary<VoyageGood, (Vector2, Vector2)>
        {
            // Above and below the two rolls, so the rope runs across both of them.
            [VoyageGood.Cloth] = (new Vector2(86, 11.5f), new Vector2(86, 32.5f)),
            [VoyageGood.Cedar] = (new Vector2(58, 39), new Vector2(74, 39)),
            [VoyageGood.Wine] = (new Vector2(43, 32.5f), new Vector2(49, 47.5f)),
            [VoyageGood.Oil] = (new Vector2(31, 37.5f), new Vector2(41, 48.5f)),
            [VoyageGood.Beads] = (new Vector2(71.5f, 24.5f), new Vector2(80.5f, 33.5f)),
        };

        private static readonly Dictionary<VoyageGood, (string Art, float Width)> PieceArt = new Dictionary<VoyageGood, (string, float)>
        {
            [VoyageGood.Cloth] = ("cloth", 9f),
            [VoyageGood.Cedar] = ("cedar", 12f),
            [VoyageGood.Wine] = ("wine", 7f),
            [VoyageGood.Oil] = ("oil", 8f),
            [VoyageGood.Beads] = ("beads", 7f),
        };

        private const float RingSize = 2.8f;
        private const float StageAspect = 1366f / 768f;

        private CargoPiece? selectedPiece;
        private CargoPiece? draggedPiece;
        private LashingRing? selectedRing;
        private LashingRing? ropeStart;
        private Vector2? liveRopeEnd;

        private static float HeightFor(string art, float width)
        {
            var texture = Art(art);
            float ratio = texture == null ? 1f : (float)texture.height / texture.width;
            return width * StageAspect * ratio;
        }

        private static string Capitalize(string text) => string.IsNullOrEmpty(text) ? text : char.ToUpperInvariant(text[0]) + text.Substring(1);

        private void ShowDeckToolbar(bool undo)
        {
            toolbar.style.display = DisplayStyle.Flex;
            while (toolbar.childCount > 1)
            {
                toolbar.RemoveAt(1);
            }

            var letter = new Button(() => ShowLetter(null)) { text = "Read letter", name = "voyage-letter" };
            toolbar.Add(letter);
            if (undo)
            {
                var undoButton = new Button(UndoLast) { text = "Undo last", name = "voyage-undo" };
                undoButton.SetEnabled(session.PlacedCount > 0);
                toolbar.Add(undoButton);
            }

            toolbar.Add(new Button(Close) { text = "Back to harbor", name = "voyage-exit" });
        }

        // Stow

        private void ShowStow()
        {
            SetArt("p58-deck");
            card.AddToClassList("voyage-card-top");
            heading.text = "Load the ship";
            hint.text = StowPrompt;
            ShowDeckToolbar(undo: true);
            counter.text = $"Loaded {session.PlacedCount} / {VoyageOrder.PieceCount}";
            AddTipsToggle();

            foreach (var slot in SlotAreas.Keys)
            {
                AddZone(slot);
            }

            foreach (var piece in VoyageOrder.Pieces)
            {
                AddPiece(piece, interactive: true);
            }

            layer.Q<Button>(className: "voyage-piece")?.Focus();
        }

        private void AddTipsToggle()
        {
            var toggle = AddAction("Hide tips", null, "voyage-tips");
            toggle.clicked += () =>
            {
                bool hidden = hint.style.display == DisplayStyle.None;
                hint.style.display = hidden ? DisplayStyle.Flex : DisplayStyle.None;
                toggle.text = hidden ? "Hide tips" : "Show tips";
            };
            hint.style.display = DisplayStyle.Flex;
        }

        private void AddZone(CargoSlot slot)
        {
            var area = SlotAreas[slot];
            var zone = new Button(() => OnZoneSelected(slot)) { name = $"zone-{slot}", tooltip = SlotNames[slot] };
            zone.AddToClassList("voyage-zone");
            zone.style.left = P(area.x - area.width / 2f);
            zone.style.top = P(area.y - area.height / 2f);
            zone.style.width = P(area.width);
            zone.style.height = P(area.height);
            if (VoyageOrder.Pieces.Any(piece => session.SlotOf(piece) == slot))
            {
                zone.AddToClassList("is-filled");
            }
            else
            {
                var label = new Label(SlotNames[slot]) { pickingMode = PickingMode.Ignore };
                label.AddToClassList("voyage-zone-label");
                zone.Add(label);
            }
            layer.Add(zone);
        }

        /// <summary>Draws a piece on the quay, or in its slot once stowed. Below-deck cargo shows as a smaller marker.</summary>
        private VisualElement AddPiece(CargoPiece piece, bool interactive)
        {
            var good = VoyageOrder.GoodOf(piece);
            var info = VoyageOrder.Good(good);
            var (art, width) = PieceArt[good];
            var slot = session.SlotOf(piece);
            Vector2 center;
            if (slot != null)
            {
                var area = SlotAreas[slot.Value];
                center = new Vector2(area.x, area.y);
                width *= slot == CargoSlot.Hatch ? 0.55f : 0.8f;
            }
            else
            {
                center = QuayCenters[piece];
            }

            float height = HeightFor(art, width);
            VisualElement element;
            if (interactive)
            {
                var button = new Button(() => OnPieceSelected(piece));
                button.tooltip = Capitalize(info.LoadName);
                element = button;
            }
            else
            {
                element = new VisualElement { pickingMode = PickingMode.Ignore };
            }

            element.name = $"piece-{piece}";
            element.AddToClassList("voyage-piece");
            element.EnableInClassList("is-stowed", slot != null);
            element.EnableInClassList("is-below-deck", slot == CargoSlot.Hatch);
            element.style.backgroundImage = new StyleBackground(Art(art));
            element.style.left = P(center.x - width / 2f);
            element.style.top = P(center.y - height / 2f);
            element.style.width = P(width);
            element.style.height = P(height);
            layer.Add(element);
            return element;
        }

        private void OnPieceSelected(CargoPiece piece)
        {
            if (view != View.Stow)
            {
                return;
            }

            if (session.SlotOf(piece) != null)
            {
                // Selecting stowed cargo takes it back to the quay, so every placement can be undone.
                if (session.Remove(piece) == VoyageFailure.None)
                {
                    Show(View.Stow);
                    hint.text = $"{Capitalize(VoyageOrder.Good(VoyageOrder.GoodOf(piece)).LoadName)} is back on the quay.";
                    layer.Q<Button>($"piece-{piece}")?.Focus();
                }

                return;
            }

            ClearSelection();
            selectedPiece = piece;
            layer.Q($"piece-{piece}")?.AddToClassList("is-selected");
            var info = VoyageOrder.Good(VoyageOrder.GoodOf(piece));
            hint.text = $"{Capitalize(info.LoadName)}. {info.StowClue}";
        }

        private void OnZoneSelected(CargoSlot slot)
        {
            if (view != View.Stow)
            {
                return;
            }

            if (selectedPiece == null)
            {
                hint.text = $"{SlotNames[slot]}. Select a piece of cargo first, then this place.";
                return;
            }

            TryStow(selectedPiece.Value, slot);
        }

        private void TryStow(CargoPiece piece, CargoSlot slot)
        {
            var result = session.TryPlace(piece, slot);
            var info = VoyageOrder.Good(VoyageOrder.GoodOf(piece));
            Sound(result == VoyageFailure.None ? "cargo-thud" : "cargo-knock");
            switch (result)
            {
                case VoyageFailure.None:
                    if (session.Phase == VoyagePhase.Secure)
                    {
                        Show(View.Secure);
                        return;
                    }

                    Show(View.Stow);
                    hint.text = slot == CargoSlot.Hatch
                        ? "Lowered through the hatch and stowed low in the hold."
                        : $"{Capitalize(info.LoadName)} is stowed.";
                    if (slot == CargoSlot.Hatch)
                    {
                        Flash(layer.Q($"zone-{slot}"), "is-flash");
                    }

                    layer.Query<Button>(className: "voyage-piece").Where(b => !b.ClassListContains("is-stowed")).First()?.Focus();
                    return;
                case VoyageFailure.WrongSlot:
                    ClearSelection();
                    hint.text = info.WrongSlotHint;
                    Flash(layer.Q($"zone-{slot}"), "is-wrong");
                    layer.Q<Button>($"piece-{piece}")?.Focus();
                    return;
                case VoyageFailure.SlotTaken:
                    ClearSelection();
                    hint.text = "That place is already full. Try another.";
                    return;
                default:
                    ClearSelection();
                    return;
            }
        }

        private void Flash(VisualElement element, string className)
        {
            if (element == null)
            {
                return;
            }

            int current = generation;
            element.AddToClassList(className);
            element.schedule.Execute(() =>
            {
                if (current == generation)
                {
                    element.RemoveFromClassList(className);
                }
            }).StartingIn(650);
        }

        private void UndoLast()
        {
            if (session.UndoPlacement(out var removed) != VoyageFailure.None)
            {
                return;
            }

            Show(View.Stow);
            hint.text = $"{Capitalize(VoyageOrder.Good(VoyageOrder.GoodOf(removed)).LoadName)} is back on the quay.";
        }

        private bool BeginPieceDrag(VisualElement target, Vector2 position)
        {
            var button = target?.GetFirstAncestorOfType<Button>() ?? target as Button;
            if (button == null || !button.ClassListContains("voyage-piece") || button.ClassListContains("is-stowed"))
            {
                return false;
            }

            var piece = VoyageOrder.Pieces.FirstOrDefault(p => button.name == $"piece-{p}");
            if (button.name != $"piece-{piece}")
            {
                return false;
            }

            draggedPiece = piece;
            var (art, width) = PieceArt[VoyageOrder.GoodOf(piece)];
            MakeGhost(art, width, StageAspect * ((float)Art(art).height / Art(art).width));
            MoveGhost(position);
            // Shown only once the pointer actually moves, so a plain tap never flashes a copy.
            ghost.style.visibility = Visibility.Hidden;
            return true;
        }

        private void EndPieceDrag(VisualElement hit)
        {
            var piece = draggedPiece;
            draggedPiece = null;
            if (piece == null)
            {
                return;
            }

            // Releasing outside every place never stows anything: the piece stays on the quay.
            var slot = SlotAreas.Keys.Cast<CargoSlot?>().FirstOrDefault(s => hit != null && hit.name == $"zone-{s}");
            if (slot == null)
            {
                hint.text = "Drop it onto a place on the deck. It's back on the quay.";
                return;
            }

            TryStow(piece.Value, slot.Value);
        }

        // Secure

        private void ShowSecure()
        {
            SetArt("p58-deck");
            card.AddToClassList("voyage-card-top");
            heading.text = "Tie everything down";
            hint.text = session.Secured.Count == 0
                ? SecurePrompt + " The dotted rope shows how."
                : SecurePrompt;
            ShowDeckToolbar(undo: true);
            counter.text = $"Secured {session.Secured.Count} / {VoyageOrder.GoodCount}";
            AddTipsToggle();

            foreach (var piece in VoyageOrder.Pieces)
            {
                AddPiece(piece, interactive: false);
            }

            foreach (var good in VoyageOrder.Goods)
            {
                if (session.IsSecured(good))
                {
                    continue;
                }

                AddRing(new LashingRing(good, false));
                AddRing(new LashingRing(good, true));
            }

            layer.Q<Button>(className: "voyage-ring")?.Focus();
        }

        private static Vector2 RingCenter(LashingRing ring) => ring.Far ? Rings[ring.Group].Far : Rings[ring.Group].Near;

        private void AddRing(LashingRing ring)
        {
            var center = RingCenter(ring);
            var button = new Button(() => OnRingSelected(ring))
            {
                name = $"ring-{ring.Group}-{(ring.Far ? "far" : "near")}",
                tooltip = $"Ring beside the {VoyageOrder.Good(ring.Group).Name.ToLowerInvariant()}",
            };
            button.AddToClassList("voyage-ring");
            float height = RingSize * StageAspect;
            button.style.left = P(center.x - RingSize / 2f);
            button.style.top = P(center.y - height / 2f);
            button.style.width = P(RingSize);
            button.style.height = P(height);
            layer.Add(button);
        }

        private LashingRing? RingOf(VisualElement element)
        {
            if (element == null || !element.ClassListContains("voyage-ring"))
            {
                return null;
            }

            foreach (var good in VoyageOrder.Goods)
            {
                foreach (bool far in new[] { false, true })
                {
                    if (element.name == $"ring-{good}-{(far ? "far" : "near")}")
                    {
                        return new LashingRing(good, far);
                    }
                }
            }

            return null;
        }

        private void OnRingSelected(LashingRing ring)
        {
            if (view != View.Secure)
            {
                return;
            }

            if (selectedRing == null)
            {
                ClearSelection();
                selectedRing = ring;
                layer.Q(RingName(ring))?.AddToClassList("is-selected");
                hint.text = $"Now select the ring on the other side of the {VoyageOrder.Good(ring.Group).Name.ToLowerInvariant()}.";
                return;
            }

            var start = selectedRing.Value;
            ClearSelection();
            TryTie(start, ring);
        }

        private static string RingName(LashingRing ring) => $"ring-{ring.Group}-{(ring.Far ? "far" : "near")}";

        private void TryTie(LashingRing start, LashingRing end)
        {
            var tied = session.TrySecure(start, end);
            if (tied == VoyageFailure.None)
            {
                Sound("rope-tie");
            }

            switch (tied)
            {
                case VoyageFailure.None:
                    if (session.Phase == VoyagePhase.Match)
                    {
                        Show(View.MatchIntro);
                        return;
                    }

                    Show(View.Secure);
                    hint.text = $"The {VoyageOrder.Good(start.Group).Name.ToLowerInvariant()} won't shift now.";
                    return;
                case VoyageFailure.WrongRing:
                    hint.text = start.Equals(end)
                        ? "That's the same ring. Pull the rope across the cargo to the ring on the other side."
                        : "That ring holds different cargo. Each rope crosses one load, from ring to matching ring.";
                    return;
                case VoyageFailure.AlreadySecured:
                    hint.text = "That load is already tied down.";
                    return;
                default:
                    hint.text = SecurePrompt;
                    return;
            }
        }

        private bool BeginRopeDrag(VisualElement target, Vector2 position)
        {
            var button = target as Button ?? target?.GetFirstAncestorOfType<Button>();
            var ring = RingOf(button);
            if (ring == null)
            {
                return false;
            }

            ropeStart = ring;
            liveRopeEnd = StagePercent(position);
            return true;
        }

        private void EndRopeDrag(VisualElement hit)
        {
            var start = ropeStart;
            ropeStart = null;
            liveRopeEnd = null;
            if (start == null)
            {
                return;
            }

            var end = RingOf(hit);
            if (end == null)
            {
                // A wrong endpoint only pulls the live rope back; ties already made stay.
                hint.text = "The rope slipped back. Drop it on the matching ring across the cargo.";
                return;
            }

            ClearSelection();
            TryTie(start.Value, end.Value);
        }

        // Drawing: tied ropes, the dotted demonstration and the live rope; route lines on the map.

        private void DrawRopes(MeshGenerationContext context)
        {
            var size = ropes.contentRect.size;
            if (size.x <= 0 || size.y <= 0)
            {
                return;
            }

            Vector2 Px(Vector2 percent) => new Vector2(percent.x / 100f * size.x, percent.y / 100f * size.y);
            var painter = context.painter2D;
            if (view == View.Secure)
            {
                foreach (var good in session.Secured)
                {
                    DrawRope(painter, Px(Rings[good].Near), Px(Rings[good].Far), dashed: false);
                }

                if (session.Secured.Count == 0 && ropeStart == null)
                {
                    DrawRope(painter, Px(Rings[VoyageGood.Cloth].Near), Px(Rings[VoyageGood.Cloth].Far), dashed: true);
                }

                if (ropeStart != null && liveRopeEnd != null)
                {
                    DrawRope(painter, Px(RingCenter(ropeStart.Value)), Px(liveRopeEnd.Value), dashed: false);
                }
            }
            else
            {
                DrawMapLines(painter, Px);
            }
        }

        private static void DrawRope(Painter2D painter, Vector2 from, Vector2 to, bool dashed)
        {
            var mid = (from + to) / 2f;
            var dir = to - from;
            var normal = new Vector2(-dir.y, dir.x).normalized;
            var control = mid + normal * Mathf.Max(6f, dir.magnitude * 0.12f);
            if (normal.y < 0)
            {
                control = mid - normal * Mathf.Max(6f, dir.magnitude * 0.12f);
            }

            if (dashed)
            {
                painter.strokeColor = new Color32(255, 241, 214, 230);
                painter.lineWidth = 3f;
                const int segments = 16;
                for (int i = 0; i < segments; i += 2)
                {
                    painter.BeginPath();
                    painter.MoveTo(Quadratic(from, control, to, i / (float)segments));
                    painter.LineTo(Quadratic(from, control, to, (i + 1) / (float)segments));
                    painter.Stroke();
                }

                return;
            }

            painter.lineCap = LineCap.Round;
            painter.strokeColor = new Color32(70, 42, 24, 255);
            painter.lineWidth = 6f;
            painter.BeginPath();
            painter.MoveTo(from);
            painter.QuadraticCurveTo(control, to);
            painter.Stroke();
            painter.strokeColor = new Color32(214, 176, 112, 255);
            painter.lineWidth = 3.5f;
            painter.BeginPath();
            painter.MoveTo(from);
            painter.QuadraticCurveTo(control, to);
            painter.Stroke();
        }

        private static Vector2 Quadratic(Vector2 a, Vector2 c, Vector2 b, float t) =>
            (1 - t) * (1 - t) * a + 2 * (1 - t) * t * c + t * t * b;
    }
}
