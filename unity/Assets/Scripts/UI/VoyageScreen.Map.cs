using System;
using System.Collections.Generic;
using System.Linq;
using PhoenicianJourney.Trade;
using UnityEngine;
using UnityEngine.UIElements;

namespace PhoenicianJourney.UI
{
    public sealed partial class VoyageScreen
    {
        private const string MatchPrompt =
            "Drag a cargo onto a merchant's port, or select a port and then a cargo. One kind of cargo for each stop.";

        /// <summary>When true, the ship jumps between stops instead of sailing. Skip voyage does the same on demand.</summary>
        public static bool ReduceMotion { get; set; }

        // Page 52: port dots, as percentages of the map.
        private static readonly Dictionary<VoyagePort, Vector2> PortCenters = new Dictionary<VoyagePort, Vector2>
        {
            [VoyagePort.Byblos] = new Vector2(91.2f, 38.5f),
            [VoyagePort.Kition] = new Vector2(78.3f, 50.7f),
            [VoyagePort.Egypt] = new Vector2(78.3f, 69.4f),
            [VoyagePort.Carthage] = new Vector2(40.2f, 55.2f),
            [VoyagePort.Caere] = new Vector2(49.2f, 44.5f),
            [VoyagePort.Gadir] = new Vector2(8.7f, 51.0f),
        };

        // Sea lanes between neighbouring ports along the corridor, checked by hand against page 52 so the
        // ship stays on water. A leg between distant ports joins the lanes in between. These are schematic
        // lanes for the illustration, never used to measure distance.
        private static readonly Vector2[][] CorridorLanes =
        {
            new[] { new Vector2(91.2f, 38.5f), new Vector2(86.5f, 43.0f), new Vector2(81.5f, 47.5f), new Vector2(78.3f, 50.7f) },
            new[] { new Vector2(78.3f, 50.7f), new Vector2(81.2f, 50.2f), new Vector2(83.2f, 56.5f), new Vector2(81.5f, 63.0f), new Vector2(78.3f, 69.4f) },
            new[] { new Vector2(78.3f, 69.4f), new Vector2(72.0f, 63.0f), new Vector2(62.0f, 57.5f), new Vector2(52.0f, 53.5f), new Vector2(44.5f, 52.0f), new Vector2(40.2f, 55.2f) },
            new[] { new Vector2(40.2f, 55.2f), new Vector2(43.5f, 51.0f), new Vector2(46.5f, 47.5f), new Vector2(49.2f, 44.5f) },
            new[] { new Vector2(49.2f, 44.5f), new Vector2(45.0f, 46.0f), new Vector2(36.0f, 45.5f), new Vector2(26.0f, 47.0f), new Vector2(17.0f, 49.5f), new Vector2(8.7f, 51.0f) },
        };

        private static readonly Dictionary<VoyageGood, string> IconArt = new Dictionary<VoyageGood, string>
        {
            [VoyageGood.Cloth] = "icon-cloth",
            [VoyageGood.Cedar] = "icon-cedar",
            [VoyageGood.Wine] = "wine", // jar art; the designer's barrel icon is kept only as a reference
            [VoyageGood.Oil] = "icon-oil",
            [VoyageGood.Beads] = "icon-beads",
        };

        private const float PortSize = 3.6f;
        private const float ShipWidth = 6.5f;
        private const float SailSpeed = 28f; // map percent per second, in width-equivalent units

        private VoyageGood? selectedGood;
        private VoyageGood? draggedGood;
        private VoyagePort? selectedPort;
        private VisualElement merchantCard;
        private VisualElement ship;
        private IVisualElementScheduledItem animation;
        private readonly HashSet<VoyageGood> flaggedGoods = new HashSet<VoyageGood>();

        /// <summary>Points from one port to another along the corridor lanes, in either direction.</summary>
        internal static List<Vector2> PathBetween(VoyagePort from, VoyagePort to)
        {
            int a = (int)from;
            int b = (int)to;
            var points = new List<Vector2> { PortCenters[from] };
            if (a == b)
            {
                return points;
            }

            int step = b > a ? 1 : -1;
            for (int i = a; i != b; i += step)
            {
                var lane = step > 0 ? CorridorLanes[i] : CorridorLanes[i - 1].Reverse().ToArray();
                points.AddRange(lane.Skip(1));
            }

            return points;
        }

