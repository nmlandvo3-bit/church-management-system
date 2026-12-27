using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Look
{
    /// <summary>Income and expenses for each month of a year. Pointing at a month shows its amounts.</summary>
    internal sealed class FinanceChart : Card
    {
        private readonly FinanceFigures figures;
        private readonly ToolTip tip = new ToolTip { InitialDelay = 0, ReshowDelay = 0, AutoPopDelay = 20000 };
        private readonly ComboBox years = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.Body, AccessibleName = "Year" };
        private int month = -1;

        public FinanceChart(FinanceFigures figures)
        {
            this.figures = figures;
            Heading = "Income and expenses, " + figures.Name;
            foreach (int year in figures.Years) years.Items.Add(year);
            years.SelectedItem = figures.Year;
            years.SelectedIndexChanged += (sender, e) => YearChosen?.Invoke((int)years.SelectedItem);
            if (years.Items.Count > 0) Controls.Add(years);
        }

        public event Action<int> YearChosen;

        private Rectangle Plot
        {
            get
            {
                Rectangle body = Body;
                return Rectangle.FromLTRB(body.X + Theme.Px(50), body.Y + Theme.Px(34), body.Right, body.Bottom - Theme.Px(20));
            }
        }

        public static string Money(decimal amount)
        {
            return (amount < 0 ? "-E " : "E ") + FinanceReport.Show(Math.Abs(amount));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) tip.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            years.SetBounds(Width - Theme.Px(110), Theme.Px(13), Theme.Px(90), years.Height);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Rectangle plot = Plot;
            int now = plot.Contains(e.Location) ? Math.Min(11, (e.X - plot.X) * 12 / plot.Width) : -1;
            if (now == month) return;
            month = now;
            Invalidate();
            if (month < 0) tip.Hide(this);
            else tip.Show(MonthText(month), this, plot.X + plot.Width * month / 12 + Theme.Px(12), plot.Y - Theme.Px(50));
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            month = -1;
            tip.Hide(this);
            Invalidate();
        }

        private string MonthText(int index)
        {
            return figures.Start.AddMonths(index).ToString("MMMM yyyy", CultureInfo.InvariantCulture) + "\nIncome: " + Money(figures.Income[index]) +
                "\nExpenses: " + Money(figures.Expenses[index]) + "\nDifference: " + Money(figures.Income[index] - figures.Expenses[index]);
        }

        /// <summary>A round step that puts about four lines behind the bars.</summary>
        internal static decimal Step(decimal largest)
        {
            if (largest <= 0) return 0;
            double raw = (double)largest / 4, size = Math.Pow(10, Math.Floor(Math.Log10(raw)));
            double[] round = { 1, 2, 2.5, 5, 10 };
            return Math.Max(1, (decimal)(round.First(r => r * size >= raw * 0.999999) * size));
        }

        /// <summary>Every number on the axis uses the same unit, chosen by the highest one.</summary>
        internal static string Axis(decimal value, decimal top)
        {
            string unit = "";
            decimal size = 1;
            foreach (string larger in new[] { "K", "M", "B" })
            {
                if (top < size * 10000) break;
                size *= 1000;
                unit = larger;
            }

            return value == 0 ? "0" : (value / size).ToString("0.##", CultureInfo.InvariantCulture) + unit;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            decimal largest = Math.Max(figures.Income.Max(), figures.Expenses.Max()), step = Step(largest);
            if (step == 0)
            {
                Message(g, "No income or expenses are recorded in " + figures.Name + ".");
                return;
            }

            int x = Key(g, "Income", Theme.Income, Body.X);
            Key(g, "Expenses", Theme.Expense, x);
            Rectangle plot = Plot;
            decimal top = Math.Ceiling(largest / step) * step;
            using (var line = new Pen(Theme.Border))
            {
                g.SmoothingMode = SmoothingMode.None;
                for (decimal value = 0; value <= top; value += step)
                {
                    int y = plot.Bottom - (int)(plot.Height * value / top);
                    g.DrawLine(line, plot.X, y, plot.Right, y);
                    TextRenderer.DrawText(g, Axis(value, top), Theme.Small, new Rectangle(Body.X, y - Theme.Px(10), Theme.Px(42), Theme.Px(20)), Theme.TextMuted,
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }

                g.SmoothingMode = SmoothingMode.AntiAlias;
            }

            float slot = plot.Width / 12F, gap = Theme.Px(2), bar = Math.Min(Theme.Px(24), slot * 0.34F);
            for (int i = 0; i < 12; i++)
            {
                if (i == month) using (var shade = new SolidBrush(Color.FromArgb(18, Theme.Navy))) g.FillRectangle(shade, plot.X + i * slot, plot.Y, slot, plot.Height);
                float middle = plot.X + (i + 0.5F) * slot;
                Column(g, plot, middle - gap / 2 - bar, bar, figures.Income[i] / top, Theme.Income);
                Column(g, plot, middle + gap / 2, bar, figures.Expenses[i] / top, Theme.Expense);
                TextRenderer.DrawText(g, figures.Start.AddMonths(i).ToString("MMM", CultureInfo.InvariantCulture), Theme.Small,
                    new Rectangle((int)(plot.X + i * slot), plot.Bottom + Theme.Px(4), (int)slot, Theme.Px(18)), Theme.TextMuted, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);
            }
        }

        private static int Key(Graphics g, string text, Color color, int x)
        {
            int y = Theme.Px(56);
            using (var brush = new SolidBrush(color)) g.FillRectangle(brush, x, y + Theme.Px(3), Theme.Px(12), Theme.Px(12));
            TextRenderer.DrawText(g, text, Theme.Small, new Point(x + Theme.Px(16), y), Theme.Text);
            return x + Theme.Px(34) + TextRenderer.MeasureText(text, Theme.Small).Width;
        }

        private static void Column(Graphics g, Rectangle plot, float x, float width, decimal share, Color color)
        {
            if (share <= 0) return;
            float height = Math.Max(1, (float)(plot.Height * share));
            using (var brush = new SolidBrush(color))
            using (GraphicsPath path = Theme.Rounded(new RectangleF(x, plot.Bottom - height, width, height), Theme.Px(4), true)) g.FillPath(brush, path);
        }
    }
}
