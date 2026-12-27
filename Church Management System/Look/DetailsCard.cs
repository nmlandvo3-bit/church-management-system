using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Church_Management_System.Look
{
    /// <summary>A picture, a name and a list of details.</summary>
    public class DetailsCard : Panel
    {
        private Image picture;
        private string title = "";
        private KeyValuePair<string, string>[] details = new KeyValuePair<string, string>[0];

        public DetailsCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        /// <summary>Shows a record. The card disposes of the picture when it is replaced.</summary>
        public void Display(string title, Image picture, IEnumerable<KeyValuePair<string, string>> details)
        {
            this.picture?.Dispose();
            this.picture = picture;
            this.title = title;
            this.details = details.ToArray();
            AccessibleName = title + ". " + string.Join(". ", this.details.Select(d => d.Key + ": " + d.Value));
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) picture?.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.Page);
            int edge = Theme.Px(18), width = Width - 2 * edge, y = edge;
            if (picture != null)
            {
                // In a low window the picture gives way to the details.
                int height = System.Math.Max(Theme.Px(60), System.Math.Min(Theme.Px(150), Height - Theme.Px(360)));
                float scale = System.Math.Min((float)width / picture.Width, (float)height / picture.Height);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(picture, edge, y, picture.Width * scale, picture.Height * scale);
                y += height + Theme.Px(12);
            }

            y += Write(g, title, Theme.Heading, Theme.Text, edge, y, width) + Theme.Px(8);
            int names = Theme.Px(100);
            foreach (KeyValuePair<string, string> detail in details)
            {
                Write(g, detail.Key, Theme.Small, Theme.TextMuted, edge, y + 1, names);
                y += System.Math.Max(Write(g, detail.Value, Theme.Body, Theme.Text, edge + names, y, width - names), Theme.Px(20)) + Theme.Px(6);
            }
        }

        private static int Write(Graphics g, string text, Font font, Color color, int x, int y, int width)
        {
            const TextFormatFlags flags = TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl;
            Size size = TextRenderer.MeasureText(g, text, font, new Size(width, int.MaxValue), flags);
            TextRenderer.DrawText(g, text, font, new Rectangle(x, y, width, size.Height), color, flags);
            return size.Height;
        }
    }
}
