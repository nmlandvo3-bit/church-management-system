using System;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System
{
    /// <summary>The main window: the sign-in card, and after signing in the menu and dashboard.</summary>
    public partial class Form1 : Form
    {
        private readonly IdleLock idleLock;
        private ShellView shell;

        public Form1()
        {
            InitializeComponent();
            lblTitle.Text = Church.Name;
            Text = Church.Name + " Church Management System";
            idleLock = new IdleLock();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;
            if (username == "" || password == "")
            {
                MessageBox.Show("Please type your user name and password.", "Sign in", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SignedInUser user = null;
            if (!Account.Try(() => user = new UserStore(Session.ConnectionString).SignIn(username, password))) return;
            Session.Start(user);
            textBox2.Clear();
            if (user.MustChangePassword)
            {
                using (NewPasswordForm form = new NewPasswordForm(chosen => new UserStore(Session.ConnectionString).ChangePassword(user.Username, password, chosen)))
                {
                    if (form.ShowDialog(this) != DialogResult.OK)
                    {
                        Session.End();
                        return;
                    }
                }
            }

            // Nobody else can reset an administrator who is alone, so they need a recovery code.
            if (user.Role == "System Administrator" && !user.HasRecoveryCode) Account.ShowNewRecoveryCode();

            shell = new ShellView(picLogo.Image, SignOut);
            Controls.Add(shell);
            pnlSignIn.Visible = false;
            shell.Reload();
        }

        private void SignOut()
        {
            Account.Try(() => new UserStore(Session.ConnectionString).Audit("Signed out", "User: " + Session.Username));
            Session.End();
            textBox1.Clear();
            textBox2.Clear();
            pnlSignIn.Visible = true;
            ActiveControl = textBox1;

            // The sign-out button is inside the view, so the view is removed after its click has finished.
            ShellView old = shell;
            shell = null;
            old.Visible = false;
            BeginInvoke(new Action(old.Dispose));
        }

        private void pnlSignIn_Resize(object sender, EventArgs e)
        {
            pnlCard.Location = new System.Drawing.Point((pnlSignIn.Width - pnlCard.Width) / 2, (pnlSignIn.Height - pnlCard.Height) / 2);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lkbForgetPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (RecoveryForm form = new RecoveryForm()) form.ShowDialog();
        }
    }
}
