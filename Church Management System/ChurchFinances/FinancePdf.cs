using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using ChurchManagementSystem.Core;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace Church_Management_System.ChurchFinances
{
    /// <summary>Statements, receipts and vouchers as PDF.</summary>
    internal static class FinancePdf
    {
        private static readonly BaseColor Navy = new BaseColor(0x14, 0x23, 0x3B), Muted = new BaseColor(0x56, 0x62, 0x75), Line = new BaseColor(0xDD, 0xE2, 0xE9), Shade = new BaseColor(0xF3, 0xF5, 0xF8), Red = new BaseColor(0xB3, 0x26, 0x1E);

        /// <summary>The fonts are put in the file, so names with any letters look the same everywhere.</summary>
        private static Font Letters(float size, bool bold = false, BaseColor color = null)
        {
            string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), bold ? "segoeuib.ttf" : "segoeui.ttf");
            BaseFont font = File.Exists(file) ? BaseFont.CreateFont(file, BaseFont.IDENTITY_H, BaseFont.EMBEDDED) : BaseFont.CreateFont(bold ? BaseFont.HELVETICA_BOLD : BaseFont.HELVETICA, BaseFont.CP1252, false);
            return new Font(font, size, Font.NORMAL, color ?? BaseColor.BLACK);
        }

        public static byte[] Report(FinanceReport report, string church)
        {
            int columns = report.Columns.Length;
            float size = columns > 10 ? 7 : columns > 6 ? 8 : 9.5F;
            return Create(columns > 6 ? PageSize.A4.Rotate() : PageSize.A4, 36, document =>
            {
                document.Add(new Paragraph(church, Letters(15, true, Navy)));
                document.Add(new Paragraph(report.Title, Letters(12, true)));
                document.Add(new Paragraph(report.Subtitle, Letters(9.5F, false, Muted)) { SpacingAfter = 10 });
                var table = new PdfPTable(columns) { WidthPercentage = 100, HeaderRows = 1 };
                table.SetWidths(Enumerable.Range(0, columns).Select(c => Width(report, c)).ToArray());
                for (int c = 0; c < columns; c++) table.AddCell(Cell(report.Columns[c], Letters(size, true, BaseColor.WHITE), report.IsNumber(c), Navy));
                foreach (var row in report.Rows)
                {
                    bool strong = row.Key != FinanceLine.Normal;
                    BaseColor back = row.Key == FinanceLine.Heading ? Shade : null;
                    for (int c = 0; c < columns; c++)
                    {
                        object value = c < row.Value.Length ? row.Value[c] : null;
                        PdfPCell cell = Cell(FinanceReport.Show(value), Letters(size, strong), value is decimal || value is int, back);
                        // A total can use the empty cells after its name.
                        while (strong && c == 0 && cell.Colspan < columns && (cell.Colspan >= row.Value.Length || row.Value[cell.Colspan] == null)) cell.Colspan++;
                        c += cell.Colspan - 1;
                        if (row.Key == FinanceLine.Total) cell.BorderColorTop = Navy;
                        table.AddCell(cell);
                    }
                }

                document.Add(table);
            }, "Made on " + DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
        }

        private static float Width(FinanceReport report, int column)
        {
            int longest = report.Rows.Where(r => r.Key == FinanceLine.Normal && column < r.Value.Length).Select(r => FinanceReport.Show(r.Value[column]).Length).DefaultIfEmpty(0).Max();
            return Math.Min(34, Math.Max(longest, report.Columns[column].Length) + 3);
        }

        private static PdfPCell Cell(string text, Font font, bool right, BaseColor back)
        {
            return new PdfPCell(new Phrase(text, font))
            {
                HorizontalAlignment = right ? Element.ALIGN_RIGHT : Element.ALIGN_LEFT, VerticalAlignment = Element.ALIGN_MIDDLE, BackgroundColor = back, Border = Rectangle.BOTTOM_BORDER | Rectangle.TOP_BORDER,
                UseVariableBorders = true, BorderColorTop = Line, BorderColorBottom = Line, BorderWidth = 0.5F, PaddingTop = 4, PaddingBottom = 5, PaddingLeft = 4, PaddingRight = 4
            };
        }

        public static string ReceiptName(DataRow r)
        {
            return (string)r["Kind"] == "Income" ? "Receipt" : (string)r["Kind"] == "Expense" ? "Payment voucher" : "Transfer voucher";
        }

        /// <summary>A receipt for income, or a voucher for an expense or transfer.</summary>
        public static byte[] Receipt(DataRow r, FinanceSettings settings)
        {
            string kind = (string)r["Kind"], status = (string)r["Status"];
            var amount = (decimal)r["Amount"];
            return Create(PageSize.A5.Rotate(), 32, document =>
            {
                var head = new PdfPTable(2) { WidthPercentage = 100 };
                head.SetWidths(new[] { 3F, 2F });
                var church = new PdfPCell { Border = Rectangle.NO_BORDER };
                church.AddElement(new Paragraph(settings.ChurchName, Letters(15, true, Navy)));
                if (settings.ChurchDetails != null) church.AddElement(new Paragraph(settings.ChurchDetails, Letters(8.5F, false, Muted)));
                head.AddCell(church);
                var number = new PdfPCell { Border = Rectangle.NO_BORDER };
                number.AddElement(new Paragraph(ReceiptName(r), Letters(13, true)) { Alignment = Element.ALIGN_RIGHT });
                number.AddElement(new Paragraph(r["Number"] + "\n" + FinanceReport.Show(r["Date"]), Letters(10)) { Alignment = Element.ALIGN_RIGHT });
                if (status != "Posted") number.AddElement(new Paragraph(status == "Pending" ? "NOT APPROVED YET" : status.ToUpperInvariant(), Letters(12, true, Red)) { Alignment = Element.ALIGN_RIGHT });
                head.AddCell(number);
                head.SpacingAfter = 10;
                document.Add(head);

                var facts = new PdfPTable(2) { WidthPercentage = 100 };
                facts.SetWidths(new[] { 1F, 3.2F });
                void Fact(string name, object value, bool strong = false)
                {
                    string text = value as string ?? "";
                    if (text == "") return;
                    facts.AddCell(Cell(name, Letters(9, false, Muted), false, null));
                    facts.AddCell(Cell(text, Letters(strong ? 13 : 10, strong), false, null));
                }

                Fact(kind == "Income" ? "Received from" : "Paid to", r["Party"]);
                Fact("Amount", "E " + FinanceReport.Show(amount), true);
                Fact("In words", AmountInWords.Of(amount));
                Fact("For", r["Description"] + (r.IsNull("Category") ? "" : " (" + r["Category"] + ")"));
                Fact("Payment method", (string)r["Method"] == "Not recorded" ? null : r["Method"]);
                Fact("Reference", r["Reference"]);
                // Which account the church uses is not the giver's concern.
                if (kind != "Income") Fact("Account", r["Account"]);
                if (kind == "Expense") Fact("Approved by", r["DecidedBy"]);
                document.Add(facts);

                var signs = new PdfPTable(2) { WidthPercentage = 100, SpacingBefore = 34 };
                foreach (string who in new[] { kind == "Income" ? "Received by" : "Paid by", kind == "Income" ? "Stamp" : "Received by" })
                {
                    signs.AddCell(new PdfPCell(new Phrase("______________________________\n" + who, Letters(9, false, Muted))) { Border = Rectangle.NO_BORDER });
                }

                document.Add(signs);
            }, r["Number"] + ", entered by " + r["CreatedBy"]);
        }

        private static byte[] Create(Rectangle page, float margin, Action<Document> fill, string foot)
        {
            using (var stream = new MemoryStream())
            {
                var document = new Document(page, margin, margin, margin, margin + 12);
                PdfWriter.GetInstance(document, stream).PageEvent = new Foot(foot);
                document.Open();
                fill(document);
                document.Close();
                return stream.ToArray();
            }
        }

        private sealed class Foot : PdfPageEventHelper
        {
            private readonly string text;

            public Foot(string text)
            {
                this.text = text;
            }

            public override void OnEndPage(PdfWriter writer, Document document)
            {
                Font font = Letters(8, false, Muted);
                float y = document.BottomMargin - 14;
                ColumnText.ShowTextAligned(writer.DirectContent, Element.ALIGN_LEFT, new Phrase(text, font), document.LeftMargin, y, 0);
                ColumnText.ShowTextAligned(writer.DirectContent, Element.ALIGN_RIGHT, new Phrase("Page " + writer.PageNumber, font), document.PageSize.Width - document.RightMargin, y, 0);
            }
        }
    }
}