        private static float Distance(Vector2 a, Vector2 b)
        {
            // Map percentages are not square; compare in width-equivalent units.
            var d = b - a;
            return Mathf.Sqrt(d.x * d.x + (d.y / StageAspect) * (d.y / StageAspect));
        }

        private static float PathLength(IReadOnlyList<Vector2> path)
        {
            float total = 0;
            for (int i = 1; i < path.Count; i++)
            {
                total += Distance(path[i - 1], path[i]);
            }

            return total;
        }

        private static Vector2 PointAlong(IReadOnlyList<Vector2> path, float distance, out Vector2 heading)
        {
            heading = Vector2.left;
            for (int i = 1; i < path.Count; i++)
            {
                float segment = Distance(path[i - 1], path[i]);
                if (distance <= segment || i == path.Count - 1)
                {
                    float t = segment <= 0 ? 1 : Mathf.Clamp01(distance / segment);
                    heading = path[i] - path[i - 1];
                    return Vector2.Lerp(path[i - 1], path[i], t);
                }

                distance -= segment;
            }

            return path[path.Count - 1];
        }

        // Markers

        private void DrawPortMarkers(bool interactive)
        {
            foreach (var port in PortCenters.Keys)
            {
                var center = PortCenters[port];
                float height = PortSize * StageAspect;
                VisualElement marker;
                if (interactive && port != VoyagePort.Byblos)
                {
                    var button = new Button(() => OnPortSelected(port))
                    {
                        tooltip = VoyageOrder.Port(port).Name,
                    };
                    marker = button;
                }
                else
                {
                    marker = new VisualElement { pickingMode = PickingMode.Ignore };
                }

                marker.name = $"port-{port}";
                marker.AddToClassList("voyage-port");
                marker.EnableInClassList("is-origin", port == VoyagePort.Byblos);
                marker.EnableInClassList("is-wrong", view == View.Match
                    && session.GoodAssignedTo(port) is VoyageGood held && flaggedGoods.Contains(held));
                marker.style.left = P(center.x - PortSize / 2f);
                marker.style.top = P(center.y - height / 2f);
                marker.style.width = P(PortSize);
                marker.style.height = P(height);
                layer.Add(marker);

                var assigned = session.GoodAssignedTo(port);
                if (assigned != null && view != View.Explore)
                {
                    AddBadgeIcon(port, assigned.Value);
                }
            }
        }

        private void AddBadgeIcon(VoyagePort port, VoyageGood good)
        {
            var center = PortCenters[port];
            const float width = 4.2f;
            float height = HeightFor(IconArt[good], width);
            var icon = new VisualElement { name = $"badge-{port}", pickingMode = PickingMode.Ignore };
            icon.AddToClassList("voyage-badge");
            icon.style.backgroundImage = new StyleBackground(Art(IconArt[good]));
            // To the right of the dot: the printed port names sit above or below the dots.
            icon.style.left = P(center.x + PortSize / 2f + 0.4f);
            icon.style.top = P(center.y - height / 2f);
            icon.style.width = P(width);
            icon.style.height = P(height);
            if (good == VoyageGood.Cloth)
            {
                var count = new Label("×2") { pickingMode = PickingMode.Ignore };
                count.AddToClassList("voyage-count-badge");
                icon.Add(count);
            }

            layer.Add(icon);
        }

        private void PlaceShipAt(VoyagePort port)
        {
            EnsureShip();
            MoveShip(PortCenters[port], Vector2.left);
            // Docked, the ship sits clear of the printed port name: below the dot, except at
            // Carthage and Egypt, whose names are printed below their dots.
            float height = HeightFor("vessel", ShipWidth);
            bool nameBelow = port == VoyagePort.Carthage || port == VoyagePort.Egypt;
            ship.style.top = P(nameBelow ? PortCenters[port].y - height - 1.5f : PortCenters[port].y + 1.5f);
        }

        private void EnsureShip()
        {
            if (ship != null && ship.parent == layer)
            {
                return;
            }

            ship = new VisualElement { name = "voyage-ship", pickingMode = PickingMode.Ignore };
            ship.AddToClassList("voyage-ship");
            ship.style.backgroundImage = new StyleBackground(Art("vessel"));
            ship.style.width = P(ShipWidth);
            ship.style.height = P(HeightFor("vessel", ShipWidth));
            layer.Add(ship);
        }

