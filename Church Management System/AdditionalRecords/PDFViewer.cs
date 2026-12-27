using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.AdditionalRecords
{
    /// <summary>Opens a PDF file in the program that Windows uses for PDF files.</summary>
    public partial class PDFViewer : ChurchForm
    {
        public PDFViewer()
        {
            InitializeComponent();
            ScreenStyle.Apply(this);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Title = "Open a PDF", Filter = "PDF files (*.pdf)|*.pdf" })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK && Account.Try(() => Open(dialog.FileName))) Close();
            }
        }

        /// <summary>Checks the content as well as the name, so that a program with a PDF name is not started.</summary>
        private static void Open(string file)
        {
            var start = new byte[5];
            using (FileStream stream = File.OpenRead(file)) stream.Read(start, 0, start.Length);
            if (!file.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) || System.Text.Encoding.ASCII.GetString(start) != "%PDF-")
                throw new UserMessageException("This is not a PDF file.");
            try
            {
                Process.Start(file)?.Dispose();
            }
            catch (Win32Exception)
            {
                throw new UserMessageException("This computer has no program for PDF files. Please install one, or open the file in a web browser.");
            }
        }
    }
}
