using System.Drawing;
using System.Windows.Forms;

namespace C__final_project
{
    /// <summary>A panel with a thin colored border.</summary>
    public class CardPanel : Panel
    {
        private Color borderColor = Color.FromArgb(203, 213, 225);

        public CardPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen pen = new Pen(borderColor))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            }
        }
    }
}