        private void MoveShip(Vector2 center, Vector2 heading)
        {
            float height = HeightFor("vessel", ShipWidth);
            ship.style.left = P(center.x - ShipWidth / 2f);
            ship.style.top = P(center.y - height * 0.8f);
            // The bow points left in the artwork; mirror it when sailing east.
            if (Mathf.Abs(heading.x) > 0.01f)
            {
                ship.style.scale = new Scale(new Vector3(heading.x > 0 ? -1 : 1, 1, 1));
            }
        }

        // Explore (read-only map, available before loading)

        private void ShowExplore()
        {
            SetArt("p52-map");
            DrawPortMarkers(interactive: true);
            PlaceShipAt(VoyagePort.Byblos);
            card.AddToClassList("voyage-card-side");
            heading.text = "Trade map";
            hint.text = "The ship sails from Byblos. Select a port to meet its merchant. These are the game's reconstructed stops, not a record of one real voyage.";
            AddAction("Read letter", () => ShowLetter(null), "voyage-letter");
            AddAction("Back to harbor", Close, "voyage-exit");
            FocusFirstAction();
        }

        // Match

        private void ShowMatch()
        {
            SetArt("p52-map");
            DrawPortMarkers(interactive: true);
            card.AddToClassList("voyage-card-side");
            int assigned = VoyageOrder.Goods.Count(g => session.AssignmentOf(g) != null);
            // The count lives in the heading here: a corner toolbar would cover the cargo tray.
            heading.text = $"Match goods to merchants · {assigned} / {VoyageOrder.GoodCount}";
            hint.text = MatchPrompt;
            counter.text = $"Matched {assigned} / {VoyageOrder.GoodCount}";
            var check = AddAction("Check manifest", CheckManifest, "voyage-check");
            check.SetEnabled(assigned == VoyageOrder.GoodCount);
            AddAction("Read letter", () => ShowLetter(null), "voyage-letter");
            AddAction("Back to harbor", Close, "voyage-exit");

            var tray = new VisualElement { name = "voyage-tray" };
            tray.AddToClassList("voyage-tray");
            tray.pickingMode = PickingMode.Ignore;
            foreach (var good in VoyageOrder.Goods)
            {
                var button = new Button(() => OnGoodSelected(good)) { name = $"good-{good}", tooltip = VoyageOrder.Good(good).Name };
                button.AddToClassList("voyage-good");
                button.EnableInClassList("is-assigned", session.AssignmentOf(good) != null);
                var image = new VisualElement { pickingMode = PickingMode.Ignore };
                image.AddToClassList("voyage-good-image");
                image.style.backgroundImage = new StyleBackground(Art(IconArt[good]));
                button.Add(image);
                var label = new Label(VoyageOrder.Good(good).Name) { pickingMode = PickingMode.Ignore };
                label.AddToClassList("voyage-good-label");
                button.Add(label);
                if (good == VoyageGood.Cloth)
                {
                    var count = new Label("×2") { pickingMode = PickingMode.Ignore };
                    count.AddToClassList("voyage-count-badge");
                    button.Add(count);
                }

                tray.Add(button);
            }

            layer.Add(tray);
            check.Focus();
            if (!check.enabledSelf)
            {
                layer.Q<Button>(className: "voyage-good")?.Focus();
            }
        }

        private void OnGoodSelected(VoyageGood good)
        {
            if (view != View.Match)
            {
                return;
            }

            if (selectedPort != null)
            {
                Assign(good, selectedPort.Value);
                return;
            }

            ClearSelection();
            selectedGood = good;
            layer.Q($"good-{good}")?.AddToClassList("is-selected");
            hint.text = $"Now select the port of the merchant who wants the {VoyageOrder.Good(good).Name.ToLowerInvariant()}.";
        }

        private void OnPortSelected(VoyagePort port)
        {
            if (view == View.Explore)
            {
                SayMerchant(port);
                ShowMerchant(port, editable: false);
                return;
            }

            if (view == View.Route)
            {
                AddStop(port);
                return;
            }

            if (view != View.Match)
            {
                return;
            }

            if (selectedGood != null)
            {
                Assign(selectedGood.Value, port);
                return;
            }

            ClearSelection();
            selectedPort = port;
            layer.Q($"port-{port}")?.AddToClassList("is-selected");
            SayMerchant(port);
            ShowMerchant(port, editable: true);
            hint.text = $"Now choose a cargo for {VoyageOrder.Port(port).Name}.";
        }

