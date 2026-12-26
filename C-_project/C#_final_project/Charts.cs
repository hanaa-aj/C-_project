using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

namespace C__final_project
{
    public class ChartItem
    {
        public string Label { get; set; }
        public int Value { get; set; }
        public Color Color { get; set; }
    }

    /// <summary>Base of the two report charts: a title and the items to draw.</summary>
    public abstract class ChartPanel : CardPanel
    {
        private const int TitleHeight = 40;

        private List<ChartItem> items = new List<ChartItem>();

        public string Title { get; set; }

        public void SetItems(IEnumerable<ChartItem> newItems)
        {
            items = newItems.ToList();
            Invalidate();
        }

        protected override void OnPaint(System.Windows.Forms.PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (Font titleFont = new Font(Font.FontFamily, 10F, FontStyle.Bold))
            {
                DrawText(e.Graphics, Title, titleFont, ForeColor, new Rectangle(0, 0, Width, TitleHeight));
            }

            Rectangle area = new Rectangle(20, TitleHeight, Width - 40, Height - TitleHeight - 15);
            if (items.Count > 0 && area.Width > 100 && area.Height > 100)
            {
                DrawItems(e.Graphics, area, items);
            }
        }

        protected abstract void DrawItems(Graphics g, Rectangle area, List<ChartItem> chartItems);

        protected static void DrawText(Graphics g, string text, Font font, Color color, Rectangle area)
        {
            using (Brush brush = new SolidBrush(color))
            using (StringFormat format = new StringFormat(StringFormatFlags.DirectionRightToLeft))
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                g.DrawString(text, font, brush, area, format);
            }
        }
    }

    public class DoughnutChart : ChartPanel
    {
        protected override void DrawItems(Graphics g, Rectangle area, List<ChartItem> chartItems)
        {
            const int legendHeight = 30;
            int size = Math.Min(area.Width, area.Height - legendHeight - 10);
            Rectangle circle = new Rectangle(area.X + (area.Width - size) / 2, area.Y, size, size);
            int total = chartItems.Sum(i => i.Value);
            float start = -90;

            foreach (ChartItem item in chartItems.Where(i => i.Value > 0))
            {
                float sweep = 360F * item.Value / total;
                using (Brush brush = new SolidBrush(item.Color))
                {
                    g.FillPie(brush, circle, start, sweep);
                }
                start += sweep;
            }

            int hole = size * 55 / 100;
            using (Brush brush = new SolidBrush(BackColor))
            {
                g.FillEllipse(brush, circle.X + (size - hole) / 2, circle.Y + (size - hole) / 2, hole, hole);
            }

            int width = area.Width / chartItems.Count;
            for (int i = 0; i < chartItems.Count; i++)
            {
                Rectangle cell = new Rectangle(area.Right - (i + 1) * width, area.Bottom - legendHeight, width, legendHeight);
                using (Brush brush = new SolidBrush(chartItems[i].Color))
                {
                    g.FillRectangle(brush, cell.X + 8, cell.Bottom - 5, cell.Width - 16, 4);
                }
                DrawText(g, chartItems[i].Label + " (" + chartItems[i].Value + ")", Font, ForeColor,
                    new Rectangle(cell.X, cell.Y, cell.Width, cell.Height - 6));
            }
        }
    }

    public class BarChart : ChartPanel
    {
        protected override void DrawItems(Graphics g, Rectangle area, List<ChartItem> chartItems)
        {
            const int textHeight = 24;
            int width = area.Width / chartItems.Count;
            int baseLine = area.Bottom - textHeight;
            int fullHeight = area.Height - 2 * textHeight;
            int highest = Math.Max(1, chartItems.Max(i => i.Value));

            for (int i = 0; i < chartItems.Count; i++)
            {
                int left = area.Right - (i + 1) * width;
                int height = fullHeight * chartItems[i].Value / highest;
                using (Brush brush = new SolidBrush(chartItems[i].Color))
                {
                    g.FillRectangle(brush, left + width / 6, baseLine - height, width * 2 / 3, height);
                }
                DrawText(g, chartItems[i].Value.ToString(), Font, ForeColor,
                    new Rectangle(left, baseLine - height - textHeight, width, textHeight));
                DrawText(g, chartItems[i].Label, Font, ForeColor, new Rectangle(left, baseLine, width, textHeight));
            }

            using (Pen pen = new Pen(BorderColor))
            {
                g.DrawLine(pen, area.Left, baseLine, area.Right, baseLine);
            }
        }
    }
}
