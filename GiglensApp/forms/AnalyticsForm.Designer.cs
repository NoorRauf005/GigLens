namespace GiglensApp
{
    partial class AnalyticsForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartExperience = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this._chartSalaryByExperience = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this._lblPageTitle = new System.Windows.Forms.Label();
            this._lblPageSubtitle = new System.Windows.Forms.Label();
            this._btnRefreshAnalytics = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblAverageSalary = new System.Windows.Forms.Label();
            this.lblAvgTitle = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblHighestJob = new System.Windows.Forms.Label();
            this.lblHighestSalary = new System.Windows.Forms.Label();
            this.lblHighestTitle = new System.Windows.Forms.Label();
            this.pnlTopRole = new System.Windows.Forms.Panel();
            this.lblTopRole = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.chartEmployment = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSalaryByTitle = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartExperience)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlTopRole.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartEmployment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSalaryByTitle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._chartSalaryByExperience)).BeginInit();
            this.SuspendLayout();
            // 
            // chartExperience
            // 
            chartArea1.Name = "ChartArea1";
            this.chartExperience.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartExperience.Legends.Add(legend1);
            this.chartExperience.Location = new System.Drawing.Point(474, 172);
            this.chartExperience.Name = "chartExperience";
            this.chartExperience.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SemiTransparent;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartExperience.Series.Add(series1);
            this.chartExperience.Size = new System.Drawing.Size(415, 525);
            this.chartExperience.TabIndex = 0;
            this.chartExperience.Text = "chart1";
            this.chartExperience.Click += new System.EventHandler(this.chartExperience_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panel1.Controls.Add(this.lblAverageSalary);
            this.panel1.Controls.Add(this.lblAvgTitle);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(220, 100);
            this.panel1.TabIndex = 1;
            // 
            // lblAverageSalary
            // 
            this.lblAverageSalary.AutoSize = true;
            this.lblAverageSalary.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAverageSalary.ForeColor = System.Drawing.Color.White;
            this.lblAverageSalary.Location = new System.Drawing.Point(67, 51);
            this.lblAverageSalary.Name = "lblAverageSalary";
            this.lblAverageSalary.Size = new System.Drawing.Size(35, 41);
            this.lblAverageSalary.TabIndex = 1;
            this.lblAverageSalary.Text = "0";
            // 
            // lblAvgTitle
            // 
            this.lblAvgTitle.AutoSize = true;
            this.lblAvgTitle.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvgTitle.ForeColor = System.Drawing.Color.White;
            this.lblAvgTitle.Location = new System.Drawing.Point(12, 9);
            this.lblAvgTitle.Name = "lblAvgTitle";
            this.lblAvgTitle.Size = new System.Drawing.Size(100, 17);
            this.lblAvgTitle.TabIndex = 0;
            this.lblAvgTitle.Text = "Average Salary";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.panel2.Controls.Add(this.lblHighestJob);
            this.panel2.Controls.Add(this.lblHighestSalary);
            this.panel2.Controls.Add(this.lblHighestTitle);
            this.panel2.Location = new System.Drawing.Point(273, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(220, 100);
            this.panel2.TabIndex = 2;
            // 
            // lblHighestJob
            // 
            this.lblHighestJob.AutoSize = true;
            this.lblHighestJob.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHighestJob.ForeColor = System.Drawing.Color.White;
            this.lblHighestJob.Location = new System.Drawing.Point(3, 68);
            this.lblHighestJob.Name = "lblHighestJob";
            this.lblHighestJob.Size = new System.Drawing.Size(69, 20);
            this.lblHighestJob.TabIndex = 2;
            this.lblHighestJob.Text = "Job Title";
            // 
            // lblHighestSalary
            // 
            this.lblHighestSalary.AutoSize = true;
            this.lblHighestSalary.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHighestSalary.ForeColor = System.Drawing.Color.White;
            this.lblHighestSalary.Location = new System.Drawing.Point(73, 27);
            this.lblHighestSalary.Name = "lblHighestSalary";
            this.lblHighestSalary.Size = new System.Drawing.Size(35, 41);
            this.lblHighestSalary.TabIndex = 1;
            this.lblHighestSalary.Text = "0";
            this.lblHighestSalary.Click += new System.EventHandler(this.lblHighestSalary_Click);
            // 
            // lblHighestTitle
            // 
            this.lblHighestTitle.AutoSize = true;
            this.lblHighestTitle.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHighestTitle.ForeColor = System.Drawing.Color.White;
            this.lblHighestTitle.Location = new System.Drawing.Point(12, 9);
            this.lblHighestTitle.Name = "lblHighestTitle";
            this.lblHighestTitle.Size = new System.Drawing.Size(96, 17);
            this.lblHighestTitle.TabIndex = 0;
            this.lblHighestTitle.Text = "highest Salary";
            // 
            // pnlTopRole
            // 
            this.pnlTopRole.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlTopRole.Controls.Add(this.lblTopRole);
            this.pnlTopRole.Controls.Add(this.label3);
            this.pnlTopRole.Location = new System.Drawing.Point(533, 12);
            this.pnlTopRole.Name = "pnlTopRole";
            this.pnlTopRole.Size = new System.Drawing.Size(220, 100);
            this.pnlTopRole.TabIndex = 3;
            // 
            // lblTopRole
            // 
            this.lblTopRole.AutoSize = true;
            this.lblTopRole.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTopRole.ForeColor = System.Drawing.Color.White;
            this.lblTopRole.Location = new System.Drawing.Point(67, 51);
            this.lblTopRole.Name = "lblTopRole";
            this.lblTopRole.Size = new System.Drawing.Size(35, 41);
            this.lblTopRole.TabIndex = 1;
            this.lblTopRole.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(12, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 17);
            this.label3.TabIndex = 0;
            this.label3.Text = "Top Paying Role";
            this.label3.Click += new System.EventHandler(this.label4_Click);
            // 
            // chartEmployment
            // 
            this.chartEmployment.BorderlineColor = System.Drawing.Color.Gray;
            chartArea2.Name = "ChartArea1";
            this.chartEmployment.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartEmployment.Legends.Add(legend2);
            this.chartEmployment.Location = new System.Drawing.Point(24, 172);
            this.chartEmployment.Name = "chartEmployment";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartEmployment.Series.Add(series2);
            this.chartEmployment.Size = new System.Drawing.Size(432, 525);
            this.chartEmployment.TabIndex = 4;
            this.chartEmployment.Text = "chart1";
            this.chartEmployment.Click += new System.EventHandler(this.chartEmployment_Click);
            // 
            // chartSalaryByTitle
            // 
            chartArea3.Name = "ChartArea1";
            this.chartSalaryByTitle.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartSalaryByTitle.Legends.Add(legend3);
            this.chartSalaryByTitle.Location = new System.Drawing.Point(916, 172);
            this.chartSalaryByTitle.Name = "chartSalaryByTitle";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartSalaryByTitle.Series.Add(series3);
            this.chartSalaryByTitle.Size = new System.Drawing.Size(430, 525);
            this.chartSalaryByTitle.TabIndex = 5;
            this.chartSalaryByTitle.Text = "chart1";
            this.chartSalaryByTitle.Click += new System.EventHandler(this.chartSalaryByTitle_Click);
            // 
            // _lblPageTitle
            // 
            this._lblPageTitle.AutoSize = true;
            this._lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this._lblPageTitle.Location = new System.Drawing.Point(24, 18);
            this._lblPageTitle.Name = "_lblPageTitle";
            this._lblPageTitle.Size = new System.Drawing.Size(425, 41);
            this._lblPageTitle.TabIndex = 6;
            this._lblPageTitle.Text = "Salary && Workforce Analytics";
            // 
            // _lblPageSubtitle
            // 
            this._lblPageSubtitle.AutoSize = true;
            this._lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this._lblPageSubtitle.Location = new System.Drawing.Point(27, 55);
            this._lblPageSubtitle.Name = "_lblPageSubtitle";
            this._lblPageSubtitle.Size = new System.Drawing.Size(595, 23);
            this._lblPageSubtitle.TabIndex = 7;
            this._lblPageSubtitle.Text = "Salary trends, experience demand, employment type, and role comparison";
            // 
            // _btnRefreshAnalytics
            // 
            this._btnRefreshAnalytics.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnRefreshAnalytics.Location = new System.Drawing.Point(1200, 28);
            this._btnRefreshAnalytics.Name = "_btnRefreshAnalytics";
            this._btnRefreshAnalytics.Size = new System.Drawing.Size(100, 34);
            this._btnRefreshAnalytics.TabIndex = 8;
            this._btnRefreshAnalytics.Text = "Refresh";
            this._btnRefreshAnalytics.UseVisualStyleBackColor = true;
            // 
            // _chartSalaryByExperience
            // 
            this._chartSalaryByExperience.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            chartArea4.Name = "ChartArea1";
            this._chartSalaryByExperience.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this._chartSalaryByExperience.Legends.Add(legend4);
            this._chartSalaryByExperience.Location = new System.Drawing.Point(24, 450);
            this._chartSalaryByExperience.Name = "_chartSalaryByExperience";
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            this._chartSalaryByExperience.Series.Add(series4);
            this._chartSalaryByExperience.Size = new System.Drawing.Size(640, 230);
            this._chartSalaryByExperience.TabIndex = 9;
            this._chartSalaryByExperience.Text = "chart1";
            // 
            // AnalyticsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(1358, 742);
            this.Controls.Add(this._chartSalaryByExperience);
            this.Controls.Add(this._btnRefreshAnalytics);
            this.Controls.Add(this._lblPageSubtitle);
            this.Controls.Add(this._lblPageTitle);
            this.Controls.Add(this.chartSalaryByTitle);
            this.Controls.Add(this.chartEmployment);
            this.Controls.Add(this.pnlTopRole);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.chartExperience);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "AnalyticsForm";
            this.Text = "AnalyticsForm";
            this.Load += new System.EventHandler(this.AnalyticsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartExperience)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlTopRole.ResumeLayout(false);
            this.pnlTopRole.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartEmployment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSalaryByTitle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._chartSalaryByExperience)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartExperience;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblAvgTitle;
        private System.Windows.Forms.Label lblAverageSalary;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblHighestSalary;
        private System.Windows.Forms.Label lblHighestTitle;
        private System.Windows.Forms.Panel pnlTopRole;
        private System.Windows.Forms.Label lblTopRole;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblHighestJob;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartEmployment;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSalaryByTitle;
        private System.Windows.Forms.Label _lblPageTitle;
        private System.Windows.Forms.Label _lblPageSubtitle;
        private System.Windows.Forms.Button _btnRefreshAnalytics;
        private System.Windows.Forms.DataVisualization.Charting.Chart _chartSalaryByExperience;
    }
}