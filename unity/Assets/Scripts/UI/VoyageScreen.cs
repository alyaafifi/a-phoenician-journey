using System;
using System.Collections.Generic;
using System.Linq;
using PhoenicianJourney.Audio;
using PhoenicianJourney.Trade;
using UnityEngine;
using UnityEngine.UIElements;

namespace PhoenicianJourney.UI
{
    /// <summary>
    /// Sprint 4: load the ship and chart the voyage, in the 2D story. The rules live in
    /// <see cref="VoyageSession"/>; this screen only draws them and turns input into session actions.
    /// Every action works by drag, by tap-then-tap and by keyboard, because pieces, zones, rings,
    /// ports and icons are all focusable buttons. Coordinates are percentages of the designer's
    /// 1366 x 768 pages, which fill the fitted 16:9 story frame.
    /// </summary>
    public sealed partial class VoyageScreen
    {
        private enum View
        {
            Closed,
            Explore,
            Briefing,
            Stow,
            Secure,
            MatchIntro,
            Match,
            Route,
            Sailing,
            Results,
            Returning,
            ReturnSummary,
        }

        private const string Folder = "Harbor2D/Voyage/";

        private readonly VoyageSession session;
        private readonly Action dispatched;
        private readonly VisualElement screen = new VisualElement { name = "voyage" };
        private readonly VisualElement stage = new VisualElement { name = "voyage-stage" };
        private readonly VisualElement layer = new VisualElement { name = "voyage-layer" };
        private readonly VisualElement ropes = new VisualElement { name = "voyage-ropes", pickingMode = PickingMode.Ignore };
        private readonly VisualElement card = new VisualElement { name = "voyage-card" };
        private readonly Label heading = new Label { name = "voyage-heading" };
        private readonly Label hint = new Label { name = "voyage-hint" };
        private readonly VisualElement actions = new VisualElement();
        private readonly VisualElement extras = new VisualElement { name = "voyage-extras" };
        private readonly VisualElement toolbar = new VisualElement { name = "voyage-toolbar" };
        private readonly Label counter = new Label { name = "voyage-count" };
        private readonly VisualElement overlays = new VisualElement { name = "voyage-overlays", pickingMode = PickingMode.Ignore };
        private readonly Action ending;
        private readonly StoryAudio audio;
        private bool routeReadySpoken;
        private bool celebrated;
        private int briefingSpoken = -1;
        private Action exit;
        private View view;
        private int briefingStep;
        private int generation;

        public VoyageScreen(VisualElement frame, VoyageSession session, Action dispatched, Action ending = null, StoryAudio audio = null)
        {
            this.audio = audio;
            this.ending = ending;
            this.session = session;
            this.dispatched = dispatched;
            screen.AddToClassList("voyage");
            screen.AddToClassList("voyage-screen");
            screen.style.display = DisplayStyle.None;
            frame.Add(screen);

            stage.AddToClassList("voyage-stage");
            stage.StretchToParentSize();
            screen.Add(stage);
            layer.StretchToParentSize();
            layer.pickingMode = PickingMode.Ignore;
            stage.Add(layer);
            ropes.StretchToParentSize();
            ropes.generateVisualContent += DrawRopes;
            stage.Add(ropes);

            card.AddToClassList("story-card");
            card.AddToClassList("voyage-card");
            heading.AddToClassList("story-speaker");
            card.Add(heading);
            card.Add(hint);
            card.Add(extras);
            actions.AddToClassList("story-actions");
            card.Add(actions);
            screen.Add(card);

            toolbar.AddToClassList("voyage-toolbar");
            toolbar.Add(counter);
            screen.Add(toolbar);

            overlays.StretchToParentSize();
            screen.Add(overlays);

            stage.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            stage.RegisterCallback<PointerMoveEvent>(OnPointerMove, TrickleDown.TrickleDown);
            stage.RegisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
            stage.RegisterCallback<PointerCancelEvent>(_ => CancelPointer(), TrickleDown.TrickleDown);
            // Only the surface losing its own capture cancels a drag, never another element's capture.
            stage.RegisterCallback<PointerCaptureOutEvent>(evt =>
            {
                if (evt.target == stage)
                {
                    CancelPointer();
                }
            });
            screen.RegisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
            screen.RegisterCallback<GeometryChangedEvent>(_ => ropes.MarkDirtyRepaint());
            screen.RegisterCallback<DetachFromPanelEvent>(_ => StopAnimation());
        }

