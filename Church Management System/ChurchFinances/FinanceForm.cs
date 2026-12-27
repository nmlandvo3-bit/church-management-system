using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>The Finance window: a menu on the left and one page at a time next to it.</summary>
    public partial class FinanceForm : ChurchForm
    {
        // In the order of FinanceView.
        private static readonly string[] Titles = { "Dashboard", "Transactions", "Budgets", "Recurring items", "Accounts", "Reports", "Setup" };
        private static readonly string[] Icons = { "\uE80F", "\uE8C7", "\uE9D2", "\uE8EE", "\uE825", "\uE9F9", "\uE713" };

        private readonly Dictionary<FinanceView, FinancePage> pages = new Dictionary<FinanceView, FinancePage>();
        private readonly FlatButton[] menu = new FlatButton[Titles.Length];
        private readonly FinanceView start;

        public FinanceForm() : this(FinanceView.Dashboard)
        {
        }

        public FinanceForm(FinanceView view)
        {
            InitializeComponent();
            start = view;
            BackColor = Theme.Page;
            pnlMenu.BackColor = Theme.Navy;
            pnlMenu.Width = Theme.Px(200);
            pnlHead.BackColor = Theme.Surface;
            lblTitle.ForeColor = Theme.Text;
            for (int i = 0; i < Titles.Length; i++)
            {
                var page = (FinanceView)i;
                menu[i] = new FlatButton { Text = Titles[i], Icon = Icons[i], BackColor = Theme.Navy, ForeColor = Theme.NavyText, Bounds = new Rectangle(0, Theme.Px(16 + 44 * i), Theme.Px(200), Theme.Px(42)), TabIndex = i };
                menu[i].Click += (sender, e) => Open(page);
            }

            pnlMenu.Controls.AddRange(menu);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Screens.Allowed(GetType())) Open(start);
        }

        /// <summary>Shows a page with fresh figures. Transactions can start with a filter.</summary>
        internal void Open(FinanceView view, FinanceFilter filter = null)
        {
            if (!pages.TryGetValue(view, out FinancePage page))
            {
                if (!Account.Try(() => page = Create(view))) return;
                pages[view] = page;
                page.Visible = false;
                pnlContent.Controls.Add(page);
            }

            if (filter != null) ((TransactionsPage)page).Use(filter);
            lblTitle.Text = Titles[(int)view];
            for (int i = 0; i < menu.Length; i++)
            {
                menu[i].Active = i == (int)view;
                menu[i].Invalidate();
            }

            page.Reload();
            page.Visible = true;
            page.BringToFront();
            foreach (FinancePage other in pages.Values) other.Visible = other == page;
        }

        private FinancePage Create(FinanceView view)
        {
            switch (view)
            {
                case FinanceView.Transactions: return new TransactionsPage(this);
                case FinanceView.Budgets: return new BudgetsPage(this);
                case FinanceView.Recurring: return new RecurringPage(this);
                case FinanceView.Accounts: return new AccountsPage(this);
                case FinanceView.Reports: return new ReportsPage(this);
                case FinanceView.Setup: return new SetupPage(this);
                default: return new FinanceDashboardPage(this);
            }
        }
    }
}
