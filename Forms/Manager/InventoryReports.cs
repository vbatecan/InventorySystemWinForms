#nullable disable

using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

using InventorySystem.Models;
using InventorySystem.Services;

namespace InventorySystem.Forms.Manager
{
    public partial class InventoryReports : UserControl
    {
        private readonly InventoryService inventoryService = new InventoryService();
        private readonly ReportExportService exportService = new ReportExportService();
        private InventoryReport report;

        public InventoryReports()
        {
            InitializeComponent();
            dtpDateTo.Value = DateTime.Today;
            dtpDateFrom.Value = DateTime.Today.AddDays(-29);
            lblLowStockTitle.Text = $"Below {InventoryRow.LowStockLevel} Units";
        }

        public void LoadCategories()
        {
            if (cmbCategory.DataSource != null) {
                return;
            }
            ManagerLookups.Bind(cmbCategory, ManagerLookups.Categories(true));
            cmbCategory.SelectedValue = 0;
        }

        private string GenerateReport()
        {
            DateTime from = dtpDateFrom.Value.Date;
            DateTime to = dtpDateTo.Value.Date;
            if (from > to) {
                return "The start date must be on or before the end date.";
            }
            if (cmbReportType.SelectedIndex < 0) {
                return "Select a report type and category.";
            }
            if (cmbCategory.SelectedValue == null) {
                return "Select a report type and category.";
            }

            int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);

            string reportType = cmbReportType.Text;
            List<InventoryRow> rows = inventoryService.GetInventory(from, to.AddDays(1), categoryId, reportType == "Stock Movement");
            if (reportType == "Low Stock Report") {
                List<InventoryRow> filteredRows = new List<InventoryRow>();
                for (int i = 0; i < rows.Count; i++) {
                    if (rows[i].IsLowStock) {
                        filteredRows.Add(rows[i]);
                    }
                }
                rows = filteredRows;
            }
            else if (reportType == "Out of Stock Report") {
                List<InventoryRow> filteredRows = new List<InventoryRow>();
                for (int i = 0; i < rows.Count; i++) {
                    if (rows[i].CurrentStock <= 0) {
                        filteredRows.Add(rows[i]);
                    }
                }
                rows = filteredRows;
            }

            InventoryReport generated = new InventoryReport();
            generated.Name = reportType;
            generated.Category = cmbCategory.Text;
            generated.From = from;
            generated.To = to;
            generated.Rows = rows;
            ShowReport(generated);
            report = generated;
            btnExportExcel.Enabled = true;
            btnExportPDF.Enabled = true;
            return null;
        }

        private void ShowReport(InventoryReport generated)
        {
            lblTotalProductsCount.Text = generated.Rows.Count.ToString();
            lblStockInCount.Text = generated.TotalIn.ToString("0.###");
            lblStockOutCount.Text = generated.TotalOut.ToString("0.###");
            lblLowStockCount.Text = generated.LowStockCount.ToString();
            dgvReportDetails.Rows.Clear();
            chartStockDistribution.Series[0].Points.Clear();
            foreach (InventoryRow row in generated.Rows) {
                dgvReportDetails.Rows.Add(row.Sku, row.ProductName, row.Category, row.OpeningStock,
                    row.StockIn, row.StockOut, row.CurrentStock, row.Status);
            }
            foreach (KeyValuePair<string, int> status in generated.GetStatusCounts()) {
                int point = chartStockDistribution.Series[0].Points.AddXY(status.Key, status.Value);
                chartStockDistribution.Series[0].Points[point].LegendText = $"{status.Key} ({status.Value})";
            }
            lblReportDetailsTitle.Text = "Report Details";
            if (generated.Rows.Count == 0) {
                lblReportDetailsTitle.Text = "Report Details (no results)";
            }
        }

        private void reportFilter_Changed(object sender, EventArgs e)
        {
            report = null;
            btnExportExcel.Enabled = false;
            btnExportPDF.Enabled = false;
            lblTotalProductsCount.Text = "0";
            lblStockInCount.Text = "0";
            lblStockOutCount.Text = "0";
            lblLowStockCount.Text = "0";
            lblReportDetailsTitle.Text = "Report Details";
            dgvReportDetails.Rows.Clear();
            chartStockDistribution.Series[0].Points.Clear();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try {
                string error = GenerateReport();
                if (error != null) {
                    MessageBox.Show(this, error, "Inventory Reports", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex) {
                MessageBox.Show(this, "Could not generate the report. " + ex.Message);
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e) { ExportReport(false); }
        private void btnExportPdf_Click(object sender, EventArgs e) { ExportReport(true); }

        private void ExportReport(bool pdf)
        {
            if (report == null) {
                return;
            }
            using SaveFileDialog dialog = new SaveFileDialog();
            dialog.FileName = $"Inventory Report {report.To:yyyy-MM-dd}";
            dialog.Filter = "Excel workbook (*.xlsx)|*.xlsx";
            dialog.DefaultExt = "xlsx";
            if (pdf) {
                dialog.Filter = "PDF document (*.pdf)|*.pdf";
                dialog.DefaultExt = "pdf";
            }
            if (dialog.ShowDialog(this) != DialogResult.OK) {
                return;
            }

            try {
                if (pdf) {
                    exportService.SavePdf(report, dialog.FileName);
                }
                else {
                    exportService.SaveExcel(report, dialog.FileName);
                }
                MessageBox.Show(this, "Report exported.");
            }
            catch (Exception ex) {
                MessageBox.Show(this, "Could not export the report. " + ex.Message);
            }
        }
    }
}