        public bool IsOpen => screen.style.display == DisplayStyle.Flex;

        /// <summary>Opens the screen where the session left off: briefing, loading, map, voyage or results.</summary>
        public void Open(Action onExit)
        {
            exit = onExit;
            generation++;
            screen.style.display = DisplayStyle.Flex;
            switch (session.Phase)
            {
                case VoyagePhase.Locked:
                    Show(View.Explore);
                    break;
                case VoyagePhase.Stow:
                    if (session.BriefingSeen)
                    {
                        Show(View.Stow);
                    }
                    else
                    {
                        briefingStep = 0;
                        briefingSpoken = -1;
                        Show(View.Briefing);
                    }

                    break;
                case VoyagePhase.Secure:
                    Show(View.Secure);
                    break;
                case VoyagePhase.Match:
                    Show(View.Match);
                    break;
                case VoyagePhase.Route:
                    Show(View.Route);
                    break;
                case VoyagePhase.Sailing:
                    Show(View.Sailing);
                    break;
                case VoyagePhase.Delivered:
                    Show(View.Results);
                    break;
                default:
                    Show(ending == null ? View.ReturnSummary : View.Returning);
                    break;
            }
        }

        /// <summary>Opens the map read-only, to look at the ports before or after loading.</summary>
        public void OpenMap(Action onExit)
        {
            exit = onExit;
            generation++;
            screen.style.display = DisplayStyle.Flex;
            Show(View.Explore);
        }

        public void Close()
        {
            if (!IsOpen)
            {
                return;
            }

            generation++;
            audio?.StopVoice();
            StopAnimation();
            CancelPointer();
            overlays.Clear();
            ClearSelection();
            screen.style.display = DisplayStyle.None;
            layer.Clear();
            view = View.Closed;
            var callback = exit;
            exit = null;
            callback?.Invoke();
        }

        // Views

        private void Show(View next)
        {
            StopAnimation();
            CancelPointer();
            ClearSelection();
            var previous = view;
            view = next;
            layer.Clear();
            actions.Clear();
            extras.Clear();
            hint.text = string.Empty;
            card.RemoveFromClassList("voyage-card-top");
            card.RemoveFromClassList("voyage-card-side");
            toolbar.style.display = DisplayStyle.None;
            counter.text = string.Empty;
            switch (next)
            {
                case View.Explore:
                    ShowExplore();
                    break;
                case View.Briefing:
                    ShowBriefing();
                    break;
                case View.Stow:
                    ShowStow();
                    break;
                case View.Secure:
                    ShowSecure();
                    break;
                case View.MatchIntro:
                    ShowMatchIntro();
                    break;
                case View.Match:
                    ShowMatch();
                    break;
                case View.Route:
                    ShowRoute();
                    break;
                case View.Sailing:
                    ShowSailing();
                    break;
                case View.Results:
                    ShowResults();
                    break;
                case View.Returning:
                    ShowReturning();
                    break;
                default:
                    ShowReturnSummary();
                    break;
            }

            ropes.MarkDirtyRepaint();
            SpeakOnEnter(previous, next);
        }

