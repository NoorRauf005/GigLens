namespace GiglensApp
{
    partial class JobsForm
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
            this.pnlTopCountry = new System.Windows.Forms.Panel();
            this._lblPageTitle = new System.Windows.Forms.Label();
            this._lblPageSubtitle = new System.Windows.Forms.Label();
            this._btnRefreshJobs = new System.Windows.Forms.Button();
            this._chartTopSkills = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTopCountryTitle = new System.Windows.Forms.Label();
            this.lblTopCountry = new System.Windows.Forms.Label();
            this.pnlTotalCountries = new System.Windows.Forms.Panel();
            this.lblTotalCountries = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlMostActive = new System.Windows.Forms.Panel();
            this.lblMostActiveCountry = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.chartCountryPie = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTopCountries = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlTopCountry.SuspendLayout();
            this.pnlTotalCountries.SuspendLayout();
            this.pnlMostActive.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartCountryPie)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopCountries)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._chartTopSkills)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopCountry
            // 
            this.pnlTopCountry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlTopCountry.Controls.Add(this.lblTopCountry);
            this.pnlTopCountry.Controls.Add(this.lblTopCountryTitle);
            this.pnlTopCountry.Location = new System.Drawing.Point(159, 105);
            this.pnlTopCountry.Name = "pnlTopCountry";
            this.pnlTopCountry.Size = new System.Drawing.Size(200, 100);
            this.pnlTopCountry.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // lblTopCountryTitle
            // 
            this.lblTopCountryTitle.AutoSize = true;
            this.lblTopCountryTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTopCountryTitle.Location = new System.Drawing.Point(13, 14);
            this.lblTopCountryTitle.Name = "lblTopCountryTitle";
            this.lblTopCountryTitle.Size = new System.Drawing.Size(96, 20);
            this.lblTopCountryTitle.TabIndex = 0;
            this.lblTopCountryTitle.Text = "Top Country";
            // 
            // lblTopCountry
            // 
            this.lblTopCountry.AutoSize = true;
            this.lblTopCountry.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTopCountry.Location = new System.Drawing.Point(62, 52);
            this.lblTopCountry.Name = "lblTopCountry";
            this.lblTopCountry.Size = new System.Drawing.Size(33, 38);
            this.lblTopCountry.TabIndex = 1;
            this.lblTopCountry.Text = "0";
            // 
            // pnlTotalCountries
            // 
            this.pnlTotalCountries.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlTotalCountries.Controls.Add(this.lblTotalCountries);
            this.pnlTotalCountries.Controls.Add(this.label3);
            this.pnlTotalCountries.Location = new System.Drawing.Point(432, 105);
            this.pnlTotalCountries.Name = "pnlTotalCountries";
            this.pnlTotalCountries.Size = new System.Drawing.Size(200, 100);
            this.pnlTotalCountries.TabIndex = 2;
            // 
            // lblTotalCountries
            // 
            this.lblTotalCountries.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.lblTotalCountries.AutoSize = true;
            this.lblTotalCountries.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCountries.Location = new System.Drawing.Point(62, 52);
            this.lblTotalCountries.Name = "lblTotalCountries";
            this.lblTotalCountries.Size = new System.Drawing.Size(33, 38);
            this.lblTotalCountries.TabIndex = 1;
            this.lblTotalCountries.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(13, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Total Countries";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // pnlMostActive
            // 
            this.pnlMostActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(35)))));
            this.pnlMostActive.Controls.Add(this.lblMostActiveCountry);
            this.pnlMostActive.Controls.Add(this.label4);
            this.pnlMostActive.Location = new System.Drawing.Point(676, 105);
            this.pnlMostActive.Name = "pnlMostActive";
            this.pnlMostActive.Size = new System.Drawing.Size(200, 100);
            this.pnlMostActive.TabIndex = 3;
            // 
            // lblMostActiveCountry
            // 
            this.lblMostActiveCountry.AutoSize = true;
            this.lblMostActiveCountry.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMostActiveCountry.Location = new System.Drawing.Point(62, 52);
            this.lblMostActiveCountry.Name = "lblMostActiveCountry";
            this.lblMostActiveCountry.Size = new System.Drawing.Size(33, 38);
            this.lblMostActiveCountry.TabIndex = 1;
            this.lblMostActiveCountry.Text = "0";
            this.lblMostActiveCountry.Click += new System.EventHandler(this.label2_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(13, 14);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(142, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "most top countries";
            // 
            // chartCountryPie
            // 
            chartArea1.Name = "ChartArea1";
            this.chartCountryPie.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartCountryPie.Legends.Add(legend1);
            this.chartCountryPie.Location = new System.Drawing.Point(72, 248);
            this.chartCountryPie.Name = "chartCountryPie";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartCountryPie.Series.Add(series1);
            this.chartCountryPie.Size = new System.Drawing.Size(300, 300);
            this.chartCountryPie.TabIndex = 4;
            this.chartCountryPie.Text = "chart1";
            // 
            // chartTopCountries
            // 
            chartArea2.Name = "ChartArea1";
            this.chartTopCountries.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartTopCountries.Legends.Add(legend2);
            this.chartTopCountries.Location = new System.Drawing.Point(414, 248);
            this.chartTopCountries.Name = "chartTopCountries";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartTopCountries.Series.Add(series2);
            this.chartTopCountries.Size = new System.Drawing.Size(300, 300);
            this.chartTopCountries.TabIndex = 5;
            this.chartTopCountries.Text = "chart1";
            // 
            // _lblPageTitle
            // 
            this._lblPageTitle.AutoSize = true;
            this._lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this._lblPageTitle.Location = new System.Drawing.Point(28, 24);
            this._lblPageTitle.Name = "_lblPageTitle";
            this._lblPageTitle.Size = new System.Drawing.Size(315, 41);
            this._lblPageTitle.TabIndex = 6;
            this._lblPageTitle.Text = "Job Market Overview";
            // 
            // _lblPageSubtitle
            // 
            this._lblPageSubtitle.AutoSize = true;
            this._lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this._lblPageSubtitle.Location = new System.Drawing.Point(31, 62);
            this._lblPageSubtitle.Name = "_lblPageSubtitle";
            this._lblPageSubtitle.Size = new System.Drawing.Size(591, 23);
            this._lblPageSubtitle.TabIndex = 7;
            this._lblPageSubtitle.Text = "Country distribution, hiring concentration, and most requested skills";
            // 
            // _btnRefreshJobs
            // 
            this._btnRefreshJobs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnRefreshJobs.Location = new System.Drawing.Point(1180, 30);
            this._btnRefreshJobs.Name = "_btnRefreshJobs";
            this._btnRefreshJobs.Size = new System.Drawing.Size(100, 34);
            this._btnRefreshJobs.TabIndex = 8;
            this._btnRefreshJobs.Text = "Refresh";
            this._btnRefreshJobs.UseVisualStyleBackColor = true;
            // 
            // _chartTopSkills
            // 
            this._chartTopSkills.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Right)));
            chartArea3.Name = "ChartArea1";
            this._chartTopSkills.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this._chartTopSkills.Legends.Add(legend3);
            this._chartTopSkills.Location = new System.Drawing.Point(910, 238);
            this._chartTopSkills.Name = "_chartTopSkills";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this._chartTopSkills.Series.Add(series3);
            this._chartTopSkills.Size = new System.Drawing.Size(390, 430);
            this._chartTopSkills.TabIndex = 9;
            this._chartTopSkills.Text = "chartTopSkills";
            // 
            // JobsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.ClientSize = new System.Drawing.Size(1352, 737);
            this.Controls.Add(this._chartTopSkills);
            this.Controls.Add(this._btnRefreshJobs);
            this.Controls.Add(this._lblPageSubtitle);
            this.Controls.Add(this._lblPageTitle);
            this.Controls.Add(this.chartTopCountries);
            this.Controls.Add(this.chartCountryPie);
            this.Controls.Add(this.pnlMostActive);
            this.Controls.Add(this.pnlTotalCountries);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pnlTopCountry);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "JobsForm";
            this.Text = "JobsForm";
            this.pnlTopCountry.ResumeLayout(false);
            this.pnlTopCountry.PerformLayout();
            this.pnlTotalCountries.ResumeLayout(false);
            this.pnlTotalCountries.PerformLayout();
            this.pnlMostActive.ResumeLayout(false);
            this.pnlMostActive.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartCountryPie)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopCountries)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._chartTopSkills)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTopCountry;
        private System.Windows.Forms.Label lblTopCountry;
        private System.Windows.Forms.Label lblTopCountryTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlTotalCountries;
        private System.Windows.Forms.Label lblTotalCountries;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlMostActive;
        private System.Windows.Forms.Label lblMostActiveCountry;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCountryPie;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopCountries;
        private System.Windows.Forms.Label _lblPageTitle;
        private System.Windows.Forms.Label _lblPageSubtitle;
        private System.Windows.Forms.Button _btnRefreshJobs;
        private System.Windows.Forms.DataVisualization.Charting.Chart _chartTopSkills;
    }
}