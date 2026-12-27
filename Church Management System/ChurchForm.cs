using System;
using System.Windows.Forms;
using Church_Management_System.Security;

namespace Church_Management_System
{
    /// <summary>Base of every screen. A screen does not open unless the signed-in person's role allows it.</summary>
    public class ChurchForm : Form
    {
        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && !Screens.Allowed(GetType()))
            {
                Opacity = 0;
                MessageBox.Show("Your role does not give you access to this screen.", "Access", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(Close));
                return;
            }

            base.OnLoad(e);
        }
    }
}