        // Chris, the foreman, voices the main instruction of each step once, when the step opens.
        // Redrawing the same step stays quiet; leaving the screen or skipping ahead cuts the line.
        private void SpeakOnEnter(View previous, View next)
        {
            if (audio == null)
            {
                return;
            }

            if (next == View.Briefing)
            {
                // The harbor worker reads each briefing frame once as the player clicks through.
                if (briefingStep != briefingSpoken)
                {
                    briefingSpoken = briefingStep;
                    Say($"voyage-briefing-{briefingStep + 1}");
                }

                return;
            }

            if (next == View.Route)
            {
                bool ready = session.Route.Count == VoyageOrder.StopCount;
                if (ready && !routeReadySpoken)
                {
                    routeReadySpoken = true;
                    Say("voyage-route-ready");
                }
                else if (!ready)
                {
                    routeReadySpoken = false;
                    if (previous != View.Route)
                    {
                        Say("voyage-route");
                    }
                }

                return;
            }

            if (previous == next)
            {
                return;
            }

            switch (next)
            {
                case View.Stow:
                    Say("voyage-load");
                    break;
                case View.Secure:
                    Say("voyage-tie");
                    break;
                case View.MatchIntro:
                    Say("voyage-match");
                    break;
                case View.Match:
                    if (previous != View.MatchIntro)
                    {
                        Say("voyage-match");
                    }

                    break;
                case View.Results:
                    Say("voyage-results");
                    break;
                case View.Returning:
                    Say("voyage-head-home");
                    break;
                default:
                    audio.StopVoice();
                    break;
            }
        }

        private void Say(string cue) => audio?.PlayDialogue(cue);

        // Short real-world action sounds (cargo landing, rope, coins, sail, bell).
        private void Sound(string cue) => audio?.PlayEffect(cue);

        private void SetArt(string id) => stage.style.backgroundImage = new StyleBackground(Art(id));

        private static Texture2D Art(string id) => Resources.Load<Texture2D>(Folder + id);

        private static Length P(float value) => Length.Percent(value);

        private Button AddAction(string text, Action onClick, string name = null)
        {
            var button = new Button(onClick) { text = text };
            if (name != null)
            {
                button.name = name;
            }

            actions.Add(button);
            return button;
        }

        private void Say(string speaker, string line)
        {
            heading.text = speaker;
            hint.text = line;
        }

        private void FocusFirstAction() => actions.Q<Button>()?.Focus();

        private void ShowBriefing()
        {
            // Designer poses 48, 49 and 50, advanced by the player.
            string[] art = { "p48-greeting", "p49-briefing", "p50-instructions" };
            string[] lines =
            {
                "You fixed the hull, and the dyer sent both rolls.",
                "See those other goods? The crew promised them to three more merchants.",
                "Load one parcel at a time. Tie everything down before we raise sail.",
            };
            SetArt(art[briefingStep]);
            Say("Harbor worker", lines[briefingStep]);
            if (briefingStep < lines.Length - 1)
            {
                AddAction("Continue", () =>
                {
                    briefingStep++;
                    Show(View.Briefing);
                }, "voyage-continue");
            }
            else
            {
                AddAction("Start loading", () =>
                {
                    session.BriefingSeen = true;
                    Show(View.Stow);
                }, "voyage-start-loading");
                AddAction("Read letter", () => ShowLetter(null), "voyage-letter");
            }

            AddAction("Back to harbor", Close, "voyage-exit");
            FocusFirstAction();
        }

        private void ShowMatchIntro()
        {
            SetArt("p50-instructions");
            Say("Harbor worker",
                "The foreman wrote down two buyers. Ask the other merchants what they need. One kind of cargo for each stop.");
            AddAction("Open the map", () => Show(View.Match), "voyage-open-map");
            AddAction("Read letter", () => ShowLetter(null), "voyage-letter");
            AddAction("Back to harbor", Close, "voyage-exit");
            FocusFirstAction();
        }