        // Each merchant speaks their request when the player opens their card.
        private void SayMerchant(VoyagePort port) => Say($"merchant-{port.ToString().ToLowerInvariant()}");

        private void Assign(VoyageGood good, VoyagePort port)
        {
            // Dropping a cargo on a port that already has one swaps them, so a wrong match can be
            // fixed in one move even when every merchant has a cargo.
            var result = session.Reassign(good, port, out var displaced);
            string message;
            switch (result)
            {
                case VoyageFailure.None:
                    Sound("coins");
                    flaggedGoods.Remove(good);
                    message = $"{VoyageOrder.Good(good).Name} will go to {VoyageOrder.Port(port).Name}.";
                    if (displaced != null)
                    {
                        flaggedGoods.Remove(displaced.Value);
                        var moved = session.AssignmentOf(displaced.Value);
                        message += moved == null
                            ? $" The {VoyageOrder.Good(displaced.Value).Name.ToLowerInvariant()} went back to the tray."
                            : $" The {VoyageOrder.Good(displaced.Value).Name.ToLowerInvariant()} moved to {VoyageOrder.Port(moved.Value).Name}.";
                    }

                    break;
                default:
                    message = MatchPrompt;
                    break;
            }

            Show(View.Match);
            hint.text = message;
            ShowMerchant(port, editable: true);
        }

        private void ShowMerchant(VoyagePort port, bool editable)
        {
            merchantCard?.RemoveFromHierarchy();
            var info = VoyageOrder.Port(port);
            var wanted = VoyageOrder.GoodFor(port);
            merchantCard = new VisualElement { name = "voyage-merchant" };
            merchantCard.AddToClassList("voyage-merchant");
            // Opposite side of the map from the port, so the card never covers the dot.
            merchantCard.EnableInClassList("is-left", PortCenters[port].x > 50f);
            var title = new Label($"{info.Name} · {info.Region}");
            title.AddToClassList("story-speaker");
            merchantCard.Add(title);
            if (wanted != null)
            {
                merchantCard.Add(new Label($"Merchant: “{VoyageOrder.Good(wanted.Value).MerchantRequest}”") { name = "voyage-merchant-request" });
            }

            var row = new VisualElement();
            row.AddToClassList("story-actions");
            if (editable)
            {
                var held = session.GoodAssignedTo(port);
                merchantCard.Add(new Label(held == null ? "Nothing assigned yet." : $"Assigned: {VoyageOrder.Good(held.Value).Name}")
                {
                    name = "voyage-merchant-assigned",
                });
                if (held != null)
                {
                    row.Add(new Button(() =>
                    {
                        session.Unassign(held.Value);
                        flaggedGoods.Remove(held.Value);
                        Show(View.Match);
                        hint.text = $"{VoyageOrder.Good(held.Value).Name} is back in the tray.";
                        ShowMerchant(port, editable: true);
                    }) { text = "Remove", name = "voyage-merchant-remove" });
                }
            }

            row.Add(new Button(() =>
            {
                merchantCard?.RemoveFromHierarchy();
                merchantCard = null;
                ClearSelection();
                RefreshSelectionHint();
            }) { text = "Close", name = "voyage-merchant-close" });
            merchantCard.Add(row);
            layer.Add(merchantCard);
        }

        private void CheckManifest()
        {
            var result = session.CheckManifest(out var wrong);
            switch (result)
            {
                case VoyageFailure.None:
                    flaggedGoods.Clear();
                    Show(View.Route);
                    hint.text = "Every merchant has the right cargo. " + hint.text;
                    return;
                case VoyageFailure.Mismatch:
                    flaggedGoods.Clear();
                    foreach (var good in wrong)
                    {
                        flaggedGoods.Add(good);
                    }

                    Show(View.Match);
                    hint.text = (wrong.Count == 1 ? "One merchant has" : $"{wrong.Count} merchants have")
                        + " the wrong cargo, marked in red. Click a red port to hear its request again, then drag the right cargo onto it: the two cargoes swap. The letter names the buyers for the cloth and the cedar.";
                    return;
                case VoyageFailure.Incomplete:
                    hint.text = "Give each of the five merchants a cargo before checking.";
                    return;
            }
        }

