using System;
using PhoenicianJourney.Audio;
using UnityEngine;
using UnityEngine.UIElements;

namespace PhoenicianJourney.UI
{
    public sealed partial class CarpentryScreen
    {
        private enum Step { Call, Greeting, Measure, Select, Saw, Ready, Marking, Marked, Lift, Insert, Bench, Demo, Carve, Fit, Drill, Peg, Hammer, Inspect, Praise, Complete }

        // Coordinates in the designer's 1366 x 768 frame, expressed as percentages.
        internal const float Start = 32, End = 58, Span = End - Start;
        private const float Stroke = 7;
        private const int StrokesPerCut = 6;
        private readonly VisualElement screen = new VisualElement { name = "carpentry" };
        private readonly VisualElement work = new VisualElement { name = "workbench" };
        private readonly Label heading = new Label();
        private readonly Label hint = new Label { name = "carpentry-hint" };
        private readonly StoryAudio audio;
        private readonly Button next;
        private readonly Button undo;
        private readonly VisualElement stars = new VisualElement();
        private readonly VisualElement card = new VisualElement();
        private VisualElement cord, hand, saw, selection, kerf;
        private Step step;
        private Action exit;
        private int pointer = -1, cut, strokes, direction;
        private float end, left, offset, anchor;

        public bool PlankReady { get; private set; }

        public CarpentryScreen(VisualElement frame, StoryAudio audio = null)
        {
            this.audio = audio;
            screen.AddToClassList("carpentry-screen");
            screen.style.display = DisplayStyle.None;
            frame.Add(screen);
            work.StretchToParentSize();
            screen.Add(work);
            screen.RegisterCallback<DetachFromPanelEvent>(_ => DisposeDrill());
            work.RegisterCallback<PointerDownEvent>(Down);
            work.RegisterCallback<PointerMoveEvent>(Move);
            work.RegisterCallback<PointerUpEvent>(Up);
            work.RegisterCallback<PointerCancelEvent>(e => CancelDrag(e.pointerId));
            work.RegisterCallback<PointerCaptureOutEvent>(e =>
            {
                if (pointer == e.pointerId) CancelDrag(e.pointerId);
            });

            card.AddToClassList("story-card");
            card.AddToClassList("carpentry-card");
            heading.AddToClassList("story-speaker");
            card.Add(heading);
            card.Add(hint);
            var actions = new VisualElement();
            actions.AddToClassList("story-actions");
            next = new Button(Advance) { name = "carpentry-next" };
            actions.Add(next);
            undo = new Button(Undo) { text = "Undo last strike", name = "undo" };
            actions.Add(undo);
            stars.AddToClassList("dye-feedback");
            actions.Add(stars);
            actions.Add(new Button(Close) { name = "carpentry-exit", text = "Return to harbor" });
            card.Add(actions);
            screen.Add(card);
        }

        public void Open(Action onExit)
        {
            exit = onExit;
            screen.style.display = DisplayStyle.Flex;
            spoken.Clear();
            Paint(Step.Call, "call", "Shipwright", "You there! Lend me a hand with this hull, will you?", "Come closer");
        }

        private void Close()
        {
            demo?.Pause();
            audio?.StopVoice();
            DisposeDrill();
            Release(pointer);
            screen.style.display = DisplayStyle.None;
            work.Clear();
            exit?.Invoke();
        }

        private void Paint(Step stage, string art, string title, string line, string action = null)
        {
            step = stage;
            undo.style.display = stage == Step.Carve ? DisplayStyle.Flex : DisplayStyle.None;
            stars.style.display = stage == Step.Complete ? DisplayStyle.Flex : DisplayStyle.None;
            card.EnableInClassList("carpentry-card", stage == Step.Measure || stage == Step.Select || stage == Step.Ready);
            work.Clear();
            screen.style.backgroundImage = Art(art);
            heading.text = title;
            hint.text = line;
            next.text = action;
            next.SetEnabled(true);
            next.style.display = action == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (action != null) next.Focus();
            Speak(stage);
        }

        // The shipwright speaks each step's line once per visit. The demonstration has its own
        // timed line, and returning to a step (after a failed fit, say) stays quiet.
        private readonly System.Collections.Generic.HashSet<Step> spoken = new System.Collections.Generic.HashSet<Step>();