        private void ShowResults()
        {
            var result = session.Result;
            SetArt("p52-map");
            DrawPortMarkers(interactive: false);
            if (result != null)
            {
                PlaceShipAt(result.ReturnOrigin);
            }

            card.AddToClassList("voyage-card-side");
            heading.text = "All five cargoes delivered";
            // The receipts were shown during the voyage; here a single line keeps the card clear of the map.
            hint.text = result == null ? string.Empty
                : "Delivered at " + string.Join(", ", result.Stops.Select(p => VoyageOrder.Port(p).Name)) + ".";
            var stars = new VisualElement { name = "voyage-stars" };
            stars.AddToClassList("dye-feedback");
            var reasons = new List<string>();
            if (result != null)
            {
                bool[] earned = { result.StowStar, result.ManifestStar, result.RouteStar };
                for (int i = 0; i < earned.Length; i++)
                {
                    var star = new VisualElement { name = $"voyage-star-{i + 1}", pickingMode = PickingMode.Ignore };
                    star.AddToClassList("dye-star");
                    star.EnableInClassList("is-earned", earned[i]);
                    star.generateVisualContent += context => DyeScreen.DrawStar(context, star);
                    stars.Add(star);
                }

                reasons.Add("★ Cargo stowed in the right places and tied down.");
                reasons.Add(result.ManifestStar
                    ? "★ Every merchant matched on your first full check."
                    : "☆ Some merchants needed a second look. Matching all five on the first check earns this star.");
                reasons.Add(result.RouteStar
                    ? "★ No backtracking: your route followed the trade corridor."
                    : $"☆ Your route doubled back. Extra sailing: {result.ExtraSailing}. Visiting the ports in order along the corridor earns this star.");
            }

            extras.Add(stars);
            extras.Add(new Label(string.Join("\n", reasons)) { name = "voyage-star-reasons" });
            // Celebrate once, when the results first appear, not every time the card is reopened.
            if (result != null && !celebrated)
            {
                celebrated = true;
                StarCelebration.Play(stars, result.Stars, audio);
            }
            AddAction("Head home", () =>
            {
                if (session.StartReturn() == VoyageFailure.None || session.Phase == VoyagePhase.Returning)
                {
                    Show(View.Returning);
                }
            }, "voyage-head-home");
            AddAction("Back to harbor", Close, "voyage-exit");
            FocusFirstAction();
        }

        private void ShowReturnSummary()
        {
            SetArt("p52-map");
            DrawPortMarkers(interactive: false);
            PlaceShipAt(VoyagePort.Byblos);
            card.AddToClassList("voyage-card-side");
            heading.text = "Homeward bound";
            hint.text = "The holds are empty and the ship turns for Byblos. All five deliveries are complete.";
            if (session.Result != null)
            {
                hint.text += $"\n\nStars earned: {session.Result.Stars} of 3.";
            }

            AddAction("Back to harbor", Close, "voyage-exit");
            FocusFirstAction();
        }

        // Letter and other overlays. Overlays sit on top of the current view and never replace it,
        // so closing one returns to exactly where the player was.

        private VisualElement OpenOverlay(string name, string title)
        {
            var shade = new VisualElement { name = name };
            shade.AddToClassList("voyage-overlay");
            var panel = new ScrollView { name = name + "-panel" };
            panel.AddToClassList("voyage-overlay-panel");
            var titleLabel = new Label(title);
            titleLabel.AddToClassList("story-speaker");
            panel.Add(titleLabel);
            shade.Add(panel);
            overlays.Add(shade);
            overlays.pickingMode = PickingMode.Position;
            return panel;
        }

        private void CloseTopOverlay()
        {
            if (overlays.childCount == 0)
            {
                return;
            }

            overlays.RemoveAt(overlays.childCount - 1);
            if (overlays.childCount == 0)
            {
                overlays.pickingMode = PickingMode.Ignore;
                FocusFirstAction();
            }
        }

        private void AddCloseButton(VisualElement panel, string text = "Close")
        {
            var row = new VisualElement();
            row.AddToClassList("story-actions");
            var close = new Button(CloseTopOverlay) { text = text, name = "voyage-overlay-close" };
            row.Add(close);
            panel.Add(row);
            close.Focus();
        }

        /// <summary>Shows the decoded letter. Lines 3–6 describe the two orders the player made.</summary>
        private void ShowLetter(VoyageGood? focus)
        {
            var panel = OpenOverlay("voyage-letter-overlay", "The decoded letter");
            AddLetterLines(panel, focus);
            AddCloseButton(panel, "Back");
        }

        internal static void AddLetterLines(VisualElement panel, VoyageGood? focus)
        {
            var lines = LetterScreen.EnglishLines;
            var relevant = focus == null
                ? new HashSet<int> { 3, 4, 5, 6 }
                : new HashSet<int>(VoyageOrder.Good(focus.Value).LetterLines);
            for (int i = 0; i < lines.Count; i++)
            {
                var line = new Label($"{i + 1}.  {lines[i]}") { name = $"voyage-letter-line-{i + 1}" };
                line.AddToClassList("voyage-letter-line");
                line.EnableInClassList("is-relevant", relevant.Contains(i + 1));
                panel.Add(line);
            }

            var note = new Label("The crew's three extra consignments are not in the letter. Ask their merchants on the map.");
            note.AddToClassList("voyage-note");
            panel.Add(note);
        }

        /// <summary>The decoded letter as its own small overlay, for the harbor's ship card.</summary>
        public static void ShowLetterOverlay(VisualElement frame, Action closed, string closeLabel = "Back")
        {
            var shade = new VisualElement { name = "voyage-letter-overlay" };
            shade.AddToClassList("voyage");
            shade.AddToClassList("voyage-overlay");
            var panel = new ScrollView { name = "voyage-letter-overlay-panel" };
            panel.AddToClassList("voyage-overlay-panel");
            var title = new Label("The decoded letter");
            title.AddToClassList("story-speaker");
            panel.Add(title);
            AddLetterLines(panel, null);
            var row = new VisualElement();
            row.AddToClassList("story-actions");
            var back = new Button(() =>
            {
                shade.RemoveFromHierarchy();
                closed?.Invoke();
            }) { text = closeLabel, name = "voyage-overlay-close" };
            row.Add(back);
            panel.Add(row);
            shade.RegisterCallback<KeyDownEvent>(evt =>
            {
                if (evt.keyCode != KeyCode.Escape)
                {
                    return;
                }

                evt.StopPropagation();
                shade.RemoveFromHierarchy();
                closed?.Invoke();
            }, TrickleDown.TrickleDown);
            shade.Add(panel);
            frame.Add(shade);
            back.Focus();
        }

        // Escape: close the top overlay, then cancel the active drag or selection, then leave.

        private void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode != KeyCode.Escape)
            {
                return;
            }