        private bool BeginIconDrag(VisualElement target, Vector2 position)
        {
            var button = target as Button ?? target?.GetFirstAncestorOfType<Button>();
            if (button == null || !button.ClassListContains("voyage-good"))
            {
                return false;
            }

            var good = VoyageOrder.Goods.FirstOrDefault(g => button.name == $"good-{g}");
            if (button.name != $"good-{good}")
            {
                return false;
            }

            draggedGood = good;
            float width = 5f;
            MakeGhost(IconArt[good], width, StageAspect * ((float)Art(IconArt[good]).height / Art(IconArt[good]).width));
            MoveGhost(position);
            ghost.style.visibility = Visibility.Hidden;
            return true;
        }

        private void EndIconDrag(VisualElement hit)
        {
            var good = draggedGood;
            draggedGood = null;
            if (good == null)
            {
                return;
            }

            var port = PortCenters.Keys.Cast<VoyagePort?>().FirstOrDefault(p => hit != null && hit.name == $"port-{p}");
            if (port == null)
            {
                hint.text = "Drop the cargo on a merchant's port.";
                return;
            }

            Assign(good.Value, port.Value);
        }

        // Route

        private void ShowRoute()
        {
            SetArt("p52-map");
            DrawPortMarkers(interactive: true);
            DrawRouteNumbers();
            card.AddToClassList("voyage-card-side");
            heading.text = "Plan the voyage";
            int extra = session.RouteCost - VoyageOrder.BestRouteCost;
            int chosen = session.Route.Count;
            if (chosen == 0)
            {
                hint.text = "Now plan the voyage. The ship leaves from Byblos. Click the five ports one by one, "
                    + "in the order the ship should visit them.";
            }
            else if (chosen < VoyageOrder.StopCount)
            {
                hint.text = $"Stops chosen: {chosen} / {VoyageOrder.StopCount}. Click the next port. "
                    + $"Sailing so far: {session.RouteCost} steps along the coast.";
            }
            else
            {
                hint.text = $"Route ready: {session.RouteCost} steps, extra sailing {extra}. "
                    + "Press Set sail, or undo stops to try a shorter route.";
            }
            AddAction("Set sail", SetSail, "voyage-set-sail").SetEnabled(session.Route.Count == VoyageOrder.StopCount);
            AddAction("Undo last", () =>
            {
                session.UndoStop();
                Show(View.Route);
            }, "voyage-undo-stop").SetEnabled(session.Route.Count > 0);
            AddAction("Clear route", () =>
            {
                session.ClearRoute();
                Show(View.Route);
            }, "voyage-clear-route").SetEnabled(session.Route.Count > 0);
            AddAction("Review orders", ShowManifest, "voyage-review");
            AddAction("Back to harbor", Close, "voyage-exit");
            var firstPort = layer.Query<Button>(className: "voyage-port").Where(b => !b.ClassListContains("is-stop")).First();
            if (session.Route.Count == VoyageOrder.StopCount)
            {
                actions.Q<Button>("voyage-set-sail")?.Focus();
            }
            else
            {
                firstPort?.Focus();
            }
        }

        private void DrawRouteNumbers()
        {
            AddNumber(VoyagePort.Byblos, 0);
            for (int i = 0; i < session.Route.Count; i++)
            {
                AddNumber(session.Route[i], i + 1);
                layer.Q($"port-{session.Route[i]}")?.AddToClassList("is-stop");
            }
        }

        private void AddNumber(VoyagePort port, int number)
        {
            var center = PortCenters[port];
            var label = new Label(number.ToString()) { name = $"stop-{port}", pickingMode = PickingMode.Ignore };
            label.AddToClassList("voyage-stop-number");
            label.style.left = P(center.x + 1.2f);
            label.style.top = P(center.y - 1f);
            layer.Add(label);
        }

        private void AddStop(VoyagePort port)
        {
            switch (session.AppendStop(port))
            {
                case VoyageFailure.None:
                    Show(View.Route);
                    return;
                case VoyageFailure.RepeatedStop:
                    hint.text = $"{VoyageOrder.Port(port).Name} is already on the route. Each port is visited once. Use Undo last to change the order.";
                    return;
            }
        }

