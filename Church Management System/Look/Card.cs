using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Church_Management_System.Look
{
    /// <summary>A white panel with a thin border and a heading.</summary>
    internal class Card : Panel
    {
        private string heading = "";

        public Card()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Theme.Surface;
            Font = Theme.Body;
        }

        public string Heading
        {
            get { return heading; }
            set
            {
                heading = AccessibleName = value;
                Invalidate();
            }
        }

        protected Rectangle Body => new Rectangle(Theme.Px(20), Theme.Px(54), Width - Theme.Px(40), Height - Theme.Px(72));

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var line = new Pen(Theme.Border)) e.Graphics.DrawRectangle(line, 0, 0, Width - 1, Height - 1);
            TextRenderer.DrawText(e.Graphics, heading, Theme.Heading, new Point(Theme.Px(17), Theme.Px(15)), Theme.Text);
        }

        protected void Message(Graphics g, string text)
        {
            TextRenderer.DrawText(g, text, Theme.Body, Body, Theme.TextMuted, TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
        }
    }

    /// <summary>One figure with its name. Choosing it opens the screen behind the figure.</summary>
    internal sealed class FigureTile : Button
    {
        private readonly string label, figure, note;
        private bool hot;

        public FigureTile(string label, string figure, string note)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            this.label = label;
            this.figure = figure;
            this.note = note;
            AccessibleName = label + ": " + figure + ". " + note;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hot = true;
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hot = false;
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Theme.Surface);
            bool marked = hot || (Focused && ShowFocusCues);
            using (var line = new Pen(marked ? Theme.Accent : Theme.Border, marked ? 2 : 1)) e.Graphics.DrawRectangle(line, marked ? 1 : 0, marked ? 1 : 0, Width - (marked ? 2 : 1), Height - (marked ? 2 : 1));
            const TextFormatFlags one = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            int left = Theme.Px(20), width = Width - Theme.Px(32);
            TextRenderer.DrawText(e.Graphics, label, Theme.Body, new Rectangle(left, Theme.Px(14), width, Theme.Px(22)), Theme.TextMuted, one);
            TextRenderer.DrawText(e.Graphics, figure, Theme.Figure, new Rectangle(left - 1, Theme.Px(36), width, Theme.Px(40)), Theme.Text, one);
            TextRenderer.DrawText(e.Graphics, note, Theme.Small, new Rectangle(left, Theme.Px(79), width, Theme.Px(20)), Theme.TextMuted, one);
        }
    }

    /// <summary>Horizontal bars, one for each name.</summary>
    internal sealed class BarCard : Card
    {
        private const int RowHeight = 34;
        private readonly IReadOnlyList<KeyValuePair<string, decimal>> rows;
        private readonly Func<decimal, string> show;
        private Action<int> rowChosen;
        private int hot = -1;

        public BarCard(IReadOnlyList<KeyValuePair<string, decimal>> rows, Func<decimal, string> show)
        {
            this.rows = rows;
            this.show = show;
        }

        public Color Color { get; set; } = Theme.Income;

        /// <summary>Shown when there are no bars.</summary>
        public string Empty { get; set; } = "";

        /// <summary>Choosing a bar opens what is behind it.</summary>
        public event Action<int> RowChosen
        {
            add { rowChosen += value; }
            remove { rowChosen -= value; }
        }

        public int WantedHeight => Theme.Px(76 + RowHeight * Math.Max(rows.Count, 2));

        private int RowAt(Point point)
        {
            Rectangle body = Body;
            int row = (point.Y - body.Y) / Theme.Px(RowHeight);
            return rowChosen != null && point.Y >= body.Y && row < rows.Count && point.X >= body.X && point.X <= body.Right ? row : -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int row = RowAt(e.Location);
            if (row == hot) return;
            hot = row;
            Cursor = hot >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hot = -1;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            int row = RowAt(e.Location);
            if (row >= 0) rowChosen(row);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (rows.Count == 0)
            {
                Message(e.Graphics, Empty);
                return;
            }

            decimal largest = 0;
            int names = 0, figures = 0;
            foreach (var row in rows)
            {
                largest = Math.Max(largest, row.Value);
                names = Math.Max(names, TextRenderer.MeasureText(row.Key, Theme.Body).Width);
                figures = Math.Max(figures, TextRenderer.MeasureText(show(row.Value), Theme.Strong).Width);
            }

            Rectangle body = Body;
            names = Math.Min(names, body.Width * 2 / 5);
            int start = body.X + names + Theme.Px(8), room = Math.Max(Theme.Px(3), body.Right - start - figures - Theme.Px(8));
            for (int i = 0; i < rows.Count; i++)
            {
                var line = new Rectangle(body.X, body.Y + i * Theme.Px(RowHeight), names, Theme.Px(RowHeight));
                const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
                if (i == hot) using (var shade = new SolidBrush(Theme.Page)) e.Graphics.FillRectangle(shade, body.X - Theme.Px(6), line.Y, body.Width + Theme.Px(12), line.Height);
                TextRenderer.DrawText(e.Graphics, rows[i].Key, Theme.Body, line, Theme.Text, flags);
                float length = rows[i].Value <= 0 ? 0 : Math.Max(Theme.Px(3), (float)(room * rows[i].Value / largest));
                var bar = new RectangleF(start, line.Y + Theme.Px(9), length, Theme.Px(16));
                if (length > 0) using (var brush = new SolidBrush(Color))
                using (GraphicsPath path = Theme.Rounded(new RectangleF(bar.X - Theme.Px(8), bar.Y, bar.Width + Theme.Px(8), bar.Height), Theme.Px(4)))
                {
                    // Cutting off the left end leaves it square, where the bars start.
                    e.Graphics.SetClip(new RectangleF(bar.X, bar.Y - 1, bar.Width + 1, bar.Height + 2));
                    e.Graphics.FillPath(brush, path);
                    e.Graphics.ResetClip();
                }

                TextRenderer.DrawText(e.Graphics, show(rows[i].Value), Theme.Strong, new Rectangle((int)bar.Right + Theme.Px(8), line.Y, figures, line.Height), Theme.Text, flags);
            }
        }
    }

    /// <summary>The next church services.</summary>
    internal sealed class ServicesCard : Card
    {
        private const int RowHeight = 46;
        private readonly ChurchManagementSystem.Core.ServiceFigures services;

        public ServicesCard(ChurchManagementSystem.Core.ServiceFigures services)
        {
            this.services = services;
            Heading = "Upcoming services";
        }

        public int WantedHeight => Theme.Px(76 + RowHeight * Math.Max(services.Upcoming.Count, 1));

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (services.Upcoming.Count == 0)
            {
                Message(e.Graphics, "No upcoming services are recorded." + (services.Last.HasValue ? " The last one was on " + services.Last.Value.ToString("yyyy-MM-dd") + "." : ""));
                return;
            }

            Rectangle body = Body;
            const TextFormatFlags flags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
            for (int i = 0; i < services.Upcoming.Count; i++)
            {
                var service = services.Upcoming[i];
                int y = body.Y + i * Theme.Px(RowHeight), left = body.X + Theme.Px(100);
                TextRenderer.DrawText(e.Graphics, service.Date.ToString("yyyy-MM-dd"), Theme.Strong, new Rectangle(body.X, y, Theme.Px(94), Theme.Px(22)), Theme.Accent, flags);
                TextRenderer.DrawText(e.Graphics, service.Name, Theme.Strong, new Rectangle(left, y, body.Right - left, Theme.Px(22)), Theme.Text, flags);
                string detail = string.Join(", ", System.Linq.Enumerable.Where(new[] { service.StartTime, service.Preacher }, t => t.Trim() != ""));
                TextRenderer.DrawText(e.Graphics, detail, Theme.Small, new Rectangle(left, y + Theme.Px(21), body.Right - left, Theme.Px(20)), Theme.TextMuted, flags);
            }
        }
    }
}
