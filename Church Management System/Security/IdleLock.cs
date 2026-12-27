using System;
using System.Configuration;
using System.Windows.Forms;
using ChurchManagementSystem.Core;

namespace Church_Management_System.Security
{
    /// <summary>Covers the screen when nobody has used the program for a while. Open screens and typed text stay as they are.</summary>
    internal sealed class IdleLock : IMessageFilter
    {
        private readonly Timer timer = new Timer { Interval = 5000 };
        private readonly TimeSpan limit;
        private DateTime lastUse = DateTime.UtcNow;
        private bool locked;

        public IdleLock()
        {
            int minutes;
            if (!int.TryParse(ConfigurationManager.AppSettings["IdleLockMinutes"], out minutes) || minutes < 1) minutes = 10;
            limit = TimeSpan.FromMinutes(minutes);
            timer.Tick += (sender, e) => Check(DateTime.UtcNow);
            Application.AddMessageFilter(this);
            timer.Start();
        }

        public bool PreFilterMessage(ref Message m)
        {
            bool key = m.Msg >= 0x100 && m.Msg <= 0x109;
            bool mouse = m.Msg >= 0x200 && m.Msg <= 0x20E;
            if (key || mouse) lastUse = DateTime.UtcNow;
            return false;
        }

        private void Check(DateTime now)
        {
            if (!Session.IsSignedIn || locked)
            {
                lastUse = now;
                return;
            }

            if (now - lastUse < limit) return;
            locked = true;
            try
            {
                using (LockForm form = new LockForm()) form.ShowDialog();
            }
            finally
            {
                locked = false;
                lastUse = DateTime.UtcNow;
            }
        }
    }
}