            evt.StopPropagation();
            if (overlays.childCount > 0)
            {
                CloseTopOverlay();
            }
            else if (pointerId >= 0 || HasSelection)
            {
                CancelPointer();
                ClearSelection();
                RefreshSelectionHint();
            }
            else
            {
                Close();
            }
        }

        // Shared pointer state for deck and map dragging.

        private int pointerId = -1;
        private Vector2 pointerStart;
        private bool dragging;
        private Button pressed;
        private VisualElement ghost;

        private bool HasSelection => selectedPiece != null || selectedRing != null || selectedGood != null || selectedPort != null;

        private void ClearSelection()
        {
            selectedPiece = null;
            selectedRing = null;
            selectedGood = null;
            selectedPort = null;
            foreach (var element in layer.Query(className: "is-selected").ToList())
            {
                element.RemoveFromClassList("is-selected");
            }

            foreach (var element in screen.Query(className: "is-selected").ToList())
            {
                element.RemoveFromClassList("is-selected");
            }
        }

        private void RefreshSelectionHint()
        {
            switch (view)
            {
                case View.Stow:
                    hint.text = StowPrompt;
                    break;
                case View.Secure:
                    hint.text = SecurePrompt;
                    break;
                case View.Match:
                    hint.text = MatchPrompt;
                    break;
            }
        }

        private Vector2 StagePercent(Vector2 worldPosition)
        {
            var local = stage.WorldToLocal(worldPosition);
            float width = Mathf.Max(1f, stage.layout.width);
            float height = Mathf.Max(1f, stage.layout.height);
            return new Vector2(100f * local.x / width, 100f * local.y / height);
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (pointerId >= 0 || evt.button != 0 || overlays.childCount > 0)
            {
                return;
            }

            var target = evt.target as VisualElement;
            if (!BeginDrag(target, evt.position))
            {
                return;
            }

            // The work surface owns this pointer until release, so the drag and the drop always
            // reach it. A release without movement counts as a tap on the same piece.
            pointerId = evt.pointerId;
            pointerStart = evt.position;
            dragging = false;
            pressed = target as Button ?? target?.GetFirstAncestorOfType<Button>();
            stage.CapturePointer(pointerId);
            evt.StopPropagation();
        }

        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (evt.pointerId != pointerId)
            {
                return;
            }

            if (!dragging && Vector2.Distance(evt.position, pointerStart) < 8f)
            {
                return;
            }

            dragging = true;
            UpdateDrag(evt.position);
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            if (evt.pointerId != pointerId)
            {
                return;
            }

            bool moved = dragging;
            var tapped = pressed;
            if (stage.HasPointerCapture(pointerId))
            {
                stage.ReleasePointer(pointerId);
            }

            pointerId = -1;
            dragging = false;
            pressed = null;
            RemoveGhost();
            evt.StopPropagation();
            if (moved)
            {
                EndDrag(evt.position);
                ResetDragState();
            }
            else
            {
                ResetDragState();
                // Same effect as clicking the button: select it, so tap-then-tap works with the mouse.
                tapped?.Focus();
                if (tapped != null)
                {
                    using var submit = NavigationSubmitEvent.GetPooled();
                    submit.target = tapped;
                    tapped.SendEvent(submit);
                }
            }

            ropes.MarkDirtyRepaint();
        }

        private void CancelPointer()
        {
            if (pointerId >= 0 && stage.HasPointerCapture(pointerId))
            {
                stage.ReleasePointer(pointerId);
            }

            pointerId = -1;
            dragging = false;
            pressed = null;
            ResetDragState();
            RemoveGhost();
            ropes.MarkDirtyRepaint();
        }

        private void ResetDragState()
        {
            draggedPiece = null;
            ropeStart = null;
            liveRopeEnd = null;
            draggedGood = null;
        }

        private VisualElement MakeGhost(string art, float widthPercent, float aspect)
        {
            RemoveGhost();
            ghost = new VisualElement { name = "voyage-ghost", pickingMode = PickingMode.Ignore };
            ghost.AddToClassList("voyage-ghost");
            ghost.style.backgroundImage = new StyleBackground(Art(art));
            ghost.style.width = P(widthPercent);
            ghost.style.height = P(widthPercent * aspect);
            stage.Add(ghost);
            return ghost;
        }

        private void MoveGhost(Vector2 worldPosition)
        {
            if (ghost == null)
            {
                return;
            }

            var p = StagePercent(worldPosition);
            float w = ghost.style.width.value.value;
            float h = ghost.style.height.value.value;
            ghost.style.left = P(p.x - w / 2f);
            ghost.style.top = P(p.y - h / 2f);
        }

        private void RemoveGhost()
        {
            ghost?.RemoveFromHierarchy();
            ghost = null;
        }

        private bool BeginDrag(VisualElement target, Vector2 position)
        {
            switch (view)
            {
                case View.Stow:
                    return BeginPieceDrag(target, position);
                case View.Secure:
                    return BeginRopeDrag(target, position);
                case View.Match:
                    return BeginIconDrag(target, position);
                default:
                    return false;
            }
        }

        private void UpdateDrag(Vector2 position)
        {
            switch (view)
            {
                case View.Stow:
                case View.Match:
                    if (ghost != null)
                    {
                        ghost.style.visibility = Visibility.Visible;
                    }

                    MoveGhost(position);
                    break;
                case View.Secure:
                    liveRopeEnd = StagePercent(position);
                    ropes.MarkDirtyRepaint();
                    break;
            }
        }

        private void EndDrag(Vector2 position)
        {
            var hit = ButtonAt(position);
            switch (view)
            {
                case View.Stow:
                    EndPieceDrag(hit);
                    break;
                case View.Secure:
                    EndRopeDrag(hit);
                    break;
                case View.Match:
                    EndIconDrag(hit);
                    break;
            }
        }

        /// <summary>The interactive element under a point, ignoring ghosts and decoration. Outside every zone returns null.</summary>
        private VisualElement ButtonAt(Vector2 worldPosition)
        {
            foreach (var element in layer.Query<Button>().ToList().AsEnumerable().Reverse())
            {
                if (element.resolvedStyle.display != DisplayStyle.None && element.enabledInHierarchy && element.worldBound.Contains(worldPosition))
                {
                    return element;
                }
            }

            return null;
        }

        private void StopAnimation()
        {
            animation?.Pause();
            animation = null;
        }
    }
}
