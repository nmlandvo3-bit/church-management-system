using System;
using System.Data;
using System.Windows.Forms;
using Church_Management_System.Look;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Security
{
    public partial class UsersForm : ChurchForm
    {
        private readonly UserStore store = new UserStore(Session.ConnectionString);

        public UsersForm()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
            lblPerson.Font = lblAddTitle.Font = Theme.Heading;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!Screens.Allowed(GetType())) return;
            Account.Try(() =>
            {
                string[] roles = store.Roles();
                cmbRole.Items.AddRange(roles);
                cmbNewRole.Items.AddRange(roles);
            });
            Reload();
        }

        private void Reload()
        {
            string name = grid.CurrentRow?.Cells[0].Value as string;
            Account.Try(() => grid.DataSource = store.List());
            if (grid.Columns.Count > 3)
            {
                grid.Columns[0].FillWeight = grid.Columns[1].FillWeight = 135;
                grid.Columns[2].FillWeight = 70;
                grid.Columns[3].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            }

            foreach (DataGridViewRow row in grid.Rows)
                if ((string)row.Cells[0].Value == name) grid.CurrentCell = row.Cells[0];
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            lblPerson.Text = (string)grid.CurrentRow.Cells[0].Value;
            cmbNewRole.SelectedItem = grid.CurrentRow.Cells[1].Value;
            btnActive.Text = (bool)grid.CurrentRow.Cells[2].Value ? "Stop from signing in" : "Allow to sign in again";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!RoleChosen(cmbRole)) return;
            string password = null, name = txtName.Text.Trim();
            if (!Account.Try(() => password = store.Add(name, (string)cmbRole.SelectedItem))) return;
            Reload();
            txtName.Clear();
            cmbRole.SelectedIndex = -1;
            ShowPassword(name, password);
        }

        private void btnRole_Click(object sender, EventArgs e)
        {
            string name = Selected();
            if (name == null || !RoleChosen(cmbNewRole)) return;
            string role = (string)cmbNewRole.SelectedItem;
            if (Sure("Give " + name + " the role " + role + "? It applies the next time they sign in.") && Account.Try(() => store.SetRole(name, role))) Reload();
        }

        private void btnActive_Click(object sender, EventArgs e)
        {
            string name = Selected();
            if (name == null) return;
            bool active = (bool)grid.CurrentRow.Cells[2].Value;
            if (Sure((active ? "Stop " : "Allow ") + name + (active ? " from signing in?" : " to sign in again?")) && Account.Try(() => store.SetActive(name, !active))) Reload();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            string name = Selected(), password = null;
            if (name == null || !Sure("Give " + name + " a new temporary password? The old one stops working.")) return;
            if (Account.Try(() => password = store.ResetPassword(name))) ShowPassword(name, password);
        }

        private string Selected()
        {
            if (grid.CurrentRow == null) return null;
            string name = (string)grid.CurrentRow.Cells[0].Value;
            if (!string.Equals(name, Session.Username, StringComparison.OrdinalIgnoreCase)) return name;
            MessageBox.Show("You cannot change your own account here. Use My account, or ask another administrator.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        private bool RoleChosen(ComboBox roles)
        {
            if (roles.SelectedItem != null) return true;
            MessageBox.Show("Please choose a role.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool Sure(string question)
        {
            return MessageBox.Show(question, Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK;
        }

        private void ShowPassword(string name, string password)
        {
            MessageBox.Show("Temporary password for " + name + ":\n\n" + password + "\n\nGive it to them in person. They choose their own password when they first sign in. It cannot be shown again.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
