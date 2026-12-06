namespace GiglensApp
{
    partial class DashboardForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnCompanies = new System.Windows.Forms.Button();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.pnlMain = new System.Windows.Forms.Panel();
            this._btnRefresh = new System.Windows.Forms.Button();
            this._btnExport = new System.Windows.Forms.Button();
            this._btnClearFilters = new System.Windows.Forms.Button();
            this._lblDashboardTitle = new System.Windows.Forms.Label();
            this._lblDashboardSubtitle = new System.Windows.Forms.Label();
            this._lblStatus = new System.Windows.Forms.Label();
            this._pnlFilterInsights = new System.Windows.Forms.Panel();
            this._chartFilteredLocations = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this._chartFilteredEmployment = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this._lblFilteredTopLocation = new System.Windows.Forms.Label();
            this._lblFilteredAvgSalary = new System.Windows.Forms.Label();
            this._lblFilteredJobs = new System.Windows.Forms.Label();
            this._lblFilterTitle = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cmbExperience = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.lblRemoteJobs = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.lblSeniorJobs = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblCompanies = new System.Windows.Forms.Label();
            this.cardTotalJobs = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTotalJobs = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this._pnlFilterInsights.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._chartFilteredLocations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._chartFilteredEmployment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.cardTotalJobs.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
            this.pnlSidebar.Controls.Add(this.button1);
            this.pnlSidebar.Controls.Add(this.button4);
            this.pnlSidebar.Controls.Add(this.button2);
            this.pnlSidebar.Controls.Add(this.button3);
            this.pnlSidebar.Controls.Add(this.btnCompanies);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(220, 736);
            this.pnlSidebar.TabIndex = 10;
            // 
            // button1
            // 
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(43, 60);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(92, 54);
            this.button1.TabIndex = 0;
            this.button1.Text = "Dashboard";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // button4
            // 
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(43, 324);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(92, 54);
            this.button4.TabIndex = 3;
            this.button4.Text = "Settings";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button2
            // 
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(43, 142);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(92, 54);
            this.button2.TabIndex = 1;
            this.button2.Text = "Jobs";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(43, 224);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(92, 54);
            this.button3.TabIndex = 2;
            this.button3.Text = "Analytics";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnCompanies
            // 
            this.btnCompanies.FlatAppearance.BorderSize = 0;
            this.btnCompanies.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompanies.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCompanies.ForeColor = System.Drawing.Color.White;
            this.btnCompanies.Location = new System.Drawing.Point(43, 264);
            this.btnCompanies.Name = "btnCompanies";
            this.btnCompanies.Size = new System.Drawing.Size(92, 54);
            this.btnCompanies.TabIndex = 4;
            this.btnCompanies.Text = "Companies";
            this.btnCompanies.UseVisualStyleBackColor = true;
            this.btnCompanies.Click += new System.EventHandler(this.btnCompanies_Click);
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.pnlTop.Controls.Add(this.textBox1);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(220, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1146, 60);
            this.pnlTop.TabIndex = 11;
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.ForeColor = System.Drawing.Color.White;
            this.textBox1.Location = new System.Drawing.Point(318, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(487, 36);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = "GigLens Workforce Analytics System";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.pnlMain.Controls.Add(this._btnRefresh);
            this.pnlMain.Controls.Add(this._btnExport);
            this.pnlMain.Controls.Add(this._btnClearFilters);
            this.pnlMain.Controls.Add(this._lblDashboardTitle);
            this.pnlMain.Controls.Add(this._lblDashboardSubtitle);
            this.pnlMain.Controls.Add(this._lblStatus);
            this.pnlMain.Controls.Add(this._pnlFilterInsights);
            this.pnlMain.Controls.Add(this.dataGridView1);
            this.pnlMain.Controls.Add(this.cmbExperience);
            this.pnlMain.Controls.Add(this.btnSearch);
            this.pnlMain.Controls.Add(this.txtSearch);
            this.pnlMain.Controls.Add(this.panel3);
            this.pnlMain.Controls.Add(this.panel2);
            this.pnlMain.Controls.Add(this.panel1);
            this.pnlMain.Controls.Add(this.cardTotalJobs);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMain.ForeColor = System.Drawing.Color.White;
            this.pnlMain.Location = new System.Drawing.Point(220, 60);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1146, 676);
            this.pnlMain.TabIndex = 12;
            this.pnlMain.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMain_Paint);
            // 
            // _btnRefresh
            // 
            this._btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnRefresh.Location = new System.Drawing.Point(905, 53);
            this._btnRefresh.Name = "_btnRefresh";
            this._btnRefresh.Size = new System.Drawing.Size(82, 34);
            this._btnRefresh.TabIndex = 8;
            this._btnRefresh.Text = "Refresh";
            this._btnRefresh.UseVisualStyleBackColor = true;
            // 
            // _btnExport
            // 
            this._btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnExport.Location = new System.Drawing.Point(905, 95);
            this._btnExport.Name = "_btnExport";
            this._btnExport.Size = new System.Drawing.Size(105, 34);
            this._btnExport.TabIndex = 9;
            this._btnExport.Text = "Export CSV";
            this._btnExport.UseVisualStyleBackColor = true;
            // 
            // _btnClearFilters
            // 
            this._btnClearFilters.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnClearFilters.Location = new System.Drawing.Point(905, 137);
            this._btnClearFilters.Name = "_btnClearFilters";
            this._btnClearFilters.Size = new System.Drawing.Size(82, 34);
            this._btnClearFilters.TabIndex = 10;
            this._btnClearFilters.Text = "Clear";
            this._btnClearFilters.UseVisualStyleBackColor = true;
            // 
            // _lblDashboardTitle
            // 
            this._lblDashboardTitle.AutoSize = true;
            this._lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this._lblDashboardTitle.Location = new System.Drawing.Point(24, 18);
            this._lblDashboardTitle.Name = "_lblDashboardTitle";
            this._lblDashboardTitle.Size = new System.Drawing.Size(312, 41);
            this._lblDashboardTitle.TabIndex = 11;
            this._lblDashboardTitle.Text = "Dashboard Overview";
            // 
            // _lblDashboardSubtitle
            // 
            this._lblDashboardSubtitle.AutoSize = true;
            this._lblDashboardSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._lblDashboardSubtitle.Location = new System.Drawing.Point(27, 55);
            this._lblDashboardSubtitle.Name = "_lblDashboardSubtitle";
            this._lblDashboardSubtitle.Size = new System.Drawing.Size(463, 23);
            this._lblDashboardSubtitle.TabIndex = 12;
            this._lblDashboardSubtitle.Text = "Search or filter jobs to update the cards and insights below.";
            // 
            // _lblStatus
            // 
            this._lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._lblStatus.AutoSize = true;
            this._lblStatus.Location = new System.Drawing.Point(26, 655);
            this._lblStatus.Name = "_lblStatus";
            this._lblStatus.Size = new System.Drawing.Size(65, 25);
            this._lblStatus.TabIndex = 13;
            this._lblStatus.Text = "Ready";
            // 
            // _pnlFilterInsights
            // 
            this._pnlFilterInsights.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._pnlFilterInsights.Controls.Add(this._chartFilteredLocations);
            this._pnlFilterInsights.Controls.Add(this._chartFilteredEmployment);
            this._pnlFilterInsights.Controls.Add(this._lblFilteredTopLocation);
            this._pnlFilterInsights.Controls.Add(this._lblFilteredAvgSalary);
            this._pnlFilterInsights.Controls.Add(this._lblFilteredJobs);
            this._pnlFilterInsights.Controls.Add(this._lblFilterTitle);
            this._pnlFilterInsights.Location = new System.Drawing.Point(16, 450);
            this._pnlFilterInsights.Name = "_pnlFilterInsights";
            this._pnlFilterInsights.Size = new System.Drawing.Size(1118, 200);
            this._pnlFilterInsights.TabIndex = 14;
            this._pnlFilterInsights.Visible = false;
            // 
            // _chartFilteredLocations
            // 
            chartArea1.Name = "ChartArea1";
            this._chartFilteredLocations.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this._chartFilteredLocations.Legends.Add(legend1);
            this._chartFilteredLocations.Location = new System.Drawing.Point(500, 42);
            this._chartFilteredLocations.Name = "_chartFilteredLocations";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this._chartFilteredLocations.Series.Add(series1);
            this._chartFilteredLocations.Size = new System.Drawing.Size(220, 140);
            this._chartFilteredLocations.TabIndex = 5;
            this._chartFilteredLocations.Text = "chart2";
            // 
            // _chartFilteredEmployment
            // 
            chartArea2.Name = "ChartArea1";
            this._chartFilteredEmployment.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this._chartFilteredEmployment.Legends.Add(legend2);
            this._chartFilteredEmployment.Location = new System.Drawing.Point(260, 42);
            this._chartFilteredEmployment.Name = "_chartFilteredEmployment";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this._chartFilteredEmployment.Series.Add(series2);
            this._chartFilteredEmployment.Size = new System.Drawing.Size(220, 140);
            this._chartFilteredEmployment.TabIndex = 4;
            this._chartFilteredEmployment.Text = "chart1";
            // 
            // _lblFilteredTopLocation
            // 
            this._lblFilteredTopLocation.AutoSize = true;
            this._lblFilteredTopLocation.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblFilteredTopLocation.Location = new System.Drawing.Point(20, 108);
            this._lblFilteredTopLocation.Name = "_lblFilteredTopLocation";
            this._lblFilteredTopLocation.Size = new System.Drawing.Size(129, 23);
            this._lblFilteredTopLocation.TabIndex = 3;
            this._lblFilteredTopLocation.Text = "Top Location: -";
            // 
            // _lblFilteredAvgSalary
            // 
            this._lblFilteredAvgSalary.AutoSize = true;
            this._lblFilteredAvgSalary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblFilteredAvgSalary.Location = new System.Drawing.Point(20, 78);
            this._lblFilteredAvgSalary.Name = "_lblFilteredAvgSalary";
            this._lblFilteredAvgSalary.Size = new System.Drawing.Size(127, 23);
            this._lblFilteredAvgSalary.TabIndex = 2;
            this._lblFilteredAvgSalary.Text = "Avg Salary: $0";
            // 
            // _lblFilteredJobs
            // 
            this._lblFilteredJobs.AutoSize = true;
            this._lblFilteredJobs.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblFilteredJobs.Location = new System.Drawing.Point(20, 48);
            this._lblFilteredJobs.Name = "_lblFilteredJobs";
            this._lblFilteredJobs.Size = new System.Drawing.Size(66, 23);
            this._lblFilteredJobs.TabIndex = 1;
            this._lblFilteredJobs.Text = "Jobs: 0";
            // 
            // _lblFilterTitle
            // 
            this._lblFilterTitle.AutoSize = true;
            this._lblFilterTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this._lblFilterTitle.Location = new System.Drawing.Point(18, 12);
            this._lblFilterTitle.Name = "_lblFilterTitle";
            this._lblFilterTitle.Size = new System.Drawing.Size(164, 28);
            this._lblFilterTitle.TabIndex = 0;
            this._lblFilterTitle.Text = "Filtered insights";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.dataGridView1.Location = new System.Drawing.Point(16, 184);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1118, 466);
            this.dataGridView1.TabIndex = 7;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            // 
            // cmbExperience
            // 
            this.cmbExperience.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.cmbExperience.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExperience.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbExperience.ForeColor = System.Drawing.Color.White;
            this.cmbExperience.FormattingEnabled = true;
            this.cmbExperience.Items.AddRange(new object[] {
            "Entry Level",
            "Mid Level",
            "Senior Level",
            "Executive Level"});
            this.cmbExperience.Location = new System.Drawing.Point(26, 145);
            this.cmbExperience.Name = "cmbExperience";
            this.cmbExperience.Size = new System.Drawing.Size(167, 33);
            this.cmbExperience.TabIndex = 6;
            this.cmbExperience.SelectedIndexChanged += new System.EventHandler(this.cmbExperience_SelectedIndexChanged);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Location = new System.Drawing.Point(1034, 53);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(82, 34);
            this.btnSearch.TabIndex = 5;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.txtSearch.ForeColor = System.Drawing.Color.White;
            this.txtSearch.Location = new System.Drawing.Point(995, 16);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(139, 31);
            this.txtSearch.TabIndex = 4;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.lblRemoteJobs);
            this.panel3.Location = new System.Drawing.Point(508, 16);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(220, 120);
            this.panel3.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(14, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(121, 25);
            this.label7.TabIndex = 2;
            this.label7.Text = "Remote Jobs";
            // 
            // lblRemoteJobs
            // 
            this.lblRemoteJobs.AutoSize = true;
            this.lblRemoteJobs.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemoteJobs.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblRemoteJobs.Location = new System.Drawing.Point(78, 65);
            this.lblRemoteJobs.Name = "lblRemoteJobs";
            this.lblRemoteJobs.Size = new System.Drawing.Size(106, 50);
            this.lblRemoteJobs.TabIndex = 1;
            this.lblRemoteJobs.Text = "9500";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.lblSeniorJobs);
            this.panel2.Location = new System.Drawing.Point(757, 16);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(220, 120);
            this.panel2.TabIndex = 2;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(14, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 25);
            this.label5.TabIndex = 2;
            this.label5.Text = "Categories";
            // 
            // lblSeniorJobs
            // 
            this.lblSeniorJobs.AutoSize = true;
            this.lblSeniorJobs.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeniorJobs.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblSeniorJobs.Location = new System.Drawing.Point(78, 65);
            this.lblSeniorJobs.Name = "lblSeniorJobs";
            this.lblSeniorJobs.Size = new System.Drawing.Size(64, 50);
            this.lblSeniorJobs.TabIndex = 1;
            this.lblSeniorJobs.Text = "18";
            this.lblSeniorJobs.Click += new System.EventHandler(this.label6_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.lblCompanies);
            this.panel1.Location = new System.Drawing.Point(262, 16);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(220, 120);
            this.panel1.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(14, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(103, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "companies";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblCompanies
            // 
            this.lblCompanies.AutoSize = true;
            this.lblCompanies.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompanies.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblCompanies.Location = new System.Drawing.Point(50, 58);
            this.lblCompanies.Name = "lblCompanies";
            this.lblCompanies.Size = new System.Drawing.Size(106, 50);
            this.lblCompanies.TabIndex = 1;
            this.lblCompanies.Text = "1200";
            // 
            // cardTotalJobs
            // 
            this.cardTotalJobs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.cardTotalJobs.Controls.Add(this.label2);
            this.cardTotalJobs.Controls.Add(this.lblTotalJobs);
            this.cardTotalJobs.Location = new System.Drawing.Point(16, 16);
            this.cardTotalJobs.Name = "cardTotalJobs";
            this.cardTotalJobs.Size = new System.Drawing.Size(220, 120);
            this.cardTotalJobs.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Total Jobs";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblTotalJobs
            // 
            this.lblTotalJobs.AutoSize = true;
            this.lblTotalJobs.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalJobs.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblTotalJobs.Location = new System.Drawing.Point(50, 58);
            this.lblTotalJobs.Name = "lblTotalJobs";
            this.lblTotalJobs.Size = new System.Drawing.Size(127, 50);
            this.lblTotalJobs.TabIndex = 1;
            this.lblTotalJobs.Text = "45000";
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(1366, 736);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "DashboardForm";
            this.Text = "Form1";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this._pnlFilterInsights.ResumeLayout(false);
            this._pnlFilterInsights.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._chartFilteredLocations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._chartFilteredEmployment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.cardTotalJobs.ResumeLayout(false);
            this.cardTotalJobs.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Panel cardTotalJobs;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTotalJobs;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblCompanies;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblSeniorJobs;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblRemoteJobs;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ComboBox cmbExperience;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button _btnRefresh;
        private System.Windows.Forms.Button _btnExport;
        private System.Windows.Forms.Button _btnClearFilters;
        private System.Windows.Forms.Label _lblDashboardTitle;
        private System.Windows.Forms.Label _lblDashboardSubtitle;
        private System.Windows.Forms.Label _lblStatus;
        private System.Windows.Forms.Panel _pnlFilterInsights;
        private System.Windows.Forms.Label _lblFilterTitle;
        private System.Windows.Forms.Label _lblFilteredJobs;
        private System.Windows.Forms.Label _lblFilteredAvgSalary;
        private System.Windows.Forms.Label _lblFilteredTopLocation;
        private System.Windows.Forms.DataVisualization.Charting.Chart _chartFilteredEmployment;
        private System.Windows.Forms.DataVisualization.Charting.Chart _chartFilteredLocations;
        private System.Windows.Forms.Button btnCompanies;
    }
}