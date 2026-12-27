using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Church_Management_System.Look
{
    /// <summary>Colours, fonts and sizes of the program. Screens take them from here instead of choosing their own.</summary>
    internal static class Theme
    {
        public static readonly Color Page = Color.FromArgb(0xF3, 0xF5, 0xF8);
        public static readonly Color Surface = Color.White;
        public static readonly Color Border = Color.FromArgb(0xDD, 0xE2, 0xE9);
        public static readonly Color Text = Color.FromArgb(0x1B, 0x26, 0x38);
        public static readonly Color TextMuted = Color.FromArgb(0x56, 0x62, 0x75);
        public static readonly Color Navy = Color.FromArgb(0x14, 0x23, 0x3B);
        public static readonly Color NavyHover = Color.FromArgb(0x21, 0x35, 0x55);
        public static readonly Color NavyText = Color.FromArgb(0xE3, 0xE9, 0xF2);
        public static readonly Color NavyMuted = Color.FromArgb(0xA9, 0xB6, 0xC9);
        public static readonly Color Accent = Color.FromArgb(0x00, 0x76, 0x6A);
        public static readonly Color AccentHover = Color.FromArgb(0x00, 0x5F, 0x55);

        /// <summary>Chart colours, checked for colour-blind readers and contrast on white.</summary>
        public static readonly Color Income = Color.FromArgb(0x00, 0x89, 0x7B);
        public static readonly Color Expense = Color.FromArgb(0xC2, 0x85, 0x19);

        /// <summary>Over budget and other warnings. Always together with words.</summary>
        public static readonly Color Danger = Color.FromArgb(0xB3, 0x26, 0x1E);

        public static readonly Font Body = new Font("Segoe UI", 10F);
        public static readonly Font Small = new Font("Segoe UI", 9F);
        public static readonly Font Strong = new Font("Segoe UI Semibold", 10F);
        public static readonly Font Heading = new Font("Segoe UI Semibold", 11.5F);
        public static readonly Font Title = new Font("Segoe UI Semibold", 15F);
        public static readonly Font Figure = new Font("Segoe UI Semibold", 19F);
        public static readonly Font Icons = new Font("Segoe MDL2 Assets", 11F);

        private static readonly float Scale = ScreenScale();

        /// <summary>Converts a size at 100% display scaling to the scaling of this computer.</summary>
        public static int Px(int size)
        {
            return (int)Math.Round(size * Scale);
        }

        public static GraphicsPath Rounded(RectangleF box, float radius, bool topOnly = false)
        {
            float d = Math.Min(radius * 2, Math.Min(box.Width, topOnly ? box.Height * 2 : box.Height));
            var path = new GraphicsPath();
            if (d <= 0)
            {
                path.AddRectangle(box);
                return path;
            }

            path.AddArc(box.X, box.Y, d, d, 180, 90);
            path.AddArc(box.Right - d, box.Y, d, d, 270, 90);
            if (topOnly)
            {
                path.AddLine(box.Right, box.Bottom, box.X, box.Bottom);
            }
            else
            {
                path.AddArc(box.Right - d, box.Bottom - d, d, d, 0, 90);
                path.AddArc(box.X, box.Bottom - d, d, d, 90, 90);
            }

            path.CloseFigure();
            return path;
        }

        private static float ScreenScale()
        {
            using (Graphics screen = Graphics.FromHwnd(IntPtr.Zero)) return screen.DpiX / 96F;
        }
    }
}
