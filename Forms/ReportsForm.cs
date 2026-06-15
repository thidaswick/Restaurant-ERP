using System.Windows.Forms.DataVisualization.Charting;
using RestaurantERP.Helpers;
using RestaurantERP.Models;
using RestaurantERP.Services;

namespace RestaurantERP.Forms;

public class ReportsForm : Form
{
    private readonly DataGridView _gridMonthly = new();
    private readonly Chart _barChart = CreateChart(SeriesChartType.Column);
    private readonly Chart _pieStatusChart = CreateChart(SeriesChartType.Pie);
    private readonly Chart _pieCategoryChart = CreateChart(SeriesChartType.Pie);
    private readonly TabControl _tabs = new();
    private List<MonthlySummary> _monthlySummaries = new();

    public ReportsForm()
    {
        Text = "Reports";
        Size = new Size(1050, 720);
        MinimumSize = new Size(980, 680);
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Reports", "Monthly summary, charts, and Excel export"));

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 92, 16, 16) };

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(0, 0, 0, 10)
        };

        var btnExport = UiHelper.CreateActionButton("Export Excel Report", UiHelper.Primary, 170);
        btnExport.Click += (_, _) => ExportExcel();
        var btnRefresh = UiHelper.CreateActionButton("Refresh", Color.SteelBlue, 100);
        btnRefresh.Click += (_, _) => LoadReports();
        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray);
        btnClose.Click += (_, _) => Close();

        toolbar.Controls.AddRange(new Control[] { btnExport, btnRefresh, btnClose });

        _tabs.Dock = DockStyle.Fill;
        _tabs.Font = new Font("Segoe UI", 10F);
        _tabs.TabPages.Add(BuildOverviewTab());
        _tabs.TabPages.Add(BuildMonthlyTab());
        _tabs.TabPages.Add(BuildChartsTab());

        panel.Controls.Add(_tabs);
        panel.Controls.Add(toolbar);
        Controls.Add(panel);

        LoadReports();
    }

    private TabPage BuildOverviewTab()
    {
        return new TabPage("Overview") { BackColor = UiHelper.Card, Padding = new Padding(16) };
    }

    private TabPage BuildMonthlyTab()
    {
        var page = new TabPage("Monthly Summary") { BackColor = UiHelper.Card, Padding = new Padding(12) };

        _gridMonthly.Dock = DockStyle.Fill;
        UiHelper.StyleDataGridView(_gridMonthly);
        _gridMonthly.DataBindingComplete += (_, _) => FormatMonthlyGridColumns();

        page.Controls.Add(_gridMonthly);
        return page;
    }

    private TabPage BuildChartsTab()
    {
        var page = new TabPage("Charts") { BackColor = UiHelper.Card, Padding = new Padding(12) };

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 280
        };

        var topSplit = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterDistance = 480
        };

        topSplit.Panel1.Controls.Add(WrapChart("Monthly Revenue (Bar Chart)", _barChart));
        topSplit.Panel2.Controls.Add(WrapChart("Orders by Status (Pie Chart)", _pieStatusChart));
        split.Panel1.Controls.Add(topSplit);
        split.Panel2.Controls.Add(WrapChart("Revenue by Category (Pie Chart)", _pieCategoryChart));

        page.Controls.Add(split);
        return page;
    }

    private static Panel WrapChart(string title, Chart chart)
    {
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
        panel.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 28,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark
        });
        chart.Dock = DockStyle.Fill;
        panel.Controls.Add(chart);
        return panel;
    }

    private static Chart CreateChart(SeriesChartType chartType)
    {
        var chart = new Chart { BackColor = Color.White };
        var area = new ChartArea("Main")
        {
            BackColor = Color.White
        };
        chart.ChartAreas.Add(area);
        chart.Series.Add(new Series("Data")
        {
            ChartType = chartType,
            IsValueShownAsLabel = true,
            Font = new Font("Segoe UI", 8F)
        });
        chart.Legends.Add(new Legend { Docking = Docking.Bottom, Font = new Font("Segoe UI", 8F) });
        return chart;
    }

    private void LoadReports()
    {
        try
        {
            var reports = AppServices.ReportService;
            _monthlySummaries = reports.GetMonthlySummaries(6);
            var statusData = reports.GetOrderStatusBreakdown();
            var categoryData = reports.GetCategoryRevenueBreakdown();

            LoadOverviewCards(reports);
            LoadMonthlyGrid(_monthlySummaries);
            LoadBarChart(_monthlySummaries);
            LoadPieChart(_pieStatusChart, statusData.ToDictionary(k => k.Key, v => (decimal)v.Value));
            LoadPieChart(_pieCategoryChart, categoryData);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading reports: {ex.Message}", "Reports",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadOverviewCards(ReportService reports)
    {
        if (_tabs.TabPages.Count == 0)
        {
            return;
        }

        var overview = _tabs.TabPages[0];
        overview.Controls.Clear();

        var cards = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            AutoScroll = true,
            Padding = new Padding(8)
        };

        cards.Controls.Add(CreateKpiCard("Orders Today", reports.GetTotalOrdersToday().ToString()));
        cards.Controls.Add(CreateKpiCard("Revenue Today", $"${reports.GetTotalRevenueToday():N2}"));
        cards.Controls.Add(CreateKpiCard("Total Orders", reports.GetTotalOrderCount().ToString()));
        cards.Controls.Add(CreateKpiCard("Total Revenue", $"${reports.GetTotalRevenue():N2}"));
        cards.Controls.Add(CreateKpiCard("Menu Items", reports.GetMenuItemCount().ToString()));
        cards.Controls.Add(CreateKpiCard("Low Stock", reports.GetLowStockItems().Count.ToString()));

        overview.Controls.Add(cards);
    }

    private static Panel CreateKpiCard(string title, string value)
    {
        var card = new Panel
        {
            Size = new Size(220, 90),
            Margin = new Padding(0, 0, 14, 14),
            BackColor = UiHelper.InputBg,
            Padding = new Padding(14)
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };
        card.Controls.Add(new Label
        {
            Text = title,
            AutoSize = true,
            Font = new Font("Segoe UI", 9F),
            ForeColor = UiHelper.TextMuted,
            Location = new Point(12, 10)
        });
        card.Controls.Add(new Label
        {
            Text = value,
            AutoSize = true,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = UiHelper.Primary,
            Location = new Point(12, 34)
        });
        return card;
    }

    private void FormatMonthlyGridColumns()
    {
        if (_gridMonthly.Columns["Label"] != null)
        {
            _gridMonthly.Columns["Label"].HeaderText = "Month";
        }

        if (_gridMonthly.Columns["OrderCount"] != null)
        {
            _gridMonthly.Columns["OrderCount"].HeaderText = "Orders";
        }

        if (_gridMonthly.Columns["Revenue"] != null)
        {
            _gridMonthly.Columns["Revenue"].HeaderText = "Revenue";
            _gridMonthly.Columns["Revenue"].DefaultCellStyle.Format = "C2";
        }

        if (_gridMonthly.Columns["AverageOrderValue"] != null)
        {
            _gridMonthly.Columns["AverageOrderValue"].HeaderText = "Avg Order";
            _gridMonthly.Columns["AverageOrderValue"].DefaultCellStyle.Format = "C2";
        }
    }

    private void LoadMonthlyGrid(List<MonthlySummary> summaries)
    {
        _gridMonthly.DataSource = summaries.Select(s => new
        {
            s.Label,
            s.OrderCount,
            s.Revenue,
            s.AverageOrderValue
        }).ToList();
        _gridMonthly.ClearSelection();
    }

    private void LoadBarChart(List<MonthlySummary> summaries)
    {
        _barChart.Series["Data"].Points.Clear();
        foreach (var item in summaries)
        {
            var point = _barChart.Series["Data"].Points.Add((double)item.Revenue);
            point.AxisLabel = item.Label;
            point.Label = item.Revenue.ToString("N0");
            point.Color = UiHelper.Primary;
        }

        _barChart.ChartAreas[0].AxisX.Title = "Month";
        _barChart.ChartAreas[0].AxisY.Title = "Revenue";
    }

    private void LoadPieChart(Chart chart, Dictionary<string, decimal> data)
    {
        chart.Series["Data"].Points.Clear();
        if (data.Count == 0)
        {
            chart.Titles.Clear();
            chart.Titles.Add("No data available");
            return;
        }

        chart.Titles.Clear();
        var palette = new[]
        {
            UiHelper.Primary,
            Color.FromArgb(59, 130, 246),
            Color.FromArgb(16, 185, 129),
            Color.FromArgb(245, 158, 11),
            Color.FromArgb(139, 92, 246),
            Color.FromArgb(239, 68, 68)
        };

        var i = 0;
        foreach (var pair in data.OrderByDescending(p => p.Value))
        {
            var point = chart.Series["Data"].Points.Add((double)pair.Value);
            point.LegendText = pair.Key;
            point.Label = $"{pair.Key}\n{pair.Value:N0}";
            point.Color = palette[i % palette.Length];
            i++;
        }
    }

    private void ExportExcel()
    {
        try
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Export Monthly Excel Report",
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = $"RestaurantERP_MonthlyReport_{DateTime.Now:yyyyMM}.xlsx",
                DefaultExt = "xlsx",
                AddExtension = true
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            var reports = AppServices.ReportService;
            AppServices.ExcelReportService.ExportMonthlyWorkbook(
                dialog.FileName,
                _monthlySummaries,
                reports.GetOrderStatusBreakdown(),
                reports.GetCategoryRevenueBreakdown(),
                reports);

            MessageBox.Show(
                "Excel report exported successfully.\nIncludes monthly summary, bar chart, and pie charts.",
                "Reports",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Excel export failed: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
