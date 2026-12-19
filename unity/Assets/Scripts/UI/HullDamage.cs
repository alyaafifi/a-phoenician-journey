using UnityEngine;
using UnityEngine.UIElements;

namespace PhoenicianJourney.UI
{
    // A single prepared opening projected onto the upper course in each illustration.
    internal sealed class HullDamage : VisualElement
    {
        internal enum View { Harbor, Detail, Measure }
        private readonly View view;
        private bool focused;

        public HullDamage(View view = View.Harbor)
        {
            this.view = view;
            name = "broken-plank";
            pickingMode = PickingMode.Ignore;
            this.StretchToParentSize();
            generateVisualContent += Draw;
        }

        public void SetShipFocus(bool value)
        {
            if (focused == value) return;
            focused = value;
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            var pen = context.painter2D;
            // x runs from 0 to 100 along the measured span, y from 0 to 100 down the board.
            Vector2 Point(float x, float y)
            {
                float u = x * .01f, v = y * .01f;
                float px, py;
                if (view == View.Measure)
                {
                    px = Mathf.Lerp(CarpentryScreen.Start, CarpentryScreen.End, u) * 13.66f;
                    py = 397 - 27*u - 6*u*u + 45*v;
                }
                else if (view == View.Detail)
                {
                    px = 438 + 343*u + 9*v;
                    py = 357 + 139*u - 32*u*u + (41 - 5*u)*v;
                }
                else if (focused)
                {
                    px = 603 + 123*u + 3*v;
                    py = 401 + 51*u - 9*u*u + 15*v;
                }
                else
                {
                    px = 607 + 110*u + 3*v;
                    py = 409 + 44*u - 8*u*u + 13*v;
                }
                return new Vector2(px * contentRect.width / 1366, py * contentRect.height / 768);
            }

            void Fill(int rgb, params float[] xy)
            {
                pen.fillColor = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
                pen.BeginPath();
                pen.MoveTo(Point(xy[0], xy[1]));
                for (int i = 2; i < xy.Length; i += 2)
                    pen.LineTo(Point(xy[i], xy[i+1]));
                pen.ClosePath();
                pen.Fill();
            }

            // Far side of the hull and three frames behind the open plank.
            Fill(0x50232a, 0,0, 25,0, 50,0, 75,0, 100,0, 100,100, 75,100, 50,100, 25,100, 0,100);
            Fill(0x391c26, 0,42, 25,36, 50,32, 75,28, 100,23, 100,95, 75,95, 50,95, 25,95, 0,95);
            for (int i = 0; i < 3; i++)
            {
                float x = 6 + 39*i;
                Fill(0x71302a, x+1,0, x+12,0, x+10,95, x,95);
                Fill(0xb95631, x+1,0, x+8,0, x+7,95, x,95);
                Fill(0xf28a48, x+1,0, x+3,0, x,90);
                Fill(0x963e29, x+2,81, x+6,31, x+5,77);
            }
            Fill(0xe97b3d, 0,0, 2,8, 2,93, 0,100);
            Fill(0x7d3326, 100,0, 98,9, 98,93, 100,100);
            Fill(0xe17a3c, 0,100, 2,85, 25,85, 50,85, 75,85, 98,85, 100,100, 75,100, 50,100, 25,100);
            Fill(0xffb360, 0,100, 25,95, 50,95, 75,95, 100,100, 75,101, 50,101, 25,101);

            // Mortises continue into the board below, exactly under the fitting and drill targets.
            for (int j = 0; j < 2; j++)
            {
                float x = CarpentryScreen.Center(j);
                Fill(0x43202a, x-3,99, x-2,85, x+4,85, x+3,99, x+3,129, x-3,129);
                Fill(0x823626, x-3,99, x-2,85, x-2,124, x-3,129);
                Fill(0xe98648, x-3,129, x+3,125, x+3,99, x+3.5f,99, x+3.5f,131, x-3,131);
            }
        }
    }
}
