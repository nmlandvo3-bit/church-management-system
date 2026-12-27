using System;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security;
using System.Text;

namespace ChurchManagementSystem.Core
{
    /// <summary>Writes a report as an Excel workbook. Amounts are real numbers, so they can be added up in Excel.</summary>
    public static class XlsxWriter
    {
        private const string Head = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>";
        private const string Main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private const string Rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        private const string Package = "http://schemas.openxmlformats.org/package/2006/";

        // Positions in cellXfs below.
        private const int Plain = 0, Bold = 1, Title = 2, Amount = 3, BoldAmount = 4, Date = 5, Header = 6;

        public static void Write(FinanceReport report, string church, string path)
        {
            using (var file = new FileStream(path, FileMode.Create))
            using (var zip = new ZipArchive(file, ZipArchiveMode.Create))
            {
                Part(zip, "[Content_Types].xml", "<Types xmlns=\"" + Package + "content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/>" +
                    "<Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/><Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                    "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/></Types>");
                Part(zip, "_rels/.rels", "<Relationships xmlns=\"" + Package + "relationships\"><Relationship Id=\"rId1\" Type=\"" + Rel + "/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
                Part(zip, "xl/workbook.xml", "<workbook xmlns=\"" + Main + "\" xmlns:r=\"" + Rel + "\"><sheets><sheet name=\"Report\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
                Part(zip, "xl/_rels/workbook.xml.rels", "<Relationships xmlns=\"" + Package + "relationships\"><Relationship Id=\"rId1\" Type=\"" + Rel + "/worksheet\" Target=\"worksheets/sheet1.xml\"/><Relationship Id=\"rId2\" Type=\"" + Rel + "/styles\" Target=\"styles.xml\"/></Relationships>");
                Part(zip, "xl/styles.xml", "<styleSheet xmlns=\"" + Main + "\"><numFmts count=\"2\"><numFmt numFmtId=\"164\" formatCode=\"#,##0.00\"/><numFmt numFmtId=\"165\" formatCode=\"yyyy\\-mm\\-dd\"/></numFmts>" +
                    "<fonts count=\"4\"><font><sz val=\"11\"/><name val=\"Segoe UI\"/></font><font><b/><sz val=\"11\"/><name val=\"Segoe UI\"/></font><font><b/><sz val=\"15\"/><name val=\"Segoe UI\"/></font><font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Segoe UI\"/></font></fonts>" +
                    "<fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill><fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF14233B\"/></patternFill></fill></fills>" +
                    "<borders count=\"1\"><border/></borders><cellStyleXfs count=\"1\"><xf/></cellStyleXfs><cellXfs count=\"7\">" + Style(0, 0) + Style(0, 1) + Style(0, 2) + Style(164, 0) + Style(164, 1) + Style(165, 0) + Style(0, 3, 2) + "</cellXfs></styleSheet>");
                Part(zip, "xl/worksheets/sheet1.xml", Sheet(report, church));
            }
        }

        private static string Style(int format, int font, int fill = 0) => "<xf numFmtId=\"" + format + "\" fontId=\"" + font + "\" fillId=\"" + fill + "\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\"/>";

        private static string Sheet(FinanceReport report, string church)
        {
            const int top = 5;
            var x = new StringBuilder("<worksheet xmlns=\"" + Main + "\"><sheetViews><sheetView workbookViewId=\"0\"><pane ySplit=\"" + top + "\" topLeftCell=\"A" + (top + 1) + "\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews><cols>");
            for (int c = 0; c < report.Columns.Length; c++)
            {
                int longest = report.Rows.Where(r => c < r.Value.Length && (c > 0 || r.Value.Length > 1)).Select(r => FinanceReport.Show(r.Value[c]).Length).DefaultIfEmpty(0).Max();
                x.Append("<col min=\"" + (c + 1) + "\" max=\"" + (c + 1) + "\" width=\"" + Math.Min(60, Math.Max(longest, report.Columns[c].Length) + 4) + "\" customWidth=\"1\"/>");
            }

            x.Append("</cols><sheetData>");
            Row(x, 1, Title, church);
            Row(x, 2, Bold, report.Title);
            Row(x, 3, Plain, report.Subtitle);
            Row(x, top, Header, report.Columns);
            for (int i = 0; i < report.Rows.Count; i++) Row(x, top + 1 + i, report.Rows[i].Key == FinanceLine.Normal ? Plain : Bold, report.Rows[i].Value);
            return x.Append("</sheetData><pageSetup orientation=\"" + (report.Columns.Length > 6 ? "landscape" : "portrait") + "\"/></worksheet>").ToString();
        }

        private static void Row(StringBuilder x, int number, int style, params object[] cells)
        {
            x.Append("<row r=\"" + number + "\">");
            for (int c = 0; c < cells.Length; c++)
            {
                string at = "<c r=\"" + (char)('A' + c) + number + "\" s=\"";
                switch (cells[c])
                {
                    case null: break;
                    case decimal amount: x.Append(at + (style == Bold ? BoldAmount : Amount) + "\"><v>" + amount.ToString(CultureInfo.InvariantCulture) + "</v></c>"); break;
                    case int count: x.Append(at + style + "\"><v>" + count.ToString(CultureInfo.InvariantCulture) + "</v></c>"); break;
                    case DateTime date: x.Append(at + Date + "\"><v>" + date.ToOADate().ToString(CultureInfo.InvariantCulture) + "</v></c>"); break;
                    default: x.Append(at + style + "\" t=\"inlineStr\"><is><t xml:space=\"preserve\">" + Safe(FinanceReport.Show(cells[c])) + "</t></is></c>"); break;
                }
            }

            x.Append("</row>");
        }

        /// <summary>Text is stored as text, never as a formula. Characters that XML does not allow are left out.</summary>
        private static string Safe(string text) => SecurityElement.Escape(new string(text.Where(System.Xml.XmlConvert.IsXmlChar).ToArray()));

        private static void Part(ZipArchive zip, string name, string xml)
        {
            using (var writer = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false))) writer.Write(Head + xml);
        }
    }
}