        private void Speak(Step stage)
        {
            if (audio == null || stage == Step.Demo || stage == Step.Bench || stage == Step.Inspect || !spoken.Add(stage))
                return;
            audio.PlayDialogue("carpentry-" + stage.ToString().ToLowerInvariant());
        }

        private void Sound(string cue) => audio?.PlayEffect(cue);

        private static Texture2D Art(string id) => Resources.Load<Texture2D>("Harbor2D/Carpentry/" + id);
        private static Length P(float value) => Length.Percent(value);

        private VisualElement Piece(string id, float x, float y, float w, float h, string art = null)
        {
            var element = new VisualElement { name = id, pickingMode = PickingMode.Ignore };
            element.AddToClassList("carpentry-piece");
            element.style.left = P(x);
            element.style.top = P(y);
            element.style.width = P(w);
            element.style.height = P(h);
            if (art != null) element.style.backgroundImage = Art(art);
            work.Add(element);
            return element;
        }

        private void Mark(float x, float y, float h)
        {
            Piece("chalk", x - .18f, y, .36f, h).style.backgroundColor = new Color(1, .96f, .78f);
        }

        private void Advance()
        {
            switch (step)
            {
                case Step.Call:
                    Paint(Step.Greeting, "greeting", "Shipwright",
                        "The cedar for Egypt is set aside. I need a plank for this boat. Take my cord and measure along the hull.", "Measure the hull");
                    break;
                case Step.Greeting:
                    Paint(Step.Measure, "hull", "1 / 8   Measure the hull",
                        "Measure the missing plank. Drag the right hand to the far chalk mark and release.");
                    work.Add(new HullDamage(HullDamage.View.Measure));
                    Mark(Start, 45, 13);
                    Mark(End, 40, 13);
                    Piece("left", Start - 9, 47, 10, 15.4f, "left");
                    cord = Piece("cord", Start, 50, 10, 3, "cord");
                    cord.style.transformOrigin = new TransformOrigin(P(0), P(50));
                    cord.style.rotate = new Rotate(new Angle(-6, AngleUnit.Degree));
                    hand = Piece("right", 0, 0, 10, 15.4f, "right");
                    Stretch(Start + 9);
                    break;
                case Step.Select:
                    if (pointer < 0 && Defect() == null) BeginCut(0);
                    break;
                case Step.Ready:
                    StartJoints();
                    break;
                default:
                    AdvanceJoint();
                    break;
            }
        }

        private void Stretch(float x)
        {
            end = Mathf.Clamp(x, Start + 6, End + 6);
            // Let the player aim with either the knot or the middle of the hand.
            if (end >= End - 4.5f && end <= End + 2) end = End;
            cord.style.width = P(end - Start);
            hand.style.left = P(end - 1);
            hand.style.top = P(46 - (end - Start) * .187f);
        }

        private void ChooseTimber()
        {
            Paint(Step.Select, "timber", "2 / 8   Choose sound cedar", "", "Mark the cuts");
            selection = Piece("selection", 0, 46, Span, 25);
            selection.AddToClassList("timber-window");
            cord = Piece("cord", 0, 48, Span, 3, "cord");
            Slide(10);
        }

        // Split, knot and end split on the timber illustration.
        private string Defect()
        {
            if (left < 37 && left + Span > 24) return "a split";
            if (left < 75 && left + Span > 67) return "a knot";
            return left + Span > 86 ? "an end split" : null;
        }

        private void Slide(float x)
        {
            left = Mathf.Clamp(x, 5, 95 - Span);
            selection.style.left = cord.style.left = P(left);
            string defect = Defect();
            selection.EnableInClassList("sound", defect == null);
            hint.text = defect == null ? "Sound wood from end to end. Mark both cuts here."
                : $"Drag the cord along the timber. There's {defect} inside your marks. Avoid splits and knots.";
            next.SetEnabled(defect == null);
        }

        private float Line => left + cut * Span;

