using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Church_Management_System.Look
{
    /// <summary>A scrolling page with buttons, figures and cards, fitted to the width of the window.</summary>
    internal abstract class CardsView : Panel
    {
        protected CardsView()
        {
            Dock = DockStyle.Fill;
            AutoScroll = true;
            BackColor = Theme.Page;
            DoubleBuffered = true;
        }

        public List<Control> Shortcuts { get; } = new List<Control>();
        public List<Control> Tiles { get; } = new List<Control>();
        public List<Control> Items { get; } = new List<Control>();

        /// <summary>Removes everything, before the new figures are added.</summary>
        public void Clear()
        {
            SuspendLayout();
            foreach (Control old in Controls.Cast<Control>().ToArray()) old.Dispose();
            Shortcuts.Clear();
            Tiles.Clear();
            Items.Clear();
        }

        public void Apply()
        {
            Control[] all = Shortcuts.Concat(Tiles).Concat(Items).ToArray();
            for (int i = 0; i < all.Length; i++) all[i].TabIndex = i;
            Controls.AddRange(all);
            ResumeLayout();
            PerformLayout();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            Arrange();
            base.OnLayout(e);
        }

        /// <summary>Fits everything to the width of the window: fewer columns when it is narrow.</summary>
        private void Arrange()
        {
            // Room for the scrollbar is always kept free, so its appearance never changes the arrangement.
            int inside = Width - SystemInformation.VerticalScrollBarWidth;
            if (Tiles.Count == 0 || inside < Theme.Px(300)) return;
            SuspendLayout();
            int gap = Theme.Px(16), edge = Theme.Px(24), width = inside - 2 * edge;
            int x = edge, y = Theme.Px(20) + AutoScrollPosition.Y;
            foreach (Control button in Shortcuts)
            {
                if (x > edge && x + button.Width > edge + width)
                {
                    x = edge;
                    y += Theme.Px(46);
                }

                if (button is ComboBox) button.Location = new Point(x, y + (Theme.Px(38) - button.Height) / 2);
                else button.SetBounds(x, y, button.Width, Theme.Px(38));
                x += button.Width + Theme.Px(10);
            }

            if (Shortcuts.Count > 0) y += Theme.Px(54);
            int fit = Math.Max(1, (width + gap) / (Theme.Px(200) + gap));
            // Nine tiles in rows of seven would leave a ragged second row, so the rows are made even.
            int rows = (Tiles.Count + fit - 1) / fit, columns = (Tiles.Count + rows - 1) / rows;
            int each = (width - gap * (columns - 1)) / columns;
            if (Tiles.Count < 3) each = Math.Min(Theme.Px(320), each);
            for (int i = 0; i < Tiles.Count; i++) Tiles[i].SetBounds(edge + i % columns * (each + gap), y + i / columns * (Theme.Px(112) + gap), each, Theme.Px(112));
            y += rows * (Theme.Px(112) + gap);

            bool two = width >= Theme.Px(740);
            for (int i = 0; i < Items.Count; i++)
            {
                bool pair = two && i + 1 < Items.Count;
                if (!pair)
                {
                    Items[i].SetBounds(edge, y, width, Items[i].Height);
                    y += Items[i].Height + gap;
                    continue;
                }

                int left = (width - gap) * (Items[i] is FinanceChart ? 62 : 50) / 100, height = Math.Max(Items[i].Height, Items[i + 1].Height);
                Items[i].SetBounds(edge, y, left, height);
                Items[i + 1].SetBounds(edge + left + gap, y, width - gap - left, height);
                y += height + gap;
                i++;
            }

            AutoScrollMinSize = new Size(0, y - AutoScrollPosition.Y + Theme.Px(8));
            ResumeLayout(false);
        }
    }
}