        private void ShowManifest()
        {
            var panel = OpenOverlay("voyage-manifest", "Orders on board");
            foreach (var good in VoyageOrder.Goods)
            {
                var port = session.AssignmentOf(good);
                var line = new Label($"{VoyageOrder.Good(good).Name}{(good == VoyageGood.Cloth ? " ×2" : string.Empty)} → "
                    + (port == null ? "not assigned" : VoyageOrder.Port(port.Value).Name));
                line.AddToClassList("voyage-letter-line");
                panel.Add(line);
            }

            var row = new VisualElement();
            row.AddToClassList("story-actions");
            row.Add(new Button(() =>
            {
                CloseTopOverlay();
                if (session.ReviewManifest() == VoyageFailure.None)
                {
                    Show(View.Match);
                }
            }) { text = "Change a match", name = "voyage-change-match" });
            var close = new Button(CloseTopOverlay) { text = "Back to the route", name = "voyage-overlay-close" };
            row.Add(close);
            panel.Add(row);
            close.Focus();
        }

        private void SetSail()
        {
            var result = session.TryDispatch();
            if (result != VoyageFailure.None)
            {
                hint.text = result == VoyageFailure.RouteIncomplete
                    ? "Add all five stops, each once, before setting sail."
                    : "Something is not ready yet. Check the cargo and the manifest.";
                return;
            }

            dispatched?.Invoke();
            Show(View.Sailing);
            Sound("sail-waves");
        }

        // Sailing, delivery and return

        private List<Vector2> legPath;
        private float legDistance;
        private float lastTick;

        private void ShowSailing()
        {
            SetArt("p52-map");
            DrawPortMarkers(interactive: false);
            card.AddToClassList("voyage-card-side");
            heading.text = "Under sail";
            hint.text = session.Receipts.Count == 0 ? "The ship leaves Byblos." : string.Join("\n", session.Receipts);
            AddAction("Skip voyage", SkipVoyage, "voyage-skip");
            AddAction("Back to harbor", Close, "voyage-exit");
            var from = session.Delivered == 0 ? VoyagePort.Byblos : session.Itinerary[session.Delivered - 1];
            PlaceShipAt(from);
            FocusFirstAction();
            StartLeg();
        }

        private void StartLeg()
        {
            var next = session.NextStop;
            if (next == null)
            {
                Show(View.Results);
                return;
            }

            var from = session.Delivered == 0 ? VoyagePort.Byblos : session.Itinerary[session.Delivered - 1];
            legPath = PathBetween(from, next.Value);
            legDistance = 0;
            ropes.MarkDirtyRepaint();
            if (ReduceMotion)
            {
                ArriveAtStop();
                return;
            }

            Animate(legPath, ArriveAtStop);
        }

        private void Animate(List<Vector2> path, Action arrived, float fraction = 1f)
        {
            StopAnimation();
            int current = generation;
            float total = PathLength(path) * fraction;
            legDistance = 0;
            lastTick = Time.unscaledTime;
            animation = layer.schedule.Execute(() =>
            {
                if (current != generation || ship == null)
                {
                    return;
                }

                float now = Time.unscaledTime;
                legDistance += (now - lastTick) * SailSpeed;
                lastTick = now;
                var point = PointAlong(path, Mathf.Min(legDistance, total), out var direction);
                MoveShip(point, direction);
                ropes.MarkDirtyRepaint();
                if (legDistance >= total)
                {
                    StopAnimation();
                    arrived();
                }
            }).Every(16);
        }

        private void ArriveAtStop()
        {
            if (session.CompleteLeg(out var receipt) != VoyageFailure.None)
            {
                return;
            }

            var port = session.Itinerary[session.Delivered - 1];
            Sound("harbor-bell");
            PlaceShipAt(port);
            layer.Q($"port-{port}")?.AddToClassList("is-delivered");
            hint.text = string.Join("\n", session.Receipts);
            if (session.Phase == VoyagePhase.Delivered)
            {
                int current = generation;
                layer.schedule.Execute(() =>
                {
                    if (current == generation && view == View.Sailing)
                    {
                        Show(View.Results);
                    }
                }).StartingIn(ReduceMotion ? 0 : 700);
                return;
            }

            int pause = generation;
            layer.schedule.Execute(() =>
            {
                if (pause == generation && view == View.Sailing)
                {
                    StartLeg();
                }
            }).StartingIn(ReduceMotion ? 0 : 450);
        }

