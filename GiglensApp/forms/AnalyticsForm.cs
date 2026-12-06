using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GiglensApp
{
    public partial class AnalyticsForm : Form
    {
        private DatabaseHelper _db = new DatabaseHelper();

        public AnalyticsForm()
        {
            InitializeComponent();
            Text = "Analytics";
            ConfigureActions();
            ApplyProfessionalLayout();
            RefreshAnalytics();
        }

        private void AnalyticsForm_Load(object sender, EventArgs e)
        {

        }

        private void chartExperience_Click(object sender, EventArgs e)
        {

        }

        private void RefreshAnalytics()
        {
            try
            {
                LoadChart();
                LoadSalaryCards();
                LoadSalaryByTitleChart();
                LoadSalaryByExperienceChart();
                ThemeManager.ApplyTheme(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load analytics." + Environment.NewLine + ex.Message,
                    "Analytics", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureActions()
        {
            _btnRefreshAnalytics.Click += (s, e) => RefreshAnalytics();
            Resize += (s, e) => ApplyProfessionalLayout();
        }

        private void ApplyProfessionalLayout()
        {
            int margin = 24;
            int gap = 18;
            int cardTop = 94;
            int cardHeight = 104;
            int cardWidth = Math.Max(240, (ClientSize.Width - (margin * 2) - (gap * 2)) / 3);

            panel1.SetBounds(margin, cardTop, cardWidth, cardHeight);
            panel2.SetBounds(margin + cardWidth + gap, cardTop, cardWidth, cardHeight);
            pnlTopRole.SetBounds(margin + ((cardWidth + gap) * 2), cardTop, cardWidth, cardHeight);

            lblAvgTitle.Text = "Average Salary";
            lblHighestTitle.Text = "Highest Salary";
            label3.Text = "Top Paying Role";

            lblAverageSalary.Location = new Point(18, 48);
            lblHighestSalary.Location = new Point(18, 34);
            lblHighestJob.Location = new Point(20, 76);
            lblTopRole.Location = new Point(18, 48);

            int chartTop = 230;
            int chartGap = 16;
            int chartHeight = Math.Max(210, (ClientSize.Height - chartTop - 60) / 2);
            int chartWidth = Math.Max(310, (ClientSize.Width - (margin * 2) - chartGap) / 2);

            chartEmployment.SetBounds(margin, chartTop, chartWidth, chartHeight);
            chartExperience.SetBounds(margin + chartWidth + chartGap, chartTop, chartWidth, chartHeight);
            _chartSalaryByExperience.SetBounds(margin, chartTop + chartHeight + chartGap, chartWidth, chartHeight);
            chartSalaryByTitle.SetBounds(margin + chartWidth + chartGap, chartTop + chartHeight + chartGap, chartWidth, chartHeight);

            _btnRefreshAnalytics.Location =
                new Point(ClientSize.Width - margin - _btnRefreshAnalytics.Width, 28);
        }

        private void LoadChart()
        {
            DataTable dt = _db.GetJobsForChart();

            // =========================
            // CHART 1 - EXPERIENCE
            // =========================
            chartExperience.Series.Clear();
            chartExperience.ChartAreas.Clear();
            chartExperience.Legends.Clear();

            ChartArea area1 = new ChartArea();
            chartExperience.ChartAreas.Add(area1);

            Series series1 = new Series
            {
                ChartType = SeriesChartType.Column,
                Color = Color.RoyalBlue,
                Name = "Jobs"
            };

            foreach (DataRow row in dt.Rows)
            {
                string level = row["ExperienceLevel"].ToString();
                int count = Convert.ToInt32(row["TotalJobs"]);

                series1.Points.AddXY(level, count);
            }

            chartExperience.Series.Add(series1);
            ThemeManager.StyleChart(chartExperience, "Jobs by Experience Level");

            // =========================
            // CHART 2 - EMPLOYMENT TYPE
            // =========================

            DataTable dt2 = _db.GetEmploymentTypeSalary(); // IMPORTANT (separate query)

            chartEmployment.Series.Clear();
            chartEmployment.ChartAreas.Clear();
            chartEmployment.Legends.Clear();

            ChartArea area2 = new ChartArea();
            chartEmployment.ChartAreas.Add(area2);

            Series series2 = new Series
            {
                ChartType = SeriesChartType.Bar,
                Color = Color.RoyalBlue,
                Name = "Average Salary"
            };

            foreach (DataRow row in dt2.Rows)
            {
                string type = row["EmploymentType"].ToString();
                decimal avgSalary = Convert.ToDecimal(row["AvgSalary"]);

                series2.Points.AddXY(type, avgSalary);
            }

            chartEmployment.Series.Add(series2);
            ThemeManager.StyleChart(chartEmployment, "Average Salary by Employment Type");
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void LoadSalaryCards()
        {
            lblAverageSalary.Text =
                "$" + _db.GetAverageSalary().ToString("N0");

            lblHighestSalary.Text =
                "$" + _db.GetHighestSalary().ToString("N0");

            lblHighestJob.Text =
                _db.GetHighestSalaryJob();

            lblTopRole.Text =
                _db.GetTopPayingRole();
        }

        private void lblHighestSalary_Click(object sender, EventArgs e)
        {

        }
        private void LoadEmploymentChart()
        {
            // Kept for designer/event compatibility. Employment chart is loaded in LoadChart().
        }

        private void chartEmployment_Click(object sender, EventArgs e)
        {

        }
        private void LoadSalaryByTitleChart()
        {
            DataTable dt = _db.GetSalaryByJobTitle();

            chartSalaryByTitle.Series.Clear();
            chartSalaryByTitle.ChartAreas.Clear();
            chartSalaryByTitle.Legends.Clear();

            ChartArea area = new ChartArea();
            chartSalaryByTitle.ChartAreas.Add(area);

            Series series = new Series
            {
                ChartType = SeriesChartType.Bar,
                Color = Color.RoyalBlue,
                Name = "Average Salary"
            };

            int rowsShown = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (rowsShown >= 12) break;

                string title = row["JobTitle"].ToString();
                decimal salary = Convert.ToDecimal(row["AvgSalary"]);

                series.Points.AddXY(title, salary);
                rowsShown++;
            }

            chartSalaryByTitle.Series.Add(series);
            ThemeManager.StyleChart(chartSalaryByTitle, "Top 12 Roles by Average Salary");
        }

        private void LoadSalaryByExperienceChart()
        {
            DataTable dt = _db.GetAverageSalaryByExperience();

            _chartSalaryByExperience.Series.Clear();
            _chartSalaryByExperience.ChartAreas.Clear();
            _chartSalaryByExperience.Legends.Clear();

            ChartArea area = new ChartArea();
            _chartSalaryByExperience.ChartAreas.Add(area);

            Series series = new Series
            {
                Name = "Average Salary",
                ChartType = SeriesChartType.Column,
                Color = Color.MediumSeaGreen
            };

            foreach (DataRow row in dt.Rows)
            {
                string level = row["ExperienceLevel"].ToString();
                decimal salary = Convert.ToDecimal(row["AvgSalary"]);
                series.Points.AddXY(level, salary);
            }

            _chartSalaryByExperience.Series.Add(series);
            ThemeManager.StyleChart(_chartSalaryByExperience, "Average Salary by Experience");
        }

        private void chartSalaryByTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
