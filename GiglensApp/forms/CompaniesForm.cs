using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;

namespace GiglensApp
{
    public partial class CompaniesForm : Form
    {
        public CompaniesForm()
        {
            InitializeComponent();
            SetupGridStyle();
            LoadCompanyData();
        }

        private void SetupGridStyle()
        {
            dgvCompanies.EnableHeadersVisualStyles = false;
            dgvCompanies.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
            dgvCompanies.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCompanies.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvCompanies.DefaultCellStyle.BackColor = Color.FromArgb(35, 35, 35);
            dgvCompanies.DefaultCellStyle.ForeColor = Color.White;
            dgvCompanies.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
            dgvCompanies.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        }

        private void LoadCompanyData()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("CompanyName", typeof(string));
            dt.Columns.Add("Industry", typeof(string));
            dt.Columns.Add("WebsiteURL", typeof(string));

            var companies = new[]
            {
                new { Name = "Smart Analytics", Industry = "Data Science", Url = "https://www.smartanalytics.biz" },
                new { Name = "Predictive Systems", Industry = "Artificial Intelligence", Url = "https://www.predictivesystems.ai" },
                new { Name = "Digital Transformation LLC", Industry = "IT Consulting", Url = "https://www.digitaltransformationllc.com" },
                new { Name = "Autonomous Tech", Industry = "Robotics & Automation", Url = "https://www.autonomoustech.ca" },
                new { Name = "Quantum Computing Inc", Industry = "Quantum Tech", Url = "https://www.quantumcomputinginc.com" },
                new { Name = "Neural Networks Co", Industry = "Machine Learning", Url = "https://www.neuralnetworksco.co.in" },
                new { Name = "Future Systems", Industry = "Software Development", Url = "https://www.futuresystems.com" },
                new { Name = "Cognitive Computing", Industry = "Artificial Intelligence", Url = "https://www.cognitivecomputing.ai" },
                new { Name = "Cloud AI Solutions", Industry = "Cloud Computing", Url = "https://www.cloudaisolutions.com" },
                new { Name = "TechCorp Inc", Industry = "Enterprise Software", Url = "https://www.techcorp.com" },
                new { Name = "Advanced Robotics", Industry = "Robotics", Url = "https://www.advancedrobotics.institute" },
                new { Name = "DataVision Ltd", Industry = "Big Data", Url = "https://www.datavisionltd.com.pk" },
                new { Name = "DeepTech Ventures", Industry = "Venture Capital / Tech", Url = "https://www.deeptechventures.io" },
                new { Name = "Algorithmic Solutions", Industry = "Algorithm Design", Url = "https://www.algorithmicsolutions.co.uk" },
                new { Name = "AI Innovations", Industry = "Artificial Intelligence", Url = "https://www.aiinnovations.ai" },
                new { Name = "Machine Intelligence Group", Industry = "Machine Learning", Url = "https://www.machineintelligencegroup.co.uk" }
            };

            foreach (var c in companies)
            {
                dt.Rows.Add(c.Name, c.Industry, c.Url);
            }

            dgvCompanies.DataSource = dt;

            dgvCompanies.Columns["WebsiteURL"].Visible = false;

            dgvCompanies.Columns["CompanyName"].HeaderText = "Company Name";
            dgvCompanies.Columns["Industry"].HeaderText = "Industry Domain";

            DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
            btnCol.Name = "ApplyLink";
            btnCol.HeaderText = "Career Portal";
            btnCol.Text = "Find Links";
            btnCol.UseColumnTextForButtonValue = true;
            btnCol.FlatStyle = FlatStyle.Flat;
            btnCol.DefaultCellStyle.BackColor = Color.MediumSeaGreen;
            btnCol.DefaultCellStyle.ForeColor = Color.White;
            btnCol.DefaultCellStyle.SelectionBackColor = Color.MediumSeaGreen;
            dgvCompanies.Columns.Add(btnCol);
        }

        private void dgvCompanies_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCompanies.Columns[e.ColumnIndex].Name == "ApplyLink")
            {
                string url = dgvCompanies.Rows[e.RowIndex].Cells["WebsiteURL"].Value.ToString();
                try
                {
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to open link: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
