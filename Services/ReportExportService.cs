using ClosedXML.Excel;
using InventorySystem.Models;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

namespace InventorySystem.Services {
    public class ReportExportService {
        private readonly string[] headers = {
            "SKU", "Product Name", "Category", "Opening Stock", "Stock In", "Stock Out", "Closing Stock", "Stock Status"
        };

        public void SaveExcel(InventoryReport report, string path)
        {
            using XLWorkbook workbook = new XLWorkbook();
            IXLWorksheet sheet = workbook.Worksheets.Add("Inventory Report");
            sheet.Cell(1, 1).Value = report.Name;
            sheet.Cell(1, 1).Style.Font.Bold = true;
            sheet.Cell(2, 1).Value = "Category";
            sheet.Cell(2, 2).Value = report.Category;
            sheet.Cell(3, 1).Value = "From";
            sheet.Cell(3, 2).Value = report.From;
            sheet.Cell(3, 2).Style.DateFormat.Format = "yyyy-mm-dd";
            sheet.Cell(3, 3).Value = "To";
            sheet.Cell(3, 4).Value = report.To;
            sheet.Cell(3, 4).Style.DateFormat.Format = "yyyy-mm-dd";
            sheet.Cell(4, 1).Value = "Products";
            sheet.Cell(4, 2).Value = report.Rows.Count;
            sheet.Cell(5, 1).Value = "Stock In";
            sheet.Cell(5, 2).Value = report.TotalIn;
            sheet.Cell(6, 1).Value = "Stock Out";
            sheet.Cell(6, 2).Value = report.TotalOut;
            sheet.Cell(7, 1).Value = $"Below {InventoryRow.LowStockLevel} Units";
            sheet.Cell(7, 2).Value = report.LowStockCount;
            sheet.Cell(4, 5).Value = "Products by Stock Status";
            sheet.Cell(4, 5).Style.Font.Bold = true;
            int statusIndex = 5;
            foreach (KeyValuePair<string, int> status in report.GetStatusCounts()) {
                sheet.Cell(statusIndex, 5).Value = status.Key;
                sheet.Cell(statusIndex, 6).Value = status.Value;
                statusIndex++;
            }

            int rowIndex = 9;
            for (int index = 0; index < headers.Length; index++) {
                sheet.Cell(rowIndex, index + 1).Value = headers[index];
            }
            sheet.Range(rowIndex, 1, rowIndex, headers.Length).Style.Font.Bold = true;
            sheet.SheetView.FreezeRows(rowIndex);

            foreach (InventoryRow product in report.Rows) {
                rowIndex++;
                sheet.Cell(rowIndex, 1).Value = product.Sku;
                sheet.Cell(rowIndex, 2).Value = product.ProductName;
                sheet.Cell(rowIndex, 3).Value = product.Category;
                sheet.Cell(rowIndex, 4).Value = product.OpeningStock;
                sheet.Cell(rowIndex, 5).Value = product.StockIn;
                sheet.Cell(rowIndex, 6).Value = product.StockOut;
                sheet.Cell(rowIndex, 7).Value = product.CurrentStock;
                sheet.Cell(rowIndex, 8).Value = product.Status;
            }
            if (report.Rows.Count == 0) {
                sheet.Cell(10, 1).Value = "No results.";
            }
            sheet.Columns(1, headers.Length).AdjustToContents(12, 50);
            workbook.SaveAs(path);
        }

        public void SavePdf(InventoryReport report, string path)
        {
            Document document = new Document();
            document.Styles["Normal"]!.Font.Name = "Arial";
            document.Styles["Normal"]!.Font.Size = 9;
            Section section = document.AddSection();
            section.PageSetup.PageFormat = PageFormat.A4;
            section.PageSetup.Orientation = MigraDoc.DocumentObjectModel.Orientation.Landscape;
            section.PageSetup.LeftMargin = Unit.FromCentimeter(1.5);
            section.PageSetup.RightMargin = Unit.FromCentimeter(1.5);

            Paragraph title = section.AddParagraph(report.Name);
            title.Format.Font.Bold = true;
            title.Format.Font.Size = 16;
            section.AddParagraph($"{report.Category} | {report.From:yyyy-MM-dd} to {report.To:yyyy-MM-dd}");
            Paragraph totals = section.AddParagraph(
                $"Products: {report.Rows.Count}    Stock In: {report.TotalIn:0.###}    Stock Out: {report.TotalOut:0.###}    Below {InventoryRow.LowStockLevel} Units: {report.LowStockCount}");
            Dictionary<string, int> counts = report.GetStatusCounts();
            if (counts.Count > 0) {
                totals = section.AddParagraph("Products by Stock Status:");
                foreach (KeyValuePair<string, int> status in counts) {
                    totals.AddFormattedText($"    {status.Key}: {status.Value}");
                }
            }
            totals.Format.SpaceAfter = Unit.FromPoint(10);

            Table table = section.AddTable();
            table.Rows.LeftIndent = Unit.FromCentimeter(0);
            table.Borders.Width = Unit.FromPoint(0.5);
            double[] widths = { 3.2, 6, 4, 2.7, 2.2, 2.2, 2.7, 3.3 };
            foreach (double width in widths) {
                table.AddColumn(Unit.FromCentimeter(width));
            }
            Row header = table.AddRow();
            header.HeadingFormat = true;
            header.Format.Font.Bold = true;
            header.Shading.Color = Colors.LightGray;
            for (int index = 0; index < headers.Length; index++) {
                header[index].AddParagraph(headers[index]);
            }

            foreach (InventoryRow product in report.Rows) {
                Row row = table.AddRow();
                row[0].AddParagraph(product.Sku);
                row[1].AddParagraph(product.ProductName);
                row[2].AddParagraph(product.Category);
                row[3].AddParagraph(product.OpeningStock.ToString("0.###"));
                row[4].AddParagraph(product.StockIn.ToString("0.###"));
                row[5].AddParagraph(product.StockOut.ToString("0.###"));
                row[6].AddParagraph(product.CurrentStock.ToString("0.###"));
                row[7].AddParagraph(product.Status);
            }
            if (report.Rows.Count == 0) {
                section.AddParagraph("No results.");
            }

            PdfDocumentRenderer renderer = new PdfDocumentRenderer();
            renderer.Document = document;
            renderer.RenderDocument();
            using var pdf = renderer.PdfDocument;
            pdf.Save(path);
        }
    }
}
