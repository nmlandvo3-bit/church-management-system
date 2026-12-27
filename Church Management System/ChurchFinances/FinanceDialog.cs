using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>A small window with fields below each other. The Finance pages fill it in; it has no layout of its own to design.</summary>
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class FinanceDialog : ChurchForm
    {
        private readonly TableLayoutPanel table = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 2 };
        private readonly FlowLayoutPanel buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, Anchor = AnchorStyles.Right, WrapContents = false };

        /// <summary>Without an action the window only shows something.</summary>
        public FinanceDialog(string title, string saveText = null, Action save = null)
        {
            Text = title;
            Name = "FinanceDialog";
            Font = Theme.Body;
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = MinimizeBox = ShowIcon = ShowInTaskbar = false;
            ClientSize = new Size(Theme.Px(200), Theme.Px(100));
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            table.Padding = new Padding(Theme.Px(18), Theme.Px(14), Theme.Px(18), Theme.Px(12));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            Controls.Add(table);
            if (save != null)
            {
                AcceptButton = AddButton(saveText, () =>
                {
                    if (Account.Try(save)) DialogResult = DialogResult.OK;
                });
            }

            Button cancel = AddButton(save == null ? "Close" : "Cancel", null);
            cancel.DialogResult = DialogResult.Cancel;
            CancelButton = cancel;
            if (save == null) AcceptButton = cancel;
        }

        /// <summary>Extra buttons come before Cancel.</summary>
        public Button AddButton(string text, Action click)
        {
            var button = new Button { Text = text, AutoSize = true, Padding = new Padding(Theme.Px(8), Theme.Px(3), Theme.Px(8), Theme.Px(3)), Margin = new Padding(Theme.Px(8), Theme.Px(10), 0, 0) };
            if (click != null) button.Click += (sender, e) => click();
            buttons.Controls.Add(button);
            if (CancelButton is Button cancel) buttons.Controls.SetChildIndex(button, buttons.Controls.GetChildIndex(cancel));
            return button;
        }

        public T Add<T>(string label, T control, int width = 320) where T : Control
        {
            table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, Theme.Px(6), Theme.Px(14), Theme.Px(6)) });
            control.Width = Theme.Px(width);
            control.Anchor = AnchorStyles.Left;
            control.AccessibleName = label;
            control.Margin = new Padding(0, Theme.Px(5), 0, Theme.Px(5));
            table.Controls.Add(control);
            return control;
        }

        public TextBox AddText(string label, string value, int longest, int lines = 1)
        {
            var box = new TextBox { Text = value, MaxLength = longest, Multiline = lines > 1 };
            if (lines > 1) box.Height = Theme.Px(20 * lines + 6);
            return Add(label, box);
        }

        public TextBox AddAmount(string label, decimal? value, bool minus = false)
        {
            var box = new TextBox { Text = value.HasValue ? FinanceStore.Format(value.Value) : "", MaxLength = 20, TextAlign = HorizontalAlignment.Right };
            box.KeyPress += (sender, e) => e.Handled = !char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9') && e.KeyChar != '.' && e.KeyChar != ',' && !(minus && e.KeyChar == '-');
            return Add(label, box, 160);
        }

        public ComboBox AddList(string label, DataTable table, int? chosen)
        {
            ComboBox box = Add(label, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
            Choice.Fill(box, table, chosen);
            return box;
        }

        public ComboBox AddList(string label, string[] items, string chosen)
        {
            ComboBox box = Add(label, new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList });
            box.Items.AddRange(items);
            box.SelectedItem = chosen ?? items[0];
            return box;
        }

        public DateTimePicker AddDate(string label, DateTime value)
        {
            return Add(label, new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd", Value = value }, 160);
        }

        public CheckBox AddCheck(string text, bool value)
        {
            var box = new CheckBox { Text = text, Checked = value, AutoSize = true, Margin = new Padding(0, Theme.Px(6), 0, Theme.Px(6)) };
            table.Controls.Add(new Label { AutoSize = true });
            table.Controls.Add(box);
            return box;
        }

        public Label AddNote(string text, bool muted = true)
        {
            var note = new Label { Text = text, AutoSize = true, MaximumSize = new Size(Theme.Px(470), 0), ForeColor = muted ? Theme.TextMuted : Theme.Text, Margin = new Padding(0, Theme.Px(4), 0, Theme.Px(8)) };
            table.Controls.Add(note);
            table.SetColumnSpan(note, 2);
            return note;
        }

        /// <summary>A name and a value to read. Empty values are left out.</summary>
        public void AddFact(string name, object value)
        {
            string text = FinanceReport.Show(value == DBNull.Value ? null : value);
            if (text == "") return;
            table.Controls.Add(new Label { Text = name, AutoSize = true, ForeColor = Theme.TextMuted, Margin = new Padding(0, Theme.Px(3), Theme.Px(18), Theme.Px(3)) });
            table.Controls.Add(new Label { Text = text, AutoSize = true, UseMnemonic = false, MaximumSize = new Size(Theme.Px(380), 0), Margin = new Padding(0, Theme.Px(3), 0, Theme.Px(3)) });
        }

        protected override void OnLoad(EventArgs e)
        {
            table.Controls.Add(buttons);
            table.SetColumnSpan(buttons, 2);
            ScreenStyle.Apply(this);
            base.OnLoad(e);
            ActiveControl = table.Controls.Cast<Control>().FirstOrDefault(c => (c is TextBox || c is ComboBox) && c.Enabled) ?? buttons;
        }

        /// <summary>Asks why something is done. Returns null when the person cancels.</summary>
        public static string Reason(IWin32Window owner, string title, string explanation, string button)
        {
            TextBox reason = null;
            using (var d = new FinanceDialog(title, button, () =>
            {
                if (reason.Text.Trim() == "") throw new UserMessageException("Please enter a reason.");
            }))
            {
                d.AddNote(explanation);
                reason = d.AddText("Reason", "", 200, 2);
                return d.ShowDialog(owner) == DialogResult.OK ? reason.Text.Trim() : null;
            }
        }
    }
}
