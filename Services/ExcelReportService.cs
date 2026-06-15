using OfficeOpenXml;
using OfficeOpenXml.Drawing.Chart;
using OfficeOpenXml.Style;
using RestaurantERP.Models;

namespace RestaurantERP.Services;

/// <summary>
/// Exports report data to Excel (.xlsx) workbooks with charts.
/// </summary>
public class ExcelReportService
{
    public ExcelReportService()
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public void ExportMonthlyWorkbook(
        string filePath,
        List<MonthlySummary> monthlySummaries,
        Dictionary<string, int> orderStatus,
        Dictionary<string, decimal> categoryRevenue,
        ReportService reportService)
    {
        using var package = new ExcelPackage();
        BuildOverviewSheet(package, reportService, monthlySummaries);
        BuildMonthlySheet(package, monthlySummaries);
        BuildOrderStatusSheet(package, orderStatus);
        BuildCategorySheet(package, categoryRevenue);
        package.SaveAs(new FileInfo(filePath));
    }

    private static void BuildOverviewSheet(
        ExcelPackage package,
        ReportService reportService,
        List<MonthlySummary> monthlySummaries)
    {
        var ws = package.Workbook.Worksheets.Add("Overview");
        ws.Cells["A1"].Value = "Restaurant ERP — Report Overview";
        ws.Cells["A1"].Style.Font.Bold = true;
        ws.Cells["A1"].Style.Font.Size = 14;

        ws.Cells["A3"].Value = "Generated On";
        ws.Cells["B3"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        ws.Cells["A5"].Value = "Total Orders (All Time)";
        ws.Cells["B5"].Value = reportService.GetTotalOrderCount();

        ws.Cells["A6"].Value = "Total Revenue (All Time)";
        ws.Cells["B6"].Value = reportService.GetTotalRevenue();
        ws.Cells["B6"].Style.Numberformat.Format = "$#,##0.00";

        ws.Cells["A7"].Value = "Orders Today";
        ws.Cells["B7"].Value = reportService.GetTotalOrdersToday();

        ws.Cells["A8"].Value = "Revenue Today";
        ws.Cells["B8"].Value = reportService.GetTotalRevenueToday();
        ws.Cells["B8"].Style.Numberformat.Format = "$#,##0.00";

        ws.Cells["A9"].Value = "Available Menu Items";
        ws.Cells["B9"].Value = reportService.GetAvailableMenuItemCount();

        ws.Cells["A10"].Value = "Low Stock Items";
        ws.Cells["B10"].Value = reportService.GetLowStockItems().Count;

        ws.Cells["A12"].Value = "Current Month";
        ws.Cells["B12"].Value = monthlySummaries.LastOrDefault()?.Label ?? "N/A";

        ws.Cells["A13"].Value = "Current Month Revenue";
        ws.Cells["B13"].Value = monthlySummaries.LastOrDefault()?.Revenue ?? 0;
        ws.Cells["B13"].Style.Numberformat.Format = "$#,##0.00";

        ws.Column(1).AutoFit();
        ws.Column(2).AutoFit();
    }

    private static void BuildMonthlySheet(ExcelPackage package, List<MonthlySummary> summaries)
    {
        var ws = package.Workbook.Worksheets.Add("Monthly Summary");
        ws.Cells["A1"].Value = "Month";
        ws.Cells["B1"].Value = "Total Orders";
        ws.Cells["C1"].Value = "Total Revenue";
        ws.Cells["D1"].Value = "Average Order Value";

        using (var header = ws.Cells[1, 1, 1, 4])
        {
            header.Style.Font.Bold = true;
            header.Style.Font.Color.SetColor(Color.White);
            header.Style.Fill.PatternType = ExcelFillStyle.Solid;
            header.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(234, 88, 12));
        }

        var row = 2;
        foreach (var item in summaries)
        {
            ws.Cells[row, 1].Value = item.Label;
            ws.Cells[row, 2].Value = item.OrderCount;
            ws.Cells[row, 3].Value = item.Revenue;
            ws.Cells[row, 4].Value = item.AverageOrderValue;
            row++;
        }

        ws.Cells[$"C2:C{row - 1}"].Style.Numberformat.Format = "$#,##0.00";
        ws.Cells[$"D2:D{row - 1}"].Style.Numberformat.Format = "$#,##0.00";
        ws.Cells[ws.Dimension.Address].AutoFitColumns();

        if (row <= 2)
        {
            return;
        }

        var chart = ws.Drawings.AddChart("MonthlyRevenue", eChartType.ColumnClustered);
        chart.Title.Text = "Monthly Revenue";
        chart.SetPosition(1, 0, 5, 0);
        chart.SetSize(640, 320);
        chart.Series.Add(ws.Cells[$"C2:C{row - 1}"], ws.Cells[$"A2:A{row - 1}"]);
        chart.XAxis.Title.Text = "Month";
        chart.YAxis.Title.Text = "Revenue";
    }

    private static void BuildOrderStatusSheet(ExcelPackage package, Dictionary<string, int> orderStatus)
    {
        var ws = package.Workbook.Worksheets.Add("Order Status");
        ws.Cells["A1"].Value = "Status";
        ws.Cells["B1"].Value = "Count";
        ws.Cells["A1:B1"].Style.Font.Bold = true;

        var row = 2;
        foreach (var pair in orderStatus.OrderByDescending(p => p.Value))
        {
            ws.Cells[row, 1].Value = pair.Key;
            ws.Cells[row, 2].Value = pair.Value;
            row++;
        }

        ws.Cells[ws.Dimension.Address].AutoFitColumns();

        if (row <= 2)
        {
            return;
        }

        var chart = ws.Drawings.AddChart("OrderStatusPie", eChartType.Pie);
        chart.Title.Text = "Orders by Status";
        chart.SetPosition(1, 0, 4, 0);
        chart.SetSize(480, 320);
        chart.Series.Add(ws.Cells[$"B2:B{row - 1}"], ws.Cells[$"A2:A{row - 1}"]);
    }

    private static void BuildCategorySheet(ExcelPackage package, Dictionary<string, decimal> categoryRevenue)
    {
        var ws = package.Workbook.Worksheets.Add("Category Sales");
        ws.Cells["A1"].Value = "Category";
        ws.Cells["B1"].Value = "Revenue";
        ws.Cells["A1:B1"].Style.Font.Bold = true;

        var row = 2;
        foreach (var pair in categoryRevenue.OrderByDescending(p => p.Value))
        {
            ws.Cells[row, 1].Value = pair.Key;
            ws.Cells[row, 2].Value = pair.Value;
            row++;
        }

        ws.Cells[$"B2:B{row - 1}"].Style.Numberformat.Format = "$#,##0.00";
        ws.Cells[ws.Dimension.Address].AutoFitColumns();

        if (row <= 2)
        {
            return;
        }

        var chart = ws.Drawings.AddChart("CategoryPie", eChartType.Pie);
        chart.Title.Text = "Revenue by Category";
        chart.SetPosition(1, 0, 4, 0);
        chart.SetSize(480, 320);
        chart.Series.Add(ws.Cells[$"B2:B{row - 1}"], ws.Cells[$"A2:A{row - 1}"]);
    }
}
