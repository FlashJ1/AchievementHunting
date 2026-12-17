using NAudio.Gui;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace AchievementHunting.Models
{
    public class GamesBar : Control
    {
        public class Segment
        {
            public string Name { get; set; }
            public double Percent { get; set; }
            public Color Color { get; set; }
            public Segment(string name, double percent, Color color)
            {
                Name = name;
                Percent = percent;
                Color = color;
            }
        }

        private readonly List<Segment> segments = new List<Segment>();

        public void SetData(List<Segment> segments)
        {
            this.segments.Clear();
            this.segments.AddRange(segments);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int y = 3;

            double totalPercent = segments.Sum(s => s.Percent);
            if (totalPercent <= 0) return;

            var bar = new Rectangle(0, y, Width - 1, 10);
            using (GraphicsPath path = RoundedRect(bar, 5))
            {
                g.SetClip(path, CombineMode.Replace);
                float x = bar.X;
                foreach (var segment in segments)
                {
                    float width = (float)(segment.Percent / totalPercent * bar.Width);
                    using var brush = new SolidBrush(segment.Color);
                    g.FillRectangle(brush, x, bar.Y, width, bar.Height);
                    x += width;
                }
                g.ResetClip();
            }

            y = bar.Bottom + 15;
            int px = 0;
            using var legendFont = new Font(Font, FontStyle.Bold);
            Color gray = Color.FromArgb(100, 100, 100);

            foreach (var segment in segments)
            {
                string name = segment.Name;
                string percent = $"{segment.Percent / totalPercent * 100:0.#}%";
                Size nameSize = TextRenderer.MeasureText(g, name, legendFont, Size.Empty, TextFormatFlags.NoPadding);
                Size percentSize = TextRenderer.MeasureText(g, percent, legendFont, Size.Empty, TextFormatFlags.NoPadding);
                int itemWidth = nameSize.Width + percentSize.Width + 20;

                if (px > 0 && px + itemWidth > Width)
                {
                    px = 0;
                    y += Font.Height + 6;
                }

                using (var dot = new SolidBrush(segment.Color))
                    g.FillEllipse(dot, px, y + (Font.Height - 8) / 2, 8, 8);

                int tx = px + 14;
                TextRenderer.DrawText(g, name, legendFont, new Point(tx, y), ForeColor, TextFormatFlags.NoPadding);
                tx += nameSize.Width + 4;
                TextRenderer.DrawText(g, percent, legendFont, new Point(tx, y), gray, TextFormatFlags.NoPadding);

                px += itemWidth + 16;
            }
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
