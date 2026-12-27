using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Church_Management_System.Look
{
    /// <summary>Fills its area with a photo without stretching it, darkened so that a card on top stands out.</summary>
    public class PhotoPanel : Panel
    {
        private Image photo;

        public PhotoPanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        [DefaultValue(null)]
        public Image Photo
        {
            get { return photo; }
            set
            {
                photo = value;
                Invalidate();
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Theme.Navy);
            if (photo == null || Width == 0 || Height == 0) return;
            float scale = Math.Max((float)Width / photo.Width, (float)Height / photo.Height);
            float width = photo.Width * scale, height = photo.Height * scale;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.DrawImage(photo, (Width - width) / 2, (Height - height) / 2, width, height);
            using (var shade = new SolidBrush(Color.FromArgb(105, Theme.Navy))) e.Graphics.FillRectangle(shade, ClientRectangle);
        }
    }
}