        /// <summary>Delivers every remaining stop through the same rules as sailing, without the animation.</summary>
        private void SkipVoyage()
        {
            StopAnimation();
            generation++;
            while (session.Phase == VoyagePhase.Sailing)
            {
                session.CompleteLeg(out _);
            }

            Show(View.Results);
        }

        private void ShowReturning()
        {
            SetArt("p52-map");
            DrawPortMarkers(interactive: false);
            card.AddToClassList("voyage-card-side");
            heading.text = "Heading home";
            hint.text = "The holds are empty. The ship turns back toward Byblos.";
            AddAction("Skip", FinishReturn, "voyage-skip");
            var origin = session.Result?.ReturnOrigin ?? VoyagePort.Byblos;
            PlaceShipAt(origin);
            legPath = PathBetween(origin, VoyagePort.Byblos);
            FocusFirstAction();
            if (ReduceMotion || legPath.Count < 2)
            {
                FinishReturn();
                return;
            }

            // Cut to the storm at sea, before the ship reaches Byblos.
            Animate(legPath, FinishReturn, ending == null ? 1f : .55f);
        }

        private void FinishReturn()
        {
            if (view != View.Returning) return;
            if (ending == null)
            {
                Show(View.ReturnSummary);
                return;
            }
            // Close the voyage UI without briefly drawing the harbor or restarting birds.
            exit = ending;
            Close();
        }

        private void DrawMapLines(Painter2D painter, Func<Vector2, Vector2> px)
        {
            switch (view)
            {
                case View.Route:
                    {
                        var stops = new List<VoyagePort> { VoyagePort.Byblos };
                        stops.AddRange(session.Route);
                        for (int i = 1; i < stops.Count; i++)
                        {
                            DrawLane(painter, PathBetween(stops[i - 1], stops[i]).Select(px).ToList(), new Color32(122, 34, 54, 255), dashed: true);
                        }

                        break;
                    }

                case View.Sailing:
                case View.Results:
                case View.Returning:
                case View.ReturnSummary:
                    {
                        var stops = new List<VoyagePort> { VoyagePort.Byblos };
                        stops.AddRange(session.Itinerary);
                        for (int i = 1; i < stops.Count; i++)
                        {
                            bool sailed = i <= session.Delivered;
                            DrawLane(painter, PathBetween(stops[i - 1], stops[i]).Select(px).ToList(),
                                sailed ? new Color32(122, 34, 54, 255) : new Color32(122, 34, 54, 120), dashed: !sailed);
                        }

                        if (view == View.Returning || view == View.ReturnSummary)
                        {
                            var origin = session.Result?.ReturnOrigin ?? VoyagePort.Byblos;
                            DrawLane(painter, PathBetween(origin, VoyagePort.Byblos).Select(px).ToList(), new Color32(32, 78, 112, 220), dashed: true);
                        }

                        break;
                    }
            }
        }

        private static void DrawLane(Painter2D painter, List<Vector2> points, Color color, bool dashed)
        {
            if (points.Count < 2)
            {
                return;
            }

            painter.strokeColor = color;
            painter.lineWidth = 3f;
            painter.lineCap = LineCap.Round;
            if (!dashed)
            {
                painter.BeginPath();
                painter.MoveTo(points[0]);
                for (int i = 1; i < points.Count; i++)
                {
                    painter.LineTo(points[i]);
                }

                painter.Stroke();
                return;
            }

            const float dash = 9f;
            const float gap = 7f;
            for (int i = 1; i < points.Count; i++)
            {
                var a = points[i - 1];
                var b = points[i];
                float length = Vector2.Distance(a, b);
                var dir = length > 0 ? (b - a) / length : Vector2.zero;
                for (float d = 0; d < length; d += dash + gap)
                {
                    painter.BeginPath();
                    painter.MoveTo(a + dir * d);
                    painter.LineTo(a + dir * Mathf.Min(d + dash, length));
                    painter.Stroke();
                }
            }
        }
    }
}
