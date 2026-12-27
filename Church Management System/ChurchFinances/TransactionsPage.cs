using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>Every record of the books, with filters, receipts, approval and corrections.</summary>
    internal sealed class TransactionsPage : FinancePage
    {
        private static readonly string[] Statuses = { "Posted, pending", "Posted", "Pending", "Rejected", "Void" };

        private readonly DataGridView grid = NewGrid();
        private readonly Label count = Note();
        private readonly PeriodPicker period;
        private readonly TextBox search = new TextBox { MaxLength = 100 }, least = new TextBox { MaxLength = 20 }, most = new TextBox { MaxLength = 20 };
        private readonly ComboBox kind = List(), category = List(), account = List(), method = List(), status = List();
        private readonly Button details, receipt, correct, withdraw, approve, reject;
        private readonly Timer typing = new Timer { Interval = 300 };
        private bool loading = true;

        public TransactionsPage(FinanceForm host) : base(host)
        {
            FlowLayoutPanel actions = Row(), filters = Row(), choices = Row();
            if (CanChange)
            {
                AddButton(actions, "Add income", () => New(FinanceKind.Income), true);
                AddButton(actions, "Add expense", () => New(FinanceKind.Expense), true);
                AddButton(actions, "Transfer", () => New(FinanceKind.Transfer));
            }

            AddButton(actions, "Save as PDF or Excel", Export);
            AddButton(actions, "Clear filters", () => Use(new FinanceFilter()));
            AddField(filters, "Search", search, 160);
            filters.Controls.Add(period = new PeriodPicker(Store.Years()));
            kind.Items.AddRange(new object[] { "All kinds", "Income", "Expense", "Transfer" });
            status.Items.AddRange(Statuses);
            AddField(filters, "Kind", kind, 140);
            AddField(filters, "Category", category, 142);
            AddField(filters, "Account", account, 130);
            AddField(filters, "Payment method", method, 125);
            AddField(filters, "Status", status, 135);
            AddField(filters, "Amount from", least, 78);
            AddField(filters, "Amount to", most, 70);

            details = AddButton(choices, "Details", Details);
            receipt = AddButton(choices, "Receipt or voucher", Receipt);
            correct = AddButton(choices, "Correct", Correct);
            withdraw = AddButton(choices, "Void", Void);
            approve = AddButton(choices, "Approve", Approve);
            reject = AddButton(choices, "Reject", Reject);
            choices.Padding = new Padding(0, Theme.Px(8), 0, 0);
            Arrange(grid, new Control[] { actions, filters }, choices, count);

            typing.Tick += (sender, e) =>
            {
                typing.Stop();
                Reload();
            };
            foreach (TextBox box in new[] { search, least, most })
            {
                box.TextChanged += (sender, e) =>
                {
                    typing.Stop();
                    if (!loading) typing.Start();
                };
            }

            foreach (ComboBox box in new[] { kind, category, account, method, status }) box.SelectedIndexChanged += (sender, e) => Filtered();
            period.Changed += Filtered;
            grid.SelectionChanged += (sender, e) => ShowActions();
            grid.Resize += (sender, e) => FitColumns();
            grid.CellDoubleClick += (sender, e) =>
            {
                if (e.RowIndex >= 0) Details();
            };
            FillLists(new FinanceFilter());
            loading = false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) typing.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>Starts from another page with a filter. Nothing earlier stays active.</summary>
        public void Use(FinanceFilter f)
        {
            loading = true;
            period.Set(f.From, f.To);
            search.Text = f.Search ?? "";
            least.Text = f.Least.HasValue ? FinanceStore.Format(f.Least.Value) : "";
            most.Text = f.Most.HasValue ? FinanceStore.Format(f.Most.Value) : "";
            FillLists(f);
            loading = false;
            typing.Stop();
            Reload();
        }

        private void FillLists(FinanceFilter f)
        {
            kind.SelectedIndex = f.Kind.HasValue ? (int)f.Kind.Value + 1 : 0;
            status.SelectedIndex = Math.Max(0, Array.IndexOf(Statuses, f.Status));
            Account.Try(() =>
            {
                Choice.Fill(category, Named(Store.Categories(null, true)), f.CategoryID, "All categories");
                Choice.Fill(account, Store.Accounts(true), f.AccountID, "All accounts");
                Choice.Fill(method, Store.Methods(true), f.MethodID, "All methods");
            });
        }

        /// <summary>A name used for both income and expenses is told apart.</summary>
        private static DataTable Named(DataTable categories)
        {
            var twice = new HashSet<string>(categories.Rows.Cast<DataRow>().GroupBy(r => ((string)r["Name"]).ToUpperInvariant()).Where(g => g.Count() > 1).Select(g => g.Key));
            categories.Columns["Name"].MaxLength = -1;
            categories.Columns["Name"].ReadOnly = false;
            foreach (DataRow r in categories.Rows)
            {
                if (twice.Contains(((string)r["Name"]).ToUpperInvariant())) r["Name"] = r["Name"] + " (" + ((string)r["Kind"]).ToLowerInvariant() + ")";
            }

            return categories;
        }

        private void Filtered()
        {
            if (!loading) Reload();
        }

        private FinanceFilter Filter()
        {
            return new FinanceFilter
            {
                From = period.From, To = period.To, Kind = kind.SelectedIndex > 0 ? (FinanceKind)(kind.SelectedIndex - 1) : (FinanceKind?)null, CategoryID = Choice.Of(category), AccountID = Choice.Of(account),
                MethodID = Choice.Of(method), Status = status.SelectedIndex > 0 ? status.Text : null, Least = Amount(least), Most = Amount(most), Search = search.Text
            };
        }

        private static decimal? Amount(Control box) => box.Text.Trim() == "" ? (decimal?)null : FinanceStore.ReadAmount(box.Text, true);

        /// <summary>The filters in words, for paper and files.</summary>
        private string Words()
        {
            var words = new List<string> { period.Words };
            foreach (ComboBox box in new[] { kind, category, account, method, status }) if (box.SelectedIndex > 0) words.Add(box.Text);
            if (search.Text.Trim() != "") words.Add("search: " + search.Text.Trim());
            if (least.Text.Trim() != "") words.Add("from E " + least.Text.Trim());
            if (most.Text.Trim() != "") words.Add("up to E " + most.Text.Trim());
            return string.Join(", ", words);
        }

        public override void Reload()
        {
            if (period.From > period.To)
            {
                grid.DataSource = null;
                count.Text = "The first date is after the last date.";
                ShowActions();
                return;
            }

            if (!Account.Try(() => Show(grid, Store.Transactions(Filter()), "Number:62", "Date:78", "Kind:65", "Description:170", "Category:105", "Name:105", "Account:105", "Method:90", "Amount:85", "Status:65"))) return;
            FitColumns();
            decimal income = 0, expenses = 0;
            foreach (DataRow r in ((DataTable)grid.DataSource).Rows)
            {
                if ((string)r["Status"] != "Posted") continue;
                if ((string)r["Kind"] == "Income") income += (decimal)r["Amount"];
                if ((string)r["Kind"] == "Expense") expenses += (decimal)r["Amount"];
            }

            count.Text = grid.Rows.Count == 0 ? "No records found." : (grid.Rows.Count == 1 ? "1 record" : grid.Rows.Count + " records") + ". Posted income " + FinanceChart.Money(income) + ", expenses " + FinanceChart.Money(expenses) + ", difference " + FinanceChart.Money(income - expenses) + ".";
            ShowActions();
        }

        /// <summary>Numbers and dates are always complete. A narrow window leaves out what Details shows as well.</summary>
        private void FitColumns()
        {
            if (grid.Columns.Count == 0) return;
            foreach (string name in new[] { "Number", "Kind", "Status" }) grid.Columns[name].MinimumWidth = Theme.Px(74);
            grid.Columns["Method"].Visible = grid.Width >= Theme.Px(960);
            grid.Columns["Name"].Visible = grid.Width >= Theme.Px(860);
        }

        private void ShowActions()
        {
            DataRow r = Line(grid);
            string state = r?["Status"] as string;
            details.Enabled = receipt.Enabled = r != null;
            correct.Visible = withdraw.Visible = CanManage;
            approve.Visible = reject.Visible = CanManage;
            correct.Enabled = withdraw.Enabled = state == "Posted" || state == "Pending";
            approve.Enabled = reject.Enabled = state == "Pending";
        }

        private void New(FinanceKind which)
        {
            string saved = FinanceDialogs.Transaction(Host, Store, which);
            if (saved == null) return;
            Reload();
            count.Text = saved + " " + count.Text;
        }

        private void Details()
        {
            DataRow r = Need(grid, "a record");
            if (r != null) Account.Try(() => FinanceDialogs.Details(Host, Store.Transaction((int)r["ID"])));
        }

        private void Correct()
        {
            DataRow r = Need(grid, "a record");
            if (r == null) return;
            string saved = FinanceDialogs.Transaction(Host, Store, (FinanceKind)Enum.Parse(typeof(FinanceKind), (string)r["Kind"]), (int)r["ID"]);
            if (saved == null) return;
            Reload();
            count.Text = saved + " " + count.Text;
        }

        private static string Describe(DataRow r) => r["Number"] + ", " + r["Description"] + ", " + FinanceChart.Money((decimal)r["Amount"]);

        private void Void()
        {
            DataRow r = Need(grid, "a record");
            if (r == null) return;
            string reason = FinanceDialog.Reason(Host, "Void a record", Describe(r) + "\n\nThe record no longer counts in any total. It stays visible under the status Void, and this cannot be undone.", "Void");
            if (reason != null) Do(() => Store.Void((int)r["ID"], reason));
        }

        private void Approve()
        {
            DataRow r = Need(grid, "a record");
            if (r != null && Sure("Approve this expense?\n\n" + Describe(r))) Do(() => Store.Approve((int)r["ID"]));
        }

        private void Reject()
        {
            DataRow r = Need(grid, "a record");
            if (r == null) return;
            string reason = FinanceDialog.Reason(Host, "Reject an expense", Describe(r), "Reject");
            if (reason != null) Do(() => Store.Reject((int)r["ID"], reason));
        }

        private void Receipt()
        {
            DataRow r = Need(grid, "a record");
            if (r != null) FinanceExport.SaveReceipt(Host, Store, (int)r["ID"]);
        }

        private void Export()
        {
            FinanceExport.Save(Host, Store, () => Reports.TransactionList(Filter(), Words()));
        }
    }
}
