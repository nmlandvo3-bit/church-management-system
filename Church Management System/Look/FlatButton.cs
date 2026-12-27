using System;
using System.Drawing;
using System.Windows.Forms;

namespace Church_Management_System.Look
{
    /// <summary>A flat button with an optional icon. Used for the side menu and the bar at the top.</summary>
    internal sealed class FlatButton : Button
    {
        private bool hot;

        public FlatButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            Cursor = Cursors.Hand;
            Font = Theme.Body;
        }

        /// <summary>A character of the Segoe MDL2 Assets font that comes with Windows.</summary>
        public string Icon { get; set; }

        /// <summary>An icon at the right edge, such as an arrow.</summary>
        public string EndIcon { get; set; }

        public int Indent { get; set; }
        public bool Active { get; set; }
        public bool Outlined { get; set; }
        public Color Hover { get; set; } = Theme.NavyHover;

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
            Graphics g = e.Graphics;
            g.Clear(hot || Active ? Hover : BackColor);
            if (Active) using (var mark = new SolidBrush(Theme.Income)) g.FillRectangle(mark, 0, 0, Theme.Px(4), Height);
            if (Outlined) using (var line = new Pen(Theme.Border)) g.DrawRectangle(line, 0, 0, Width - 1, Height - 1);

            const TextFormatFlags middle = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            int left = Theme.Px(14 + Indent), right = Width - Theme.Px(12);
            if (Icon != null)
            {
                TextRenderer.DrawText(g, Icon, Theme.Icons, new Rectangle(left, 0, Theme.Px(20), Height), ForeColor, middle);
                left += Theme.Px(30);
            }

            if (EndIcon != null)
            {
                right -= Theme.Px(16);
                TextRenderer.DrawText(g, EndIcon, Theme.Icons, new Rectangle(right, 0, Theme.Px(18), Height), ForeColor, middle);
            }

            TextRenderer.DrawText(g, Text, Font, new Rectangle(left, 0, right - left, Height), ForeColor, middle | TextFormatFlags.EndEllipsis);
            if (Focused && ShowFocusCues)
            {
                var box = new Rectangle(2, 2, Width - 5, Height - 5);
                using (var line = new Pen(ForeColor)) g.DrawRectangle(line, box);
            }
        }
    }
}
