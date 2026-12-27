using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Church_Management_System.Look;
using Church_Management_System.Security;
using ChurchManagementSystem.Core;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>Saves statements and receipts as files, and prints lists.</summary>
    internal static class FinanceExport
    {
        /// <summary>Asks where to save a report, writes it and opens it.</summary>
        public static void Save(IWin32Window owner, FinanceStore store, Func<FinanceReport> build)
        {
            FinanceReport report = null;
            string church = null;
            if (!Account.Try(() =>
            {
                report = build();
                church = store.Settings().ChurchName;
            })) return;
            string path = Ask(owner, report.Title + " " + Today, "PDF file|*.pdf|Excel file|*.xlsx");
            if (path != null && Account.Try(() => Write(report, church, path))) Open(path);
        }

        public static void SaveReceipt(IWin32Window owner, FinanceStore store, int id)
        {
            DataRow record = null;
            FinanceSettings settings = null;
            if (!Account.Try(() =>
            {
                record = store.Transaction(id);
                settings = store.Settings();
            })) return;
            string path = Ask(owner, FinancePdf.ReceiptName(record) + " " + record["Number"], "PDF file|*.pdf");
            if (path != null && Account.Try(() => Write(path, FinancePdf.Receipt(record, settings)))) Open(path);
        }

        public static void Write(FinanceReport report, string church, string path)
        {
            if (Path.GetExtension(path).Equals(".xlsx", StringComparison.OrdinalIgnoreCase)) Try(() => XlsxWriter.Write(report, church, path));
            else Write(path, FinancePdf.Report(report, church));
        }

        private static void Write(string path, byte[] file) => Try(() => File.WriteAllBytes(path, file));

        private static void Try(Action write)
        {
            try
            {
                write();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new UserMessageException("The file could not be saved. Close it if it is open in another program, or choose another folder.");
            }
        }

        private static string Today => DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        private static string Ask(IWin32Window owner, string name, string filter)
        {
            using (var dialog = new SaveFileDialog { FileName = name, Filter = filter, OverwritePrompt = true })
            {
                return dialog.ShowDialog(owner) == DialogResult.OK ? dialog.FileName : null;
            }
        }

        private static void Open(string path)
        {
            try
            {
                Process.Start(path);
            }
            catch (System.ComponentModel.Win32Exception)
            {
                MessageBox.Show("The file is saved:\n\n" + path + "\n\nThis computer has no program to open it.", "Finance", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        public static void Print(FinanceStore store, Func<FinanceReport> current, DataGridView grid)
        {
            Account.Try(() =>
            {
                FinanceReport report = current();
                var printer = new GridPrinter
                {
                    Title = store.Settings().ChurchName,
                    SubTitle = report.Title + "\n" + report.Subtitle + "\nPrinted: " + Today
                };
                printer.Landscape = report.Columns.Length > 6;
                printer.Print(grid);
            });
        }
    }
}
