using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Church_Management_System.Look
{
    /// <summary>Short messages that lead to the page where something must be done.</summary>
    internal sealed class NoticeCard : Card
    {
        public void Add(string text, Action open)
        {
            int count = Controls.Count;
            var button = new FlatButton { Text = text, EndIcon = "\uE76C", BackColor = Theme.Surface, ForeColor = Theme.Text, Hover = Theme.Page, Outlined = true, TabIndex = count };
            button.Click += (sender, e) => open();
            Controls.Add(button);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            Rectangle body = Body;
            for (int i = 0; i < Controls.Count; i++)
            {
                Controls[i].SetBounds(body.X, body.Y + i * Theme.Px(46), body.Width, Theme.Px(38));
                Controls[i].Visible = Controls[i].Bottom <= body.Bottom + Theme.Px(8);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Controls.Count == 0) Message(e.Graphics, "Nothing needs attention now.");
        }
    }

    /// <summary>How much of each expense budget is used.</summary>
    internal sealed class BudgetCard : Card
    {
        private const int RowHeight = 48;
        private readonly DataRow[] rows;

        public BudgetCard(DataTable budgets)
        {
            rows = budgets.Rows.Cast<DataRow>().Where(r => (string)r["Kind"] == "Expense" && !r.IsNull("Used")).OrderByDescending(r => (decimal)r["Used"]).Take(6).ToArray();
        }

        public int WantedHeight => Theme.Px(76 + RowHeight * Math.Max(rows.Length, 1));

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            if (rows.Length == 0)
            {
                Message(g, "No budgets are set for this year.");
                return;
            }

            Rectangle body = Body;
            const TextFormatFlags flags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
            for (int i = 0; i < rows.Length; i++)
            {
                DataRow r = rows[i];
                decimal used = (decimal)r["Used"];
                bool over = (string)r["State"] == "Over budget";
                int y = body.Y + i * Theme.Px(RowHeight);
                string amounts = FinanceChart.Money((decimal)r["Actual"]) + " of " + FinanceChart.Money((decimal)r["Budget"]) + ", " + used.ToString("0.#", CultureInfo.InvariantCulture) + "%" + (over ? ", over budget" : "");
                int wide = Math.Min(body.Width * 2 / 3, TextRenderer.MeasureText(g, amounts, Theme.Small, Size.Empty, flags).Width);
                TextRenderer.DrawText(g, (string)r["Category"], Theme.Body, new Rectangle(body.X, y, body.Width - wide - Theme.Px(10), Theme.Px(22)), Theme.Text, flags);
                TextRenderer.DrawText(g, amounts, Theme.Small, new Rectangle(body.Right - wide, y + Theme.Px(2), wide, Theme.Px(20)), over ? Theme.Danger : Theme.TextMuted, flags);
                Bar(g, new RectangleF(body.X, y + Theme.Px(26), body.Width, Theme.Px(8)), Theme.Border);
                if (used > 0) Bar(g, new RectangleF(body.X, y + Theme.Px(26), Math.Max(Theme.Px(6), body.Width * (float)Math.Min(100, used) / 100), Theme.Px(8)), over ? Theme.Danger : Theme.Income);
            }
        }

        private static void Bar(Graphics g, RectangleF box, Color color)
        {
            using (var brush = new SolidBrush(color))
            using (var path = Theme.Rounded(box, Theme.Px(4))) g.FillPath(brush, path);
        }
    }
}
