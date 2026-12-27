using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>The windows for adding and changing something in the finances.</summary>
    internal static class FinanceDialogs
    {
        /// <summary>
        /// Adds a record, or corrects one: that voids the old record and saves a new one.
        /// Returns a message about what was saved, or null when nothing was.
        /// </summary>
        public static string Transaction(IWin32Window owner, FinanceStore store, FinanceKind kind, int? correct = null)
        {
            string saved = null;
            FinanceEntry old = null;
            DataTable accounts = null, methods = null, categories = null, givers = null;
            if (!Account.Try(() =>
            {
                old = correct.HasValue ? store.Entry(correct.Value) : null;
                // A record being corrected may use something that is no longer offered for new records.
                accounts = store.Accounts(correct.HasValue);
                methods = store.Methods(correct.HasValue);
                if (kind != FinanceKind.Transfer) categories = store.Categories(kind, correct.HasValue);
                if (kind == FinanceKind.Income && Session.Can(Area.Members, AccessLevel.View)) givers = store.Givers();
            })) return null;

            bool income = kind == FinanceKind.Income, transfer = kind == FinanceKind.Transfer;
            DateTimePicker date = null;
            TextBox description = null, amount = null, reference = null, notes = null, reason = null;
            ComboBox category = null, account = null, to = null, method = null;
            Control party = null;
            Label note = null;

            void Save()
            {
                var entry = new FinanceEntry
                {
                    Kind = kind, Date = date.Value, Description = description.Text, Amount = FinanceStore.ReadAmount(amount.Text), CategoryID = category == null ? null : Choice.Of(category),
                    AccountID = Choice.Of(account), ToAccountID = to == null ? null : Choice.Of(to), MethodID = Choice.Of(method), Party = party?.Text, Reference = reference.Text, Notes = notes.Text
                };
                entry.MemberID = Giver(party as ComboBox, entry.Party, old);
                if (correct.HasValue && !Changed(old, entry)) throw new UserMessageException("Nothing was changed.");
                int id = correct.HasValue ? store.Correct(correct.Value, entry, reason.Text) : store.Save(entry)[0];
                DataRow row = store.Transaction(id);
                saved = "Saved as " + row["Number"] + ((string)row["Status"] == "Pending" ? ". It waits for approval by a second person." : ".");
            }

            string name = income ? "income" : transfer ? "transfer" : "expense";
            using (var d = new FinanceDialog((correct.HasValue ? "Correct " : "Add ") + name, "Save", Save))
            {
                if (correct.HasValue) d.AddNote("The old record is voided and stays visible. The corrected one gets a new number.");
                date = d.AddDate("Date", old?.Date ?? DateTime.Today);
                date.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
                description = d.AddText("Description", old?.Description, 100);
                if (!transfer) category = d.AddList("Category", categories, old?.CategoryID);
                amount = d.AddAmount("Amount (E)", old?.Amount);
                account = d.AddList(transfer ? "From account" : income ? "Paid into" : "Paid from", accounts, old?.AccountID);
                if (transfer) to = d.AddList("To account", accounts, old?.ToAccountID);
                method = d.AddList("Payment method", methods, old?.MethodID);
                if (givers != null)
                {
                    var box = new ComboBox { DropDownStyle = ComboBoxStyle.DropDown, MaxLength = 100, AutoCompleteMode = AutoCompleteMode.SuggestAppend, AutoCompleteSource = AutoCompleteSource.ListItems };
                    Choice.Fill(d.Add("Received from", box), givers, old?.MemberID);
                    if (givers.Rows.Count == 1 && old?.MemberID == null) box.SelectedIndex = -1;
                    if (old != null) box.Text = old.Party ?? "";
                    party = box;
                }
                else if (!transfer)
                {
                    party = d.AddText(income ? "Received from" : "Paid to", old?.Party, 100);
                }

                reference = d.AddText("Reference", old?.Reference, 50);
                notes = d.AddText("Notes", old?.Notes, 500, 2);
                if (correct.HasValue) reason = d.AddText("Reason for the change", "", 200);
                note = d.AddNote(accounts.Rows.Count == 0 ? "There are no accounts yet. Add one on the page Accounts." : categories != null && categories.Rows.Count == 0 ? "There are no categories yet. Add one on the page Setup." : "");
                if (!correct.HasValue)
                {
                    d.AddButton("Save and next", () =>
                    {
                        if (!Account.Try(Save)) return;
                        note.Text = saved;
                        description.Clear();
                        amount.Clear();
                        reference.Clear();
                        notes.Clear();
                        if (party != null) party.Text = "";
                        if (party is ComboBox b) b.SelectedIndex = -1;
                        description.Focus();
                    });
                }

                d.ShowDialog(owner);
                return saved;
            }
        }

        /// <summary>Links the record to a member when the name is chosen from the list, or typed and carried by one member only.</summary>
        private static int? Giver(ComboBox box, string name, FinanceEntry old)
        {
            name = (name ?? "").Trim();
            if (name == "") return null;
            if (old?.MemberID != null && string.Equals(name, old.Party, StringComparison.CurrentCultureIgnoreCase)) return old.MemberID;
            if (box == null) return null;
            if (box.SelectedItem is Choice chosen && chosen.Name == name) return chosen.ID;
            Choice[] same = box.Items.Cast<Choice>().Where(c => string.Equals(c.Name, name, StringComparison.CurrentCultureIgnoreCase)).ToArray();
            return same.Length == 1 ? same[0].ID : null;
        }

        private static bool Changed(FinanceEntry a, FinanceEntry b)
        {
            string Text(string t) => (t ?? "").Trim();
            return a.Date.Date != b.Date.Date || a.Amount != b.Amount || a.CategoryID != b.CategoryID || a.AccountID != b.AccountID || a.ToAccountID != b.ToAccountID || a.MethodID != b.MethodID || a.MemberID != b.MemberID ||
                Text(a.Description) != Text(b.Description) || Text(a.Party) != Text(b.Party) || Text(a.Reference) != Text(b.Reference) || Text(a.Notes) != Text(b.Notes);
        }

        public static void Details(IWin32Window owner, DataRow r)
        {
            using (var d = new FinanceDialog(r["Number"] + ", " + ((string)r["Kind"]).ToLowerInvariant()))
            {
                bool income = (string)r["Kind"] == "Income";
                d.AddFact("Status", r["Status"]);
                d.AddFact("Date", r["Date"]);
                d.AddFact("Description", r["Description"]);
                d.AddFact("Category", r["Category"]);
                d.AddFact("Amount", FinanceChart.Money((decimal)r["Amount"]));
                d.AddFact("Account", r["Account"]);
                d.AddFact("Payment method", r["Method"]);
                d.AddFact(income ? "Received from" : "Paid to", r["Party"]);
                d.AddFact("Reference", r["Reference"]);
                d.AddFact("Notes", r["Notes"]);
                d.AddFact("Entered by", Who(r, "CreatedBy", "CreatedAt"));
                d.AddFact((string)r["Status"] == "Rejected" ? "Rejected by" : "Approved by", Who(r, "DecidedBy", "DecidedAt"));
                d.AddFact("Voided by", Who(r, "VoidedBy", "VoidedAt"));
                d.AddFact("Reason", r["Reason"]);
                d.AddFact("Corrects", r["ReplacesNumber"]);
                d.AddFact("Corrected by", r["ReplacedByNumber"]);
                d.ShowDialog(owner);
            }
        }

        private static string Who(DataRow r, string name, string time)
        {
            return r.IsNull(name) ? null : r[name] + (r.IsNull(time) ? "" : ", " + ((DateTime)r[time]).ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture));
        }

        public static Form Recurring(FinanceStore store, FinanceKind kind)
        {
            bool income = kind == FinanceKind.Income;
            TextBox description = null, amount = null, party = null;
            ComboBox category = null, account = null, method = null, often = null;
            DateTimePicker first = null, last = null;
            CheckBox ends = null;
            var d = new FinanceDialog(income ? "Add recurring income" : "Add recurring expense", "Save", () => store.AddRecurring(new FinanceEntry
            {
                Kind = kind, Date = first.Value, Description = description.Text, Amount = FinanceStore.ReadAmount(amount.Text), CategoryID = Choice.Of(category), AccountID = Choice.Of(account), MethodID = Choice.Of(method), Party = party.Text
            }, often.Text, ends.Checked ? last.Value : (DateTime?)null));
            description = d.AddText("Description", "", 100);
            category = d.AddList("Category", store.Categories(kind), null);
            amount = d.AddAmount("Amount each time (E)", null);
            account = d.AddList(income ? "Paid into" : "Paid from", store.Accounts(), null);
            method = d.AddList("Payment method", store.Methods(), null);
            party = d.AddText(income ? "Received from" : "Paid to", "", 100);
            often = d.AddList("Repeated", FinanceStore.Frequencies, "Monthly");
            first = d.AddDate("First date", DateTime.Today);
            ends = d.AddCheck("Stops after a last date", false);
            last = d.AddDate("Last date", DateTime.Today.AddYears(1));
            last.Enabled = false;
            ends.CheckedChanged += (sender, e) => last.Enabled = ends.Checked;
            d.AddNote("Nothing is recorded by itself. When it is due, choose Record due items.");
            return d;
        }

        public static Form FinanceAccount(FinanceStore store, DataRow row)
        {
            TextBox name = null, opening = null;
            ComboBox type = null;
            DateTimePicker date = null;
            CheckBox active = null;
            var d = new FinanceDialog(row == null ? "Add account" : "Change account", "Save", () => store.SaveAccount(row?["ID"] as int?, name.Text, type.Text, FinanceStore.ReadAmount(opening.Text, true), date.Value, active?.Checked ?? true));
            name = d.AddText("Name", row?["Name"] as string, 60);
            type = d.AddList("Type", FinanceStore.AccountTypes, row?["Type"] as string);
            opening = d.AddAmount("Opening balance (E)", row == null ? 0 : (decimal)row["OpeningBalance"], true);
            date = d.AddDate("Opening date", row == null ? DateTime.Today : (DateTime)row["OpeningDate"]);
            if (row != null) active = d.AddCheck("In use", (bool)row["IsActive"]);
            d.AddNote("The opening balance is what was in the account at the start of the opening date, before any record.");
            return d;
        }

        public static Form Category(FinanceStore store, DataRow row)
        {
            TextBox name = null;
            ComboBox kind = null, type = null;
            CheckBox active = null;
            var d = new FinanceDialog(row == null ? "Add category" : "Change category", "Save", () => store.SaveCategory(row?["ID"] as int?, kind.SelectedIndex == 0 ? FinanceKind.Income : FinanceKind.Expense, type.Text, name.Text, active?.Checked ?? true));
            name = d.AddText("Name", row?["Name"] as string, 50);
            kind = d.AddList("For", new[] { "Income", "Expense" }, row?["Kind"] as string);
            kind.Enabled = row == null;
            type = d.AddList("Counts as", FinanceStore.CategoryTypes, row?["Type"] as string ?? "Other");
            type.Enabled = kind.SelectedIndex == 0;
            kind.SelectedIndexChanged += (sender, e) =>
            {
                type.Enabled = kind.SelectedIndex == 0;
                if (!type.Enabled) type.SelectedItem = "Other";
            };
            if (row != null) active = d.AddCheck("In use", (bool)row["In use"]);
            d.AddNote("Tithes, offerings and donations are added up in the giving report." + (row == null ? "" : " A new name also applies to earlier records."));
            return d;
        }

        public static Form Method(FinanceStore store, DataRow row)
        {
            TextBox name = null;
            CheckBox active = null;
            var d = new FinanceDialog(row == null ? "Add payment method" : "Change payment method", "Save", () => store.SaveMethod(row?["ID"] as int?, name.Text, active?.Checked ?? true));
            name = d.AddText("Name", row?["Name"] as string, 40);
            if (row != null) active = d.AddCheck("In use", (bool)row["In use"]);
            return d;
        }

        public static Form Budget(FinanceStore store, int year, DataRow row)
        {
            TextBox amount = null;
            var d = new FinanceDialog("Budget for " + row["Category"], "Save", () => store.SaveBudget(year, (int)row["ID"], FinanceStore.ReadAmount(amount.Text, true)));
            amount = d.AddAmount("For the whole year (E)", row["Budget"] as decimal?);
            d.AddNote("The plan divides this into twelve equal months.");
            return d;
        }

        public static Form CopyBudgets(FinanceStore store, DataTable others, int year)
        {
            ComboBox from = null;
            var percent = new NumericUpDown { Minimum = -100, Maximum = 1000, DecimalPlaces = 1 };
            var d = new FinanceDialog("Copy budgets", "Copy", () =>
            {
                if (Choice.Of(from) == null) throw new UserMessageException("Please choose a year.");
                int count = store.CopyBudgets(Choice.Of(from).Value, year, percent.Value);
                if (count == 0) throw new UserMessageException("Nothing was copied: that year has no budgets, or this year has them already.");
            });
            from = d.AddList("From year", others, null);
            if (from.Items.Count > 0) from.SelectedIndex = 0;
            d.Add("Raise by %", percent, 100);
            d.AddNote("Budgets that are already set for this year stay as they are.");
            return d;
        }

        public static Form Year(FinanceStore store, DateTime suggestion)
        {
            DateTimePicker start = null;
            var d = new FinanceDialog("Add financial year", "Add", () => store.AddYear(start.Value));
            start = d.AddDate("First day", suggestion);
            d.AddNote("A financial year has twelve months and starts on the first day of a month, for example 2027-01-01 or 2027-07-01.");
            return d;
        }

        public static Form Settings(FinanceStore store)
        {
            FinanceSettings s = store.Settings();
            CheckBox on = null;
            TextBox limit = null, church = null, details = null;
            var d = new FinanceDialog("Approval and receipts", "Save", () => store.SaveSettings(new FinanceSettings { ApprovalLimit = on.Checked ? FinanceStore.ReadAmount(limit.Text) : (decimal?)null, ChurchName = church.Text, ChurchDetails = details.Text }));
            on = d.AddCheck("Large expenses need approval by a second person", s.ApprovalLimit.HasValue);
            limit = d.AddAmount("From this amount (E)", s.ApprovalLimit);
            limit.Enabled = on.Checked;
            on.CheckedChanged += (sender, e) => limit.Enabled = on.Checked;
            d.AddNote("Only someone who manages the finances can approve, and never their own entry. Two such people are needed if one of them enters expenses.");
            church = d.AddText("Church name", s.ChurchName, 100);
            details = d.AddText("Address and phone", s.ChurchDetails, 250, 3);
            return d;
        }
    }
}
