using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace PhoenicianJourney.UI
{
    public sealed partial class CarpentryScreen
    {
        private readonly int[] widths = new int[2], depths = new int[2];
        private readonly bool[] corrected = new bool[2];
        private readonly Stack<(int joint, bool wider)> history = new Stack<(int, bool)>();
        private readonly List<Vector2> targets = new List<Vector2>();
        private readonly List<VisualElement> guides = new List<VisualElement>();
        private VisualElement tool, plank;
        private Vector2 rest, tip;
        private int filled;
        private float gap;
        private IVisualElementScheduledItem demo;
        public int BestStars { get; private set; }
        public bool Repaired => BestStars > 0;

        private void AdvanceJoint()
        {
            switch (step)
            {
                case Step.Marked:
                    Paint(Step.Lift, "lower", "Shipwright", "Those rectangular pockets are mortises. Each holds half a wooden connector called a tenon.", "Insert the tenons");
                    break;
                case Step.Lift:
                    Paint(Step.Insert, "pockets", "5 / 8   Seat the tenons", "Drag the wooden block into each pocket. Leave half sticking out to catch the new plank.");
                    Targets(25, 50, 75, 50);
                    Tool("connector", 43, 18, 16, 29, 4, 20);
                    break;
                case Step.Bench:
                    Demonstrate();
                    break;
                case Step.Carve:
                    TestFit();
                    break;
                case Step.Fit:
                    Carve();
                    break;
                case Step.Inspect:
                    Paint(Step.Praise, "inspect", "Shipwright", "Let me see that seam. No daylight between the planks, and each peg passes through a tenon.", "See the result");
                    break;
                case Step.Praise:
                    Result();
                    break;
                case Step.Complete:
                    Open(exit);
                    break;
            }
        }

        private void StartJoints()
        {
            history.Clear();
            for (int j = 0; j < 2; j++)
            {
                widths[j] = depths[j] = 1;
                corrected[j] = false;
            }
            Paint(Step.Marking, "seam", "4 / 8   Transfer the marks",
                "Drag the awl to the seam above each pocket. Release on the ring to scratch the new plank.");
            Targets(42.5f, 54, 77.5f, 54);
            Tool("scribe", 12, 30, 19, 25, 0, 8);
        }

        private void Targets(params float[] pairs)
        {
            targets.Clear();
            guides.Clear();
            filled = 0;
            for (int i = 0; i < pairs.Length; i += 2)
            {
                var p = new Vector2(pairs[i], pairs[i + 1]);
                targets.Add(p);
                var guide = Piece("target-" + i / 2, p.x - 2.5f, p.y - 4.45f, 5, 8.9f);
                guide.AddToClassList("joint-guide");
                guides.Add(guide);
            }
        }

        private void Tool(string id, float x, float y, float w, float h, float tipX, float tipY)
        {
            rest = new Vector2(x, y);
            tip = new Vector2(tipX, tipY);
            tool = Piece(id, x, y, w, h, id);
        }

        private bool JointDrag() => step == Step.Marking || step == Step.Insert ||
            step == Step.Fit || step == Step.Drill || step == Step.Peg;

        private bool GrabJointTool(Vector2 p, Vector2 world)
        {
            if (step == Step.Hammer)
            {
                int hit = Hit(p);
                // The protruding end extends beyond the ring around the drill hole.
                for (int i = 0; hit < 0 && i < targets.Count; i++)
                    if (work.Q("pin-" + i)?.worldBound.Contains(world) == true) hit = i;
                if (hit >= 0) Hammer(hit);
                return false;
            }
            if (!JointDrag()) return false;
            if (step != Step.Fit) return tool.worldBound.Contains(world);
            if (!plank.enabledSelf || !plank.worldBound.Contains(world)) return false;
            offset = p.y;
            return true;
        }

        private int Hit(Vector2 point)
        {
            for (int i = 0; i < targets.Count; i++)
            {
                Vector2 d = targets[i] - point;
                d.x *= 1.78f;
                if ((filled & (1 << i)) == 0 && d.magnitude <= 8) return i;
            }
            return -1;
        }

        private void MoveJointTool(Vector2 p)
        {
            if (step == Step.Drill)
            {
                AimDrill(p);
                return;
            }
            if (step == Step.Fit)
            {
                plank.style.top = P(4 + Mathf.Clamp(p.y - offset, 0, 22 - gap));
                return;
            }
            tool.style.left = P(p.x - tip.x);
            tool.style.top = P(p.y - tip.y);
            int hit = Hit(p);
            for (int i = 0; i < guides.Count; i++)
                guides[i].EnableInClassList("aligned", hit == i);
        }

        private void CancelDrag(int id)
        {
            if (id != pointer) return;
            Release(id);
            if (activeBore >= 0)
            {
                drilled[activeBore] = Mathf.Min(drilled[activeBore], ReachRing - 1);
                StopTurning();
                hint.text = DrillGuide;
            }
            else if (JointDrag()) ResetTool();
        }

        private void ResetTool()
        {
            if (step == Step.Fit) plank.style.top = P(4);
            else
            {
                tool.style.left = P(rest.x);
                tool.style.top = P(rest.y);
                foreach (var guide in guides) guide.RemoveFromClassList("aligned");
            }
        }

        private void DropJointTool(Vector2 p)
        {
            if (step == Step.Drill)
            {
                FinishBore();
                return;
            }
            if (step == Step.Fit)
            {
                if (p.y - offset < 19 - gap) ResetTool();
                else CheckFit();
                return;
            }
            ResetTool();
            int index = Hit(p);
            if (index < 0)
            {
                hint.text = "Try again. Drag the tool or piece to an empty ring and release when it turns green.";
                return;
            }
            Vector2 pos = targets[index];
            filled |= 1 << index;
            guides[index].style.display = DisplayStyle.None;
            Sound(step == Step.Marking ? "awl-scratch" : step == Step.Insert ? "tenon-knock" : "peg-insert");
            if (step == Step.Marking)
                Piece("scratch", pos.x - .2f, 49, .4f, 7).style.backgroundColor = new Color(.26f, .08f, .04f);
            else if (step == Step.Insert)
                Piece("tenon-" + index, pos.x - 3.35f, 15, 6.7f, 46, "tenon");
            else
                Piece("pin-" + index, pos.x, pos.y - 2.4f, 8.6f, 4.8f, "peg");
            tool.BringToFront();
            if (filled != (1 << targets.Count) - 1)
            {
                hint.text = step switch
                {
                    Step.Marking => "One mark made. Drag the awl above the other pocket.",
                    Step.Insert => "Half in, half out. Seat the other tenon the same way.",
                    _ => "Keep dragging pegs into the open holes."
                };
                return;
            }
            switch (step)
            {
                case Step.Marking:
                    Paint(Step.Marked, "marked", "Shipwright", "Both marks line up. Lift the new plank so we can reach the pockets below.", "Lift the plank");
                    break;
                case Step.Insert:
                    Paint(Step.Bench, "bench", "6 / 8   Carve the mortises", "The outlines show where to carve. Watch how the mallet drives the chisel, then try it yourself.", "Watch the shipwright");
                    break;
                case Step.Peg: Lock(Step.Hammer); break;
            }
        }

        private void Demonstrate()
        {
            Paint(Step.Demo, "poised", "Shipwright", "Take a little wood at a time. You can always cut deeper.");
            float seconds = audio?.PlayDialogue("shipwright-demo") ?? 0f;
            int frameMs = Mathf.Max(1200, Mathf.CeilToInt((seconds + .2f) * 250));
            int frame = 0;
            demo = screen.schedule.Execute(() =>
            {
                if (++frame == 4)
                {
                    demo.Pause();
                    audio?.StopVoice();
                    Carve();
                }
                else
                {
                    if (frame == 1) Sound("chisel-strike");
                    screen.style.backgroundImage = Art(frame == 1 ? "strike" : frame == 2 ? "chips" : "carved");
                }
            }).StartingIn(frameMs).Every(frameMs);
        }

        // Each tenon needs a socket three units wide and three units deep.
        private const int Size = 3;
        internal static float Center(int j) => j == 0 ? 29 : 71;
        private static float Width(int units) => units * 3;
        private static float Depth(int units) => units * 5;

        private void Carve()
        {
            Paint(Step.Carve, "bench", "6 / 8   Carve the mortises",
                "Widen or deepen each pocket to match the golden outline. Test the plank when both look right.", "Test fit");
            undo.SetEnabled(history.Count > 0);
            Piece("board", 4, 25, 92, 38, "grain");
            Piece("chisel", 1, 23, 12, 27, "chisel");
            Piece("mallet", 86, 20, 11, 29, "mallet");
            for (int j = 0; j < 2; j++)
            {
                int index = j;
                float x = Center(j);
                Pocket(work, j, 60);
                Piece("outline", x - 4.5f, 45, 9, 15).AddToClassList("joint-template");
                CutButton("Widen", x - 12, j, () => Strike(index, true));
                CutButton("Deepen", x + .5f, j, () => Strike(index, false));
            }
        }

        private void CutButton(string label, float x, int j, System.Action click)
        {
            var button = new Button(click) { name = label + j, text = label };
            button.AddToClassList("joint-cut");
            button.style.left = P(x);
            work.Add(button);
        }

        private void Strike(int j, bool wider)
        {
            var values = wider ? widths : depths;
            if (values[j] == Size + 1)
            {
                hint.text = "That's past the outline. Undo your last strike to put the wood back.";
                return;
            }
            history.Push((j, wider));
            values[j]++;
            Sound("chisel-strike");
            if (values[j] > Size) corrected[j] = true;
            Carve();
            var chisel = work.Q("chisel");
            var mallet = work.Q("mallet");
            float edge = Center(j) + (wider ? Width(widths[j]) / 2 : 0);
            float bottom = 60 - Depth(depths[j]) + (wider ? 4 : 0);
            chisel.style.left = P(edge - 7);
            chisel.style.top = P(bottom - 26);
            mallet.style.left = P(edge - 2);
            mallet.style.top = P(bottom - 32);
            mallet.style.rotate = new Rotate(new Angle(-25, AngleUnit.Degree));
            mallet.schedule.Execute(() =>
            {
                chisel.style.left = P(1);
                chisel.style.top = P(23);
                mallet.style.left = P(86);
                mallet.style.top = P(20);
                mallet.style.rotate = new Rotate(new Angle(0, AngleUnit.Degree));
            }).StartingIn(170);
            if (values[j] > Size) hint.text = "You've cut past the outline. Undo the last strike before fitting.";
        }

        private void Undo()
        {
            if (step != Step.Carve || history.Count == 0) return;
            var last = history.Pop();
            corrected[last.joint] = true;
            if (last.wider) widths[last.joint]--;
            else depths[last.joint]--;
            Carve();
        }

        private void Pocket(VisualElement parent, int j, float bottom)
        {
            float width = Width(widths[j]);
            float depth = Depth(depths[j]);
            var socket = Piece("mortise-" + j, Center(j) - width / 2, bottom - depth, width, depth);
            socket.AddToClassList("joint-pocket");
            if (parent == work) return;
            parent.Add(socket);
            socket.style.top = P(100 - depth * 100 / 27);
            socket.style.height = P(depth * 100 / 27);
        }

        private void TestFit()
        {
            Paint(Step.Fit, "bench", "6 / 8   Test the fit",
                "Drag the upper plank down over both tenons. Look for a tight seam with no gaps.", "Back to carving");
            Piece("lower-board", 0, 53, 100, 19, "grain");
            gap = 0;
            for (int j = 0; j < 2; j++)
            {
                Piece("fixed-" + j, Center(j) - 4.5f, 38, 9, 30, "tenon");
                float stop = widths[j] < Size ? 15 : Mathf.Max(0, 15 - Depth(depths[j]));
                gap = Mathf.Max(gap, stop);
            }
            plank = Piece("moving-plank", 0, 4, 100, 27, "grain");
            for (int j = 0; j < 2; j++) Pocket(plank, j, 27);
            for (int j = 0; j < 2; j++)
                Piece("ghost-" + j, Center(j) - 4.5f, 38, 9, 15, "tenon").style.opacity = .78f;
        }

        private void CheckFit()
        {
            plank.style.top = P(26 - gap);
            var issues = new List<string>();
            for (int j = 0; j < 2; j++)
            {
                string side = j == 0 ? "Left" : "Right";
                if (widths[j] == Size && depths[j] == Size) continue;
                corrected[j] = true;
                if (widths[j] > Size || depths[j] > Size) issues.Add(side + " pocket is oversized. Undo the extra cut.");
                else if (widths[j] < Size) issues.Add(side + " pocket is too narrow. Widen it.");
                else issues.Add(side + " pocket is too shallow. Deepen it.");
            }
            Sound(issues.Count == 0 ? "plank-fit" : "plank-gap");
            if (issues.Count == 0) Lock(Step.Drill);
            else
            {
                hint.text = string.Join(" ", issues);
                // Keep the failed fit visible until the player returns to carving.
                plank.SetEnabled(false);
            }
        }

        private void Lock(Step stage)
        {
            string text = stage == Step.Drill ? DrillGuide
                : stage == Step.Peg ? "Drag a wooden peg into each of the four holes."
                : "Tap each peg with the mallet to drive it flush. The pegs lock the two planks together.";
            Paint(stage, "bench", stage == Step.Drill ? "7 / 8   Drill the joints" : "8 / 8   Lock the joints", text);
            Piece("upper", 0, 15, 100, 28, "grain");
            Piece("lower", 0, 43, 100, 28, "grain");
            Piece("seam", 0, 42.7f, 100, .6f).style.backgroundColor = new Color(.2f,.05f,.02f);
            for (int j = 0; j < 2; j++)
                Piece("shadow-" + j, Center(j) - 4.5f, 28, 9, 30, "tenon").style.opacity = .45f;
            Targets(Center(0), 35.5f, Center(0), 50.5f, Center(1), 35.5f, Center(1), 50.5f);
            if (stage == Step.Drill) PrepareDrill();
            else
            {
                for (int i = 0; i < 4; i++)
                {
                    Hole(i, false);
                    if (stage == Step.Hammer)
                        Piece("pin-" + i, targets[i].x, targets[i].y - 2.4f, 8.6f, 4.8f, "peg");
                }
                if (stage == Step.Peg) Tool("peg", 44, 39, 12, 7, 0, 3.5f);
                else Tool("mallet", 44, 23, 13, 34, 5, 7);
            }
        }

        private void Hole(int index, bool flush)
        {
            var p = targets[index];
            var hole = Piece("hole-" + index, p.x - 1.6f, p.y - 2.85f, 3.2f, 5.7f);
            hole.AddToClassList("joint-hole");
            if (flush) hole.AddToClassList("flush");
        }

        private void Hammer(int i)
        {
            var p = targets[i];
            filled |= 1 << i;
            Sound("mallet-peg");
            guides[i].RemoveFromHierarchy();
            work.Q("pin-" + i).RemoveFromHierarchy();
            work.Q("hole-" + i).RemoveFromHierarchy();
            Hole(i, true);
            tool.BringToFront();
            tool.style.left = P(p.x - 5);
            tool.style.top = P(p.y - 7);
            tool.style.rotate = new Rotate(new Angle(-22, AngleUnit.Degree));
            var hammer = tool;
            hammer.schedule.Execute(() =>
            {
                hammer.style.rotate = new Rotate(new Angle(0, AngleUnit.Degree));
                hammer.style.left = P(44);
                hammer.style.top = P(23);
            }).StartingIn(150);
            if (filled != 15) return;
            tool.RemoveFromHierarchy();
            work.Q("shadow-0").RemoveFromHierarchy();
            work.Q("shadow-1").RemoveFromHierarchy();
            step = Step.Inspect;
            BestStars = Mathf.Max(BestStars, Score);
            heading.text = "Four pegs seated";
            hint.text = "The tenons are hidden inside the hull. Only the round ends of the pegs show.";
            next.text = "Show the shipwright";
            next.style.display = DisplayStyle.Flex;
        }

        private int Score => 1 + (corrected[0] ? 0 : 1) + (corrected[1] ? 0 : 1);

        private void Result()
        {
            Paint(Step.Complete, "approval", "Shipwright",
                $"A tight seam and four solid pegs! One star for finishing, plus one per joint fitted without corrections. Best this visit — {BestStars}/3.", "Practice again");
            stars.Clear();
            for (int i = 0; i < 3; i++)
            {
                var star = new VisualElement { name = "repair-star-" + i };
                star.AddToClassList("dye-star");
                star.EnableInClassList("is-earned", i < Score);
                star.generateVisualContent += context => DyeScreen.DrawStar(context, star);
                stars.Add(star);
            }
        }
    }
}
