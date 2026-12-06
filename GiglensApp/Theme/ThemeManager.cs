using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GiglensApp
{
    public enum AppTheme
    {
        Dark,
        Light
    }

    public class ThemeManager
    {
        public static AppTheme CurrentTheme { get; private set; } = AppTheme.Dark;

        public static void SetTheme(AppTheme theme)
        {
            CurrentTheme = theme;

            foreach (Form form in Application.OpenForms)
            {
                ApplyTheme(form);
            }
        }

        public static void ApplyTheme(Form form)
        {
            ApplyThemeToControl(form);
        }

        public static void ApplyDarkTheme(Form form)
        {
            CurrentTheme = AppTheme.Dark;
            ApplyTheme(form);
        }

        public static void StyleChart(Chart chart, string titleText)
        {
            bool isDark = CurrentTheme == AppTheme.Dark;

            Color chartBack = isDark ? Color.FromArgb(35, 35, 35) : Color.White;
            Color plotBack = isDark ? Color.FromArgb(28, 28, 28) : Color.FromArgb(248, 250, 252);
            Color textColor = isDark ? Color.White : Color.FromArgb(25, 25, 25);
            Color gridColor = isDark ? Color.FromArgb(55, 55, 55) : Color.FromArgb(225, 229, 235);

            chart.BackColor = chartBack;
            chart.BorderlineColor = isDark ? Color.FromArgb(55, 55, 55) : Color.FromArgb(220, 225, 232);
            chart.BorderlineDashStyle = ChartDashStyle.Solid;
            chart.BorderlineWidth = 1;
            chart.AntiAliasing = AntiAliasingStyles.All;
            chart.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

            chart.Titles.Clear();
            Title title = new Title(titleText)
            {
                Alignment = ContentAlignment.TopLeft,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = textColor,
                Docking = Docking.Top
            };
            chart.Titles.Add(title);

            foreach (ChartArea area in chart.ChartAreas)
            {
                area.BackColor = plotBack;
                area.BorderColor = Color.Transparent;
                area.AxisX.LabelStyle.ForeColor = textColor;
                area.AxisY.LabelStyle.ForeColor = textColor;
                area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5F);
                area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5F);
                area.AxisX.MajorGrid.LineColor = gridColor;
                area.AxisY.MajorGrid.LineColor = gridColor;
                area.AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
                area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
                area.AxisX.LineColor = gridColor;
                area.AxisY.LineColor = gridColor;
                area.AxisX.IntervalAutoMode = IntervalAutoMode.VariableCount;
                area.AxisX.IsLabelAutoFit = true;
                area.AxisY.IsLabelAutoFit = true;
                area.AxisY.LabelStyle.Format = "N0";
                area.Position.Auto = true;
                area.InnerPlotPosition.Auto = true;
            }

            foreach (Legend legend in chart.Legends)
            {
                legend.BackColor = Color.Transparent;
                legend.ForeColor = textColor;
                legend.Font = new Font("Segoe UI", 8.5F);
                legend.Docking = Docking.Bottom;
                legend.Alignment = StringAlignment.Center;
            }

            foreach (Series series in chart.Series)
            {
                series.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
                series.LabelForeColor = textColor;
                series.BorderWidth = 2;
                series.ToolTip = "#VALX: #VALY";

                if (series.ChartType == SeriesChartType.Bar ||
                    series.ChartType == SeriesChartType.Column)
                {
                    series["PointWidth"] = "0.55";
                    series.IsValueShownAsLabel = true;
                    series.LabelFormat = "N0";
                }
            }
        }

        private static void ApplyThemeToControl(Control control)
        {
            bool isDark = CurrentTheme == AppTheme.Dark;

            Color pageBack = isDark ? Color.FromArgb(24, 24, 24) : Color.WhiteSmoke;
            Color panelBack = isDark ? Color.FromArgb(35, 35, 35) : Color.White;
            Color inputBack = isDark ? Color.FromArgb(30, 30, 30) : Color.White;
            Color textColor = isDark ? Color.White : Color.FromArgb(25, 25, 25);
            Color accent = isDark ? Color.RoyalBlue : Color.SteelBlue;
            Color gridBack = isDark ? Color.FromArgb(35, 35, 35) : Color.White;
            Color headerBack = isDark ? Color.FromArgb(45, 45, 45) : Color.FromArgb(230, 236, 245);

            control.ForeColor = textColor;

            if (control is Form)
            {
                control.BackColor = pageBack;
            }
            else if (control is Panel)
            {
                control.BackColor = panelBack;
            }
            else if (control is Button button)
            {
                button.BackColor = accent;
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
            }
            else if (control is TextBox textBox)
            {
                textBox.BackColor = inputBack;
                textBox.ForeColor = textColor;
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is ComboBox comboBox)
            {
                comboBox.BackColor = inputBack;
                comboBox.ForeColor = textColor;
            }
            else if (control is DataGridView grid)
            {
                grid.BackgroundColor = gridBack;
                grid.DefaultCellStyle.BackColor = gridBack;
                grid.DefaultCellStyle.ForeColor = textColor;
                grid.DefaultCellStyle.SelectionBackColor = accent;
                grid.DefaultCellStyle.SelectionForeColor = Color.White;
                grid.ColumnHeadersDefaultCellStyle.BackColor = headerBack;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = textColor;
                grid.RowHeadersVisible = false;
                grid.EnableHeadersVisualStyles = false;
            }
            else if (control is Chart chart)
            {
                string title = chart.Titles.Count > 0 ? chart.Titles[0].Text : "";
                StyleChart(chart, title);

                foreach (Series series in chart.Series)
                {
                    series.LabelForeColor = textColor;
                    if (series.ChartType != SeriesChartType.Pie)
                    {
                        series.Color = accent;
                    }
                }
            }

            foreach (Control child in control.Controls)
            {
                ApplyThemeToControl(child);
            }
        }
    }
}