        private void BeginCut(int index)
        {
            cut = index;
            strokes = direction = 0;
            Paint(Step.Saw, "timber", "3 / 8   Saw the plank",
                cut == 0 ? "Grab the saw and drag it up and down in long strokes along the chalk line."
                    : "First cut done. Release, then grab the saw at the second mark and saw up and down.");
            Mark(left, 47, 23);
            Mark(left + Span, 47, 23);
            if (cut == 1) Groove(left, 23);
            kerf = Groove(Line, 0);
            // The teeth slope slightly in the original art. Keep their edge on the chalk line.
            saw = Piece("saw", Line - 19, 22, 31, 24, "saw");
            saw.style.rotate = new Rotate(new Angle(-94.5f, AngleUnit.Degree));
            Progress();
        }

        private VisualElement Groove(float x, float depth)
        {
            var groove = Piece("cut", x - .3f, 47, .6f, depth);
            groove.style.backgroundColor = new Color(.23f, .08f, .04f);
            return groove;
        }

        private void Progress()
        {
            heading.text = $"3 / 8   Saw the plank     ·     Cut {cut + 1} of 2     ·     {strokes}/{StrokesPerCut} strokes";
            kerf.style.height = P(23f * strokes / StrokesPerCut);
        }

        private Vector2 Point(Vector2 local) => new Vector2(100 * local.x / work.layout.width, 100 * local.y / work.layout.height);

        private void Down(PointerDownEvent e)
        {
            if (pointer >= 0 || e.button != 0) return;
            var p = Point(e.localPosition);
            switch (step)
            {
                case Step.Measure:
                    if (!hand.worldBound.Contains(e.position) && !cord.worldBound.Contains(e.position)) return;
                    offset = p.x - end;
                    break;
                case Step.Select:
                    if (!selection.worldBound.Contains(e.position)) return;
                    offset = p.x - left;
                    break;
                case Step.Saw:
                    if (!saw.worldBound.Contains(e.position)) return;
                    anchor = saw.layout.y * 100 / work.layout.height;
                    offset = p.y - anchor;
                    break;
                default:
                    if (!GrabJointTool(p, e.position)) return;
                    break;
            }
            pointer = e.pointerId;
            work.CapturePointer(pointer);
        }

        private void Move(PointerMoveEvent e)
        {
            if (pointer != e.pointerId) return;
            var point = Point(e.localPosition);
            if (JointDrag()) MoveJointTool(point);
            else if (step == Step.Measure) Stretch(point.x - offset);
            else if (step == Step.Select) Slide(point.x - offset);
            else if (step == Step.Saw)
            {
                float top = Mathf.Clamp(point.y - offset, 14, 33);
                saw.style.top = P(top);
                float delta = top - anchor;
                int sign = delta > 0 ? 1 : -1;
                if (sign == direction) anchor = top;
                else if (Mathf.Abs(delta) >= Stroke)
                {
                    direction = sign;
                    anchor = top;
                    strokes++;
                    Sound("saw-stroke");
                    Progress();
                    if (strokes < StrokesPerCut) return;
                    Release(e.pointerId);
                    if (cut == 0) BeginCut(1);
                    else Finish();
                }
            }
        }

        private void Up(PointerUpEvent e)
        {
            if (pointer != e.pointerId) return;
            Release(e.pointerId);
            if (JointDrag())
            {
                DropJointTool(Point(e.localPosition));
                return;
            }
            if (step != Step.Measure) return;
            if (end == End)
            {
                Sound("cord-pull");
                ChooseTimber();
            }
            else hint.text = end < End ? "A little short. Drag the right hand to the second mark."
                : "Too far. Pull the right hand back to the second mark.";
        }

        private void Release(int id)
        {
            if (id < 0 || pointer != id) return;
            pointer = -1;
            work.ReleasePointer(id);
        }

        private void Finish()
        {
            PlankReady = true;
            Paint(Step.Ready, "timber", "Shipwright",
                "Two clean cuts! That's our plank. Next we'll mark where it joins the hull.", "Mark the joints");
            Groove(left, 24);
            Groove(left + Span, 24);
            var shade = new Color(.12f, .04f, .09f, .52f);
            Piece("offcut-left", 0, 0, left, 100).style.backgroundColor = shade;
            Piece("offcut-right", left + Span, 0, 100 - left - Span, 100).style.backgroundColor = shade;
        }
    }
}
