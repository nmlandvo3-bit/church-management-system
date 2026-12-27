using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace Church_Management_System.Look
{
    /// <summary>Prints the visible columns and lines of a list, with a title, repeated headings and page numbers.</summary>
    internal sealed class GridPrinter
    {
        private const int Space = 5;
        private int next;
        private int page;

        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Footer { get; set; }
        public bool Landscape { get; set; }

        /// <summary>Asks for the printer and prints.</summary>
        public void Print(DataGridView grid)
        {
            using (PrintDocument document = Document(grid))
            using (var dialog = new PrintDialog { Document = document, UseEXDialog = true })
            {
                if (dialog.ShowDialog(grid.FindForm()) == DialogResult.OK) document.Print();
            }
        }

        internal PrintDocument Document(DataGridView grid)
        {
            var document = new PrintDocument { DocumentName = Title };
            document.DefaultPageSettings.Landscape = Landscape;
            document.DefaultPageSettings.Margins = new Margins(60, 60, 60, 60);
            document.BeginPrint += (sender, e) => next = page = 0;
            document.PrintPage += (sender, e) => Draw(grid, e);
            return document;
        }

        private void Draw(DataGridView grid, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle area = e.MarginBounds;
            float y = area.Top;
            page++;
            using (var line = new Pen(Color.Silver))
            using (var wrap = new StringFormat { Trimming = StringTrimming.EllipsisWord })
            {
                if (page == 1)
                {
                    y += Text(g, Title, Theme.Title, Brushes.Black, area.Left, y, area.Width, wrap) + 4;
                    y += Text(g, SubTitle, Theme.Small, Brushes.DimGray, area.Left, y, area.Width, wrap) + 14;
                }

                DataGridViewColumn[] columns = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToArray();
                float total = Math.Max(1, columns.Sum(c => c.Width));
                float[] widths = columns.Select(c => c.Width / total * area.Width).ToArray();
                float bottom = area.Bottom - 30;
                y = Line(g, columns.Select(c => c.HeaderText).ToArray(), columns, widths, Theme.Strong, area.Left, y, bottom, wrap, line, true);

                bool any = false;
                DataGridViewRow[] rows = grid.Rows.Cast<DataGridViewRow>().Where(r => r.Visible && !r.IsNewRow).ToArray();
                while (next < rows.Length)
                {
                    string[] cells = columns.Select(c => Convert.ToString(rows[next].Cells[c.Index].FormattedValue)).ToArray();
                    // A line that is taller than a whole page is cut, so that printing always ends.
                    if (any && y + Height(g, cells, widths, Theme.Body, wrap) > bottom) break;
                    y = Line(g, cells, columns, widths, Theme.Body, area.Left, y, bottom, wrap, line, false);
                    any = true;
                    next++;
                }

                g.DrawString(Footer, Theme.Small, Brushes.DimGray, area.Left, area.Bottom - 18);
                string number = "Page " + page;
                g.DrawString(number, Theme.Small, Brushes.DimGray, area.Right - g.MeasureString(number, Theme.Small).Width, area.Bottom - 18);
                e.HasMorePages = next < rows.Length;
            }
        }

        private static float Text(Graphics g, string text, Font font, Brush brush, float x, float y, float width, StringFormat format)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            float height = g.MeasureString(text, font, new SizeF(width, 1000), format).Height;
            g.DrawString(text, font, brush, new RectangleF(x, y, width, height + 1), format);
            return height;
        }

        private static float Height(Graphics g, string[] cells, float[] widths, Font font, StringFormat format)
        {
            float height = font.GetHeight(g);
            for (int i = 0; i < cells.Length; i++)
                height = Math.Max(height, g.MeasureString(cells[i], font, new SizeF(Math.Max(1, widths[i] - 2 * Space), 1000), format).Height);
            return height + 2 * Space;
        }

        private static float Line(Graphics g, string[] cells, DataGridViewColumn[] columns, float[] widths, Font font, float x, float y, float bottom, StringFormat format, Pen line, bool heading)
        {
            float height = Math.Min(Height(g, cells, widths, font, format), bottom - y);
            if (heading) g.FillRectangle(Brushes.WhiteSmoke, x, y, widths.Sum(), height);
            for (int i = 0; i < cells.Length; i++)
            {
                format.Alignment = columns[i].DefaultCellStyle.Alignment.ToString().EndsWith("Right") ? StringAlignment.Far : StringAlignment.Near;
                g.DrawString(cells[i], font, Brushes.Black, new RectangleF(x + Space, y + Space, Math.Max(1, widths[i] - 2 * Space), Math.Max(1, height - Space)), format);
                x += widths[i];
            }

            format.Alignment = StringAlignment.Near;
            g.DrawLine(line, x - widths.Sum(), y + height, x, y + height);
            return y + height;
        }
    }
}
