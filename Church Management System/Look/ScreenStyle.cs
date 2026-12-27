using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Church_Management_System.Look
{
    /// <summary>Gives ordinary screens the colours of the main window. Call Apply after InitializeComponent.</summary>
    internal static class ScreenStyle
    {
        public static void Apply(Form form)
        {
            form.BackColor = Theme.Surface;
            form.ForeColor = Theme.Text;
            Style(form, form.AcceptButton as Button);
        }

        private static void Style(Control parent, Button main)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is DataGridView grid) Style(grid);
                else if (control is Button button && !(control is FlatButton)) Style(button, button == main);
                else Style(control, main);
            }
        }

        internal static void Style(Button button, bool main)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
            button.Font = Theme.Strong;
            button.ForeColor = main ? Color.White : Theme.Text;
            // Windows writes on a switched-off button in dark letters, which cannot be read on the main colour.
            void Back()
            {
                button.BackColor = !main ? Theme.Surface : button.Enabled ? Theme.Accent : Theme.Border;
                button.FlatAppearance.BorderColor = main && button.Enabled ? Theme.Accent : Theme.Border;
            }

            Back();
            button.EnabledChanged += (sender, e) => Back();
            button.FlatAppearance.MouseOverBackColor = main ? Theme.AccentHover : Theme.Page;
        }

        internal static void Style(DataGridView grid)
        {
            grid.BackgroundColor = Theme.Surface;
            grid.GridColor = Theme.Border;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersDefaultCellStyle.BackColor = grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Page;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Text;
            grid.ColumnHeadersDefaultCellStyle.Font = Theme.Strong;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = Theme.Px(36);
            grid.RowTemplate.Height = Theme.Px(32);
            grid.DefaultCellStyle.ForeColor = Theme.Text;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xD5, 0xEC, 0xE8);
            grid.DefaultCellStyle.SelectionForeColor = Theme.Text;
        }

        /// <summary>Stands in for a person without a photo.</summary>
        public static Image NoPicture()
        {
            var image = new Bitmap(300, 300);
            using (Graphics g = Graphics.FromImage(image))
            using (var brush = new SolidBrush(Theme.TextMuted))
            {
                g.Clear(Theme.Border);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.FillEllipse(brush, 100, 60, 100, 100);
                g.FillPie(brush, 55, 180, 190, 240, 180, 180);
            }

            return image;
        }

        /// <summary>Turns a saved picture into an image, or returns null when it is missing or damaged.</summary>
        public static Image Picture(byte[] file)
        {
            if (file == null) return null;
            try
            {
                using (var stream = new MemoryStream(file))
                using (Image image = Image.FromStream(stream)) return new Bitmap(image);
            }
            catch (System.ArgumentException)
            {
                return null;
            }
        }
    }
}
