using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Look
{
    /// <summary>Prints a list, or one person's record with the photo.</summary>
    internal static class RecordPrinter
    {
        public static void List(DataGridView grid, string title)
        {
            new GridPrinter
            {
                Title = title,
                SubTitle = "Date: " + DateTime.Today.ToString("yyyy-MM-dd"),
                Footer = Church.Name + " Document"
            }.Print(grid);
        }

        public static void Preview(IWin32Window owner, string heading, string name, byte[] picture, IEnumerable<KeyValuePair<string, string>> details)
        {
            Account.Try(() =>
            {
                using (var document = new PrintDocument { DocumentName = name })
                using (var preview = new PrintPreviewDialog { Document = document, Width = Theme.Px(800), Height = Theme.Px(700) })
                {
                    document.PrintPage += (sender, e) => Draw(e, heading, name, picture, details);
                    preview.ShowDialog(owner);
                }
            });
        }

        internal static void Draw(PrintPageEventArgs e, string heading, string name, byte[] picture, IEnumerable<KeyValuePair<string, string>> details)
        {
            Rectangle page = e.MarginBounds;
            float y = page.Y;
            using (Image photo = ScreenStyle.Picture(picture))
            using (var line = new Pen(Color.Gray))
            {
                e.Graphics.DrawString(heading, Theme.Title, Brushes.Black, page.X, y);
                e.Graphics.DrawString("Date: " + DateTime.Today.ToString("yyyy-MM-dd"), Theme.Small, Brushes.Black, page.X, y + 32);
                y += 62;
                e.Graphics.DrawLine(line, page.X, y, page.Right, y);
                y += 18;
                if (photo != null)
                {
                    float scale = Math.Min(150F / photo.Width, 180F / photo.Height);
                    e.Graphics.DrawImage(photo, page.Right - photo.Width * scale, y, photo.Width * scale, photo.Height * scale);
                }

                e.Graphics.DrawString(name, Theme.Heading, Brushes.Black, new RectangleF(page.X, y, page.Width - 170, 50));
                y += 40;
                foreach (KeyValuePair<string, string> detail in details)
                {
                    var room = new SizeF(page.Width - 310, 200);
                    e.Graphics.DrawString(detail.Key, Theme.Body, Brushes.DimGray, page.X, y);
                    e.Graphics.DrawString(detail.Value, Theme.Body, Brushes.Black, new RectangleF(page.X + 130, y, room.Width, room.Height));
                    y += Math.Max(26, e.Graphics.MeasureString(detail.Value, Theme.Body, room).Height + 8);
                }
            }
        }
    }
}
