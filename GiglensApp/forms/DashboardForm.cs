using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GiglensApp
{
    public partial class DashboardForm : Form
    {
        private DatabaseHelper _db = new DatabaseHelper();
        private Form _activeChildForm;

        public DashboardForm()
        {
            InitializeComponent();
            Text = "GigLens Workforce Analytics System";
            WindowState = FormWindowState.Maximized;
            ConfigureDashboardActions();
            ApplyProfessionalShell();
            LoadExperienceDropdown();
            LoadDashboardView();
            ThemeManager.ApplyTheme(this);
        }

        // =========================
        // LOAD ALL JOBS
        // =========================
        private void LoadJobs()
        {
            try
            {
                dataGridView1.DataSource = _db.GetAllJobs();
                UpdateDashboardCards(dataGridView1.DataSource as DataTable);
                HideFilterInsights();
                UpdateStatus("Jobs loaded successfully.");
            }
            catch (Exception ex)
            {
                ShowError("Unable to load jobs.", ex);
            }
        }

        // =========================
        // GRID STYLE
        // =========================
        private void SetupGridStyle()
        {
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(45, 45, 45);

            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dataGridView1.DefaultCellStyle.BackColor =
                Color.FromArgb(35, 35, 35);

            dataGridView1.DefaultCellStyle.ForeColor = Color.White;

            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        // =========================
        // LOAD EXPERIENCE DROPDOWN
        // =========================
        private void LoadExperienceDropdown()
        {
            cmbExperience.Items.Clear();

            cmbExperience.Items.Add("Entry Level");
            cmbExperience.Items.Add("Mid Level");
            cmbExperience.Items.Add("Senior Level");
            cmbExperience.Items.Add("Executive Level");

            cmbExperience.SelectedIndex = -1;
            cmbExperience.Text = "Experience Level";
        }

        // =========================
        // LOAD ALL BUTTON
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            LoadJobs();
        }

        // =========================
        // SEARCH
        // =========================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchJobs();
        }

        // =========================
        // CLEAR
        // =========================
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadJobs();
        }

        // =========================
        // EXPERIENCE FILTER
        // =========================
        private void cmbExperience_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbExperience.SelectedItem == null) return;

            string level = cmbExperience.SelectedItem.ToString();

            try
            {
                dataGridView1.DataSource = _db.GetJobsByExperience(level);
                SetupGridStyle();
                DataTable filteredData = dataGridView1.DataSource as DataTable;
                UpdateDashboardCards(filteredData);
                ShowFilterInsights(filteredData, "Filtered insights: " + level);
                UpdateStatus("Filtered jobs by " + level + ".");
            }
            catch (Exception ex)
            {
                ShowError("Unable to filter jobs.", ex);
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {
            // no action
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // no action
        }
        private void label6_Click(object sender, EventArgs e)
        {
            // intentionally empty
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            // intentionally empty
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            // not needed
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {
            // not needed
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
            SearchJobs();
        }

        private void LoadDashboardCards()
        {
            try
            {
                UpdateDashboardCards(_db.GetAllJobs());
            }
            catch (Exception ex)
            {
                ShowError("Unable to load dashboard cards.", ex);
            }
        }
        private void LoadForm(Form form)
        {
            if (_activeChildForm != null)
            {
                _activeChildForm.Close();
                _activeChildForm.Dispose();
                _activeChildForm = null;
            }

            pnlMain.Controls.Clear();

            Application.DoEvents(); // forces UI refresh

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            _activeChildForm = form;
            pnlMain.Controls.Add(form);
            form.Show();
            ThemeManager.ApplyTheme(this);
            ThemeManager.ApplyTheme(form);
            UpdateStatus(form.Text + " opened.");
        }

        private void LoadDashboardView()
        {
            if (_activeChildForm != null)
            {
                _activeChildForm.Close();
                _activeChildForm.Dispose();
                _activeChildForm = null;
            }

            pnlMain.Controls.Clear();

            pnlMain.Controls.Add(dataGridView1);
            pnlMain.Controls.Add(cmbExperience);
            pnlMain.Controls.Add(btnSearch);
            pnlMain.Controls.Add(txtSearch);
            pnlMain.Controls.Add(panel3);
            pnlMain.Controls.Add(panel2);
            pnlMain.Controls.Add(panel1);
            pnlMain.Controls.Add(cardTotalJobs);
            pnlMain.Controls.Add(_btnRefresh);
            pnlMain.Controls.Add(_btnExport);
            pnlMain.Controls.Add(_btnClearFilters);
            pnlMain.Controls.Add(_lblDashboardTitle);
            pnlMain.Controls.Add(_lblDashboardSubtitle);
            pnlMain.Controls.Add(_lblStatus);
            pnlMain.Controls.Add(_pnlFilterInsights);

            ApplyDashboardLayout();
            LoadJobs();
            SetupGridStyle();
            LoadDashboardCards();
            ThemeManager.ApplyTheme(this);
            StyleDashboardCards();
        }

        private void ConfigureDashboardActions()
        {
            _btnRefresh.Click += (s, e) => LoadDashboardView();
            _btnExport.Click += (s, e) => ExportCurrentGrid();
            _btnClearFilters.Click += (s, e) =>
            {
                txtSearch.Clear();
                cmbExperience.SelectedIndex = -1;
                LoadJobs();
                SetupGridStyle();
                ThemeManager.ApplyTheme(this);
                StyleDashboardCards();
            };

            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    SearchJobs();
                    e.SuppressKeyPress = true;
                }
            };

            pnlMain.Resize += (s, e) => ApplyDashboardLayout();
        }

        private void ApplyProfessionalShell()
        {
            pnlSidebar.Width = 180;
            button1.SetBounds(24, 60, 132, 48);
            button2.SetBounds(24, 126, 132, 48);
            button3.SetBounds(24, 192, 132, 48);
            btnCompanies.SetBounds(24, 258, 132, 48);
            button4.SetBounds(24, 324, 132, 48);

            button1.Text = "Dashboard";
            button2.Text = "Jobs";
            button3.Text = "Analytics";
            btnCompanies.Text = "Companies";
            button4.Text = "Settings";

            textBox1.ReadOnly = true;
            textBox1.TabStop = false;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.TextAlign = HorizontalAlignment.Center;
            textBox1.Dock = DockStyle.Fill;
            textBox1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        }

        private void ApplyDashboardLayout()
        {
            if (pnlMain.Width <= 0) return;

            int margin = 24;
            int gap = 18;
            int cardTop = 94;
            int cardHeight = 118;
            int cardWidth = Math.Max(170, (pnlMain.Width - (margin * 2) - (gap * 3)) / 4);

            cardTotalJobs.SetBounds(margin, cardTop, cardWidth, cardHeight);
            panel1.SetBounds(margin + (cardWidth + gap), cardTop, cardWidth, cardHeight);
            panel3.SetBounds(margin + ((cardWidth + gap) * 2), cardTop, cardWidth, cardHeight);
            panel2.SetBounds(margin + ((cardWidth + gap) * 3), cardTop, cardWidth, cardHeight);

            label2.Text = "Total Jobs";
            label3.Text = "Companies";
            label7.Text = "Remote Jobs";
            label5.Text = "Senior Jobs";

            StyleDashboardCards();

            int filterTop = cardTop + cardHeight + 24;
            cmbExperience.SetBounds(margin, filterTop, 180, 34);
            txtSearch.SetBounds(margin + 200, filterTop, 310, 34);
            btnSearch.SetBounds(margin + 522, filterTop, 92, 34);
            _btnRefresh.SetBounds(margin + 624, filterTop, 92, 34);
            _btnExport.SetBounds(margin + 726, filterTop, 118, 34);
            _btnClearFilters.SetBounds(margin + 856, filterTop, 82, 34);

            int insightsHeight = _pnlFilterInsights.Visible ? 230 : 0;
            int gridBottomPadding = _pnlFilterInsights.Visible ? 360 : 318;

            dataGridView1.SetBounds(
                margin,
                filterTop + 52,
                Math.Max(600, pnlMain.Width - (margin * 2)),
                Math.Max(230, pnlMain.Height - gridBottomPadding));

            if (_pnlFilterInsights.Visible)
            {
                _pnlFilterInsights.SetBounds(
                    margin,
                    dataGridView1.Bottom + 12,
                    Math.Max(600, pnlMain.Width - (margin * 2)),
                    insightsHeight);

                int chartLeft = 260;
                int chartGap = 16;
                int chartWidth = Math.Max(220, (_pnlFilterInsights.Width - chartLeft - chartGap - 18) / 2);

                _chartFilteredEmployment.SetBounds(chartLeft, 42, chartWidth, 170);
                _chartFilteredLocations.SetBounds(chartLeft + chartWidth + chartGap, 42, chartWidth, 170);
            }

            _lblStatus.Location = new Point(margin, pnlMain.Height - 36);
        }

        private void SearchJobs()
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                dataGridView1.DataSource = string.IsNullOrWhiteSpace(keyword)
                    ? _db.GetAllJobs()
                    : _db.SearchJobs(keyword);
                SetupGridStyle();
                DataTable currentData = dataGridView1.DataSource as DataTable;
                UpdateDashboardCards(currentData);
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    HideFilterInsights();
                }
                else
                {
                    ShowFilterInsights(currentData,
                        "Filtered insights: search \"" + keyword + "\"");
                }
                UpdateStatus(string.IsNullOrWhiteSpace(keyword)
                    ? "Showing all jobs."
                    : "Search completed for \"" + keyword + "\".");
            }
            catch (Exception ex)
            {
                ShowError("Unable to search jobs.", ex);
            }
        }

        private void ExportCurrentGrid()
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("There is no data to export.", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = "giglens-jobs.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    using (System.IO.StreamWriter writer = new System.IO.StreamWriter(dialog.FileName))
                    {
                        for (int i = 0; i < dataGridView1.Columns.Count; i++)
                        {
                            if (i > 0) writer.Write(",");
                            writer.Write(EscapeCsv(dataGridView1.Columns[i].HeaderText));
                        }
                        writer.WriteLine();

                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (row.IsNewRow) continue;

                            for (int i = 0; i < dataGridView1.Columns.Count; i++)
                            {
                                if (i > 0) writer.Write(",");
                                writer.Write(EscapeCsv(Convert.ToString(row.Cells[i].Value)));
                            }
                            writer.WriteLine();
                        }
                    }

                    UpdateStatus("Exported grid data to CSV.");
                    MessageBox.Show("CSV exported successfully.", "Export",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    ShowError("Unable to export CSV.", ex);
                }
            }
        }

        private string EscapeCsv(string value)
        {
            if (value == null) return "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private void HideFilterInsights()
        {
            if (_pnlFilterInsights == null) return;

            _pnlFilterInsights.Visible = false;
            ApplyDashboardLayout();
        }

        private void ShowFilterInsights(DataTable data, string title)
        {
            if (data == null || _pnlFilterInsights == null) return;

            _pnlFilterInsights.Visible = true;
            _lblFilterTitle.Text = title;
            UpdateDashboardCards(data);

            int totalJobs = data.Rows.Count;
            decimal avgSalary = CalculateAverageSalary(data);
            string topLocation = GetTopValue(data, "Location");

            _lblFilteredJobs.Text = "Jobs: " + totalJobs.ToString("N0");
            _lblFilteredAvgSalary.Text = "Avg Salary: $" + avgSalary.ToString("N0");
            _lblFilteredTopLocation.Text = "Top Location: " + topLocation;

            BuildFilteredChart(_chartFilteredEmployment, data, "EmploymentType",
                "Employment Mix", SeriesChartType.Doughnut);
            BuildFilteredChart(_chartFilteredLocations, data, "Location",
                "Top Locations", SeriesChartType.Bar);

            ApplyDashboardLayout();
            ThemeManager.ApplyTheme(this);
            StyleDashboardCards();
        }

        private void UpdateDashboardCards(DataTable data)
        {
            if (data == null)
            {
                return;
            }

            int totalJobs = data.Rows.Count;
            HashSet<string> companies = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int remoteJobs = 0;
            int seniorJobs = 0;

            foreach (DataRow row in data.Rows)
            {
                string company = GetRowValue(row, "CompanyName");
                if (!string.IsNullOrWhiteSpace(company))
                {
                    companies.Add(company);
                }

                string location = GetRowValue(row, "Location");
                if (location.IndexOf("Remote", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    remoteJobs++;
                }

                string experience = GetRowValue(row, "ExperienceLevel");
                if (experience.Equals("Senior Level", StringComparison.OrdinalIgnoreCase))
                {
                    seniorJobs++;
                }
            }

            lblTotalJobs.Text = totalJobs.ToString("N0");
            lblCompanies.Text = companies.Count.ToString("N0");
            
            if (remoteJobs == 0)
            {
                label7.Text = "On-site Roles";
                lblRemoteJobs.Text = totalJobs.ToString("N0");
            }
            else
            {
                label7.Text = "Remote Jobs";
                lblRemoteJobs.Text = remoteJobs.ToString("N0");
            }
            
            lblSeniorJobs.Text = seniorJobs.ToString("N0");
            StyleDashboardCards();
        }

        private string GetRowValue(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return "";
            }

            return Convert.ToString(row[columnName]);
        }

        private void StyleDashboardCards()
        {
            StyleCard(cardTotalJobs, label2, lblTotalJobs, Color.RoyalBlue);
            StyleCard(panel1, label3, lblCompanies, Color.MediumSeaGreen);
            StyleCard(panel3, label7, lblRemoteJobs, Color.DarkOrange);
            StyleCard(panel2, label5, lblSeniorJobs, Color.MediumPurple);
        }

        private void StyleCard(Panel card, Label title, Label value, Color accent)
        {
            card.Padding = new Padding(14);
            card.BackColor = Color.FromArgb(40, 40, 40);

            // Avoid adding multiple handlers if called repeatedly
            card.Paint -= Card_Paint;
            card.Paint += Card_Paint;
            card.Tag = accent;

            title.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            title.ForeColor = Color.DarkGray;
            title.Location = new Point(24, 16);
            title.AutoSize = true;

            value.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            value.ForeColor = Color.White;
            value.AutoSize = true;
            value.Location = new Point(22, 48);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Panel card = sender as Panel;
            if (card != null && card.Tag is Color)
            {
                Color accent = (Color)card.Tag;
                using (SolidBrush brush = new SolidBrush(accent))
                {
                    e.Graphics.FillRectangle(brush, 0, 0, 6, card.Height);
                }
            }
        }

        private decimal CalculateAverageSalary(DataTable data)
        {
            decimal total = 0;
            int count = 0;

            foreach (DataRow row in data.Rows)
            {
                if (decimal.TryParse(Convert.ToString(row["Salary"]), out decimal salary))
                {
                    total += salary;
                    count++;
                }
            }

            return count == 0 ? 0 : total / count;
        }

        private string GetTopValue(DataTable data, string columnName)
        {
            DataTable grouped = BuildGroupedTable(data, columnName, 1);
            return grouped.Rows.Count == 0 ? "No data" : grouped.Rows[0][columnName].ToString();
        }

        private void BuildFilteredChart(Chart chart, DataTable data, string columnName,
            string title, SeriesChartType chartType)
        {
            DataTable grouped = BuildGroupedTable(data, columnName, 6);

            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.Legends.Clear();

            chart.ChartAreas.Add(new ChartArea());
            chart.Legends.Add(new Legend("Legend"));

            Series series = new Series
            {
                Name = "Jobs",
                ChartType = chartType,
                Legend = "Legend"
            };

            if (chartType == SeriesChartType.Doughnut)
            {
                series.Label = "#PERCENT{P0}";
                series["DoughnutRadius"] = "58";
            }

            foreach (DataRow row in grouped.Rows)
            {
                series.Points.AddXY(row[columnName].ToString(), Convert.ToInt32(row["TotalJobs"]));
            }

            chart.Series.Add(series);
            ThemeManager.StyleChart(chart, title);
        }

        private DataTable BuildGroupedTable(DataTable data, string columnName, int topCount)
        {
            DataTable result = new DataTable();
            result.Columns.Add(columnName, typeof(string));
            result.Columns.Add("TotalJobs", typeof(int));

            System.Collections.Generic.Dictionary<string, int> counts =
                new System.Collections.Generic.Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in data.Rows)
            {
                string key = Convert.ToString(row[columnName]);
                if (string.IsNullOrWhiteSpace(key)) key = "Unknown";

                if (!counts.ContainsKey(key))
                {
                    counts[key] = 0;
                }

                counts[key]++;
            }

            foreach (System.Collections.Generic.KeyValuePair<string, int> item in
                counts.OrderByDescending(x => x.Value).ThenBy(x => x.Key).Take(topCount))
            {
                result.Rows.Add(item.Key, item.Value);
            }

            return result;
        }

        private void UpdateStatus(string message)
        {
            if (_lblStatus != null)
            {
                _lblStatus.Text = message + "  " + DateTime.Now.ToString("HH:mm:ss");
            }
        }

        private void ShowError(string title, Exception ex)
        {
            UpdateStatus(title);
            MessageBox.Show(title + Environment.NewLine + ex.Message, "GigLens",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ResetSidebarButtons()
        {
            button1.BackColor = Color.FromArgb(30, 30, 30);
            button2.BackColor = Color.FromArgb(30, 30, 30);
            button3.BackColor = Color.FromArgb(30, 30, 30);
            btnCompanies.BackColor = Color.FromArgb(30, 30, 30);
            button4.BackColor = Color.FromArgb(30, 30, 30);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            ResetSidebarButtons();
            button1.BackColor = Color.FromArgb(60, 60, 60);

            LoadDashboardView();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ResetSidebarButtons();
            button2.BackColor = Color.FromArgb(60, 60, 60);

            LoadForm(new JobsForm());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ResetSidebarButtons();
            button3.BackColor = Color.FromArgb(60, 60, 60);

            LoadForm(new AnalyticsForm());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ResetSidebarButtons();
            button4.BackColor = Color.FromArgb(60, 60, 60);

            LoadForm(new SettingsForm());
        }

        private void btnCompanies_Click(object sender, EventArgs e)
        {
            ResetSidebarButtons();
            btnCompanies.BackColor = Color.FromArgb(60, 60, 60);

            LoadForm(new CompaniesForm());
        }
    }
}
