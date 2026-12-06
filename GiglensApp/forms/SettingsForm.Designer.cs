namespace GiglensApp
{
    partial class SettingsForm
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlDatabase = new System.Windows.Forms.Panel();
            this.lblLastChecked = new System.Windows.Forms.Label();
            this.lblLastCheckedTitle = new System.Windows.Forms.Label();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.lblDbStatusTitle = new System.Windows.Forms.Label();
            this.lblConnectionValue = new System.Windows.Forms.Label();
            this.lblConnectionTitle = new System.Windows.Forms.Label();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.lblDatabaseTitle = new System.Windows.Forms.Label();
            this.pnlAppearance = new System.Windows.Forms.Panel();
            this.btnApplyDarkTheme = new System.Windows.Forms.Button();
            this.btnApplyLightTheme = new System.Windows.Forms.Button();
            this.lblThemeValue = new System.Windows.Forms.Label();
            this.lblThemeTitle = new System.Windows.Forms.Label();
            this.lblAppearanceTitle = new System.Windows.Forms.Label();
            this.pnlAbout = new System.Windows.Forms.Panel();
            this.btnRefreshInfo = new System.Windows.Forms.Button();
            this.lblFrameworkValue = new System.Windows.Forms.Label();
            this.lblFrameworkTitle = new System.Windows.Forms.Label();
            this.lblVersionValue = new System.Windows.Forms.Label();
            this.lblVersionTitle = new System.Windows.Forms.Label();
            this.lblAboutTitle = new System.Windows.Forms.Label();
            this.pnlDatabase.SuspendLayout();
            this.pnlAppearance.SuspendLayout();
            this.pnlAbout.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(122, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Settings";
            // 
            // pnlDatabase
            // 
            this.pnlDatabase.Controls.Add(this.lblLastChecked);
            this.pnlDatabase.Controls.Add(this.lblLastCheckedTitle);
            this.pnlDatabase.Controls.Add(this.lblDbStatus);
            this.pnlDatabase.Controls.Add(this.lblDbStatusTitle);
            this.pnlDatabase.Controls.Add(this.lblConnectionValue);
            this.pnlDatabase.Controls.Add(this.lblConnectionTitle);
            this.pnlDatabase.Controls.Add(this.btnTestConnection);
            this.pnlDatabase.Controls.Add(this.lblDatabaseTitle);
            this.pnlDatabase.Location = new System.Drawing.Point(31, 82);
            this.pnlDatabase.Name = "pnlDatabase";
            this.pnlDatabase.Size = new System.Drawing.Size(738, 142);
            this.pnlDatabase.TabIndex = 1;
            // 
            // lblLastChecked
            // 
            this.lblLastChecked.AutoSize = true;
            this.lblLastChecked.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLastChecked.ForeColor = System.Drawing.Color.White;
            this.lblLastChecked.Location = new System.Drawing.Point(151, 99);
            this.lblLastChecked.Name = "lblLastChecked";
            this.lblLastChecked.Size = new System.Drawing.Size(111, 19);
            this.lblLastChecked.TabIndex = 7;
            this.lblLastChecked.Text = "Not checked yet";
            // 
            // lblLastCheckedTitle
            // 
            this.lblLastCheckedTitle.AutoSize = true;
            this.lblLastCheckedTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLastCheckedTitle.ForeColor = System.Drawing.Color.White;
            this.lblLastCheckedTitle.Location = new System.Drawing.Point(18, 99);
            this.lblLastCheckedTitle.Name = "lblLastCheckedTitle";
            this.lblLastCheckedTitle.Size = new System.Drawing.Size(103, 19);
            this.lblLastCheckedTitle.TabIndex = 6;
            this.lblLastCheckedTitle.Text = "Last Checked:";
            // 
            // lblDbStatus
            // 
            this.lblDbStatus.AutoSize = true;
            this.lblDbStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDbStatus.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblDbStatus.Location = new System.Drawing.Point(151, 70);
            this.lblDbStatus.Name = "lblDbStatus";
            this.lblDbStatus.Size = new System.Drawing.Size(71, 19);
            this.lblDbStatus.TabIndex = 5;
            this.lblDbStatus.Text = "Unknown";
            // 
            // lblDbStatusTitle
            // 
            this.lblDbStatusTitle.AutoSize = true;
            this.lblDbStatusTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDbStatusTitle.ForeColor = System.Drawing.Color.White;
            this.lblDbStatusTitle.Location = new System.Drawing.Point(18, 70);
            this.lblDbStatusTitle.Name = "lblDbStatusTitle";
            this.lblDbStatusTitle.Size = new System.Drawing.Size(55, 19);
            this.lblDbStatusTitle.TabIndex = 4;
            this.lblDbStatusTitle.Text = "Status:";
            // 
            // lblConnectionValue
            // 
            this.lblConnectionValue.AutoEllipsis = true;
            this.lblConnectionValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblConnectionValue.ForeColor = System.Drawing.Color.White;
            this.lblConnectionValue.Location = new System.Drawing.Point(151, 42);
            this.lblConnectionValue.Name = "lblConnectionValue";
            this.lblConnectionValue.Size = new System.Drawing.Size(407, 19);
            this.lblConnectionValue.TabIndex = 3;
            this.lblConnectionValue.Text = "Server: localhost | Database: GiglensDB | Windows Auth: True";
            // 
            // lblConnectionTitle
            // 
            this.lblConnectionTitle.AutoSize = true;
            this.lblConnectionTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblConnectionTitle.ForeColor = System.Drawing.Color.White;
            this.lblConnectionTitle.Location = new System.Drawing.Point(18, 42);
            this.lblConnectionTitle.Name = "lblConnectionTitle";
            this.lblConnectionTitle.Size = new System.Drawing.Size(89, 19);
            this.lblConnectionTitle.TabIndex = 2;
            this.lblConnectionTitle.Text = "Connection:";
            // 
            // btnTestConnection
            // 
            this.btnTestConnection.Location = new System.Drawing.Point(577, 42);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(139, 36);
            this.btnTestConnection.TabIndex = 1;
            this.btnTestConnection.Text = "Test Connection";
            this.btnTestConnection.UseVisualStyleBackColor = true;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
            // 
            // lblDatabaseTitle
            // 
            this.lblDatabaseTitle.AutoSize = true;
            this.lblDatabaseTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDatabaseTitle.ForeColor = System.Drawing.Color.White;
            this.lblDatabaseTitle.Location = new System.Drawing.Point(17, 12);
            this.lblDatabaseTitle.Name = "lblDatabaseTitle";
            this.lblDatabaseTitle.Size = new System.Drawing.Size(89, 25);
            this.lblDatabaseTitle.TabIndex = 0;
            this.lblDatabaseTitle.Text = "Database";
            // 
            // pnlAppearance
            // 
            this.pnlAppearance.Controls.Add(this.btnApplyLightTheme);
            this.pnlAppearance.Controls.Add(this.btnApplyDarkTheme);
            this.pnlAppearance.Controls.Add(this.lblThemeValue);
            this.pnlAppearance.Controls.Add(this.lblThemeTitle);
            this.pnlAppearance.Controls.Add(this.lblAppearanceTitle);
            this.pnlAppearance.Location = new System.Drawing.Point(31, 244);
            this.pnlAppearance.Name = "pnlAppearance";
            this.pnlAppearance.Size = new System.Drawing.Size(356, 141);
            this.pnlAppearance.TabIndex = 2;
            // 
            // btnApplyDarkTheme
            // 
            this.btnApplyDarkTheme.Location = new System.Drawing.Point(22, 84);
            this.btnApplyDarkTheme.Name = "btnApplyDarkTheme";
            this.btnApplyDarkTheme.Size = new System.Drawing.Size(123, 36);
            this.btnApplyDarkTheme.TabIndex = 3;
            this.btnApplyDarkTheme.Text = "Dark Theme";
            this.btnApplyDarkTheme.UseVisualStyleBackColor = true;
            this.btnApplyDarkTheme.Click += new System.EventHandler(this.btnApplyDarkTheme_Click);
            // 
            // btnApplyLightTheme
            // 
            this.btnApplyLightTheme.Location = new System.Drawing.Point(165, 84);
            this.btnApplyLightTheme.Name = "btnApplyLightTheme";
            this.btnApplyLightTheme.Size = new System.Drawing.Size(123, 36);
            this.btnApplyLightTheme.TabIndex = 4;
            this.btnApplyLightTheme.Text = "Light Theme";
            this.btnApplyLightTheme.UseVisualStyleBackColor = true;
            this.btnApplyLightTheme.Click += new System.EventHandler(this.btnApplyLightTheme_Click);
            // 
            // lblThemeValue
            // 
            this.lblThemeValue.AutoSize = true;
            this.lblThemeValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblThemeValue.ForeColor = System.Drawing.Color.White;
            this.lblThemeValue.Location = new System.Drawing.Point(93, 47);
            this.lblThemeValue.Name = "lblThemeValue";
            this.lblThemeValue.Size = new System.Drawing.Size(40, 19);
            this.lblThemeValue.TabIndex = 2;
            this.lblThemeValue.Text = "Dark";
            // 
            // lblThemeTitle
            // 
            this.lblThemeTitle.AutoSize = true;
            this.lblThemeTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblThemeTitle.ForeColor = System.Drawing.Color.White;
            this.lblThemeTitle.Location = new System.Drawing.Point(18, 47);
            this.lblThemeTitle.Name = "lblThemeTitle";
            this.lblThemeTitle.Size = new System.Drawing.Size(57, 19);
            this.lblThemeTitle.TabIndex = 1;
            this.lblThemeTitle.Text = "Theme:";
            // 
            // lblAppearanceTitle
            // 
            this.lblAppearanceTitle.AutoSize = true;
            this.lblAppearanceTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblAppearanceTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppearanceTitle.Location = new System.Drawing.Point(17, 12);
            this.lblAppearanceTitle.Name = "lblAppearanceTitle";
            this.lblAppearanceTitle.Size = new System.Drawing.Size(111, 25);
            this.lblAppearanceTitle.TabIndex = 0;
            this.lblAppearanceTitle.Text = "Appearance";
            // 
            // pnlAbout
            // 
            this.pnlAbout.Controls.Add(this.btnRefreshInfo);
            this.pnlAbout.Controls.Add(this.lblFrameworkValue);
            this.pnlAbout.Controls.Add(this.lblFrameworkTitle);
            this.pnlAbout.Controls.Add(this.lblVersionValue);
            this.pnlAbout.Controls.Add(this.lblVersionTitle);
            this.pnlAbout.Controls.Add(this.lblAboutTitle);
            this.pnlAbout.Location = new System.Drawing.Point(413, 244);
            this.pnlAbout.Name = "pnlAbout";
            this.pnlAbout.Size = new System.Drawing.Size(356, 141);
            this.pnlAbout.TabIndex = 3;
            // 
            // btnRefreshInfo
            // 
            this.btnRefreshInfo.Location = new System.Drawing.Point(22, 84);
            this.btnRefreshInfo.Name = "btnRefreshInfo";
            this.btnRefreshInfo.Size = new System.Drawing.Size(120, 36);
            this.btnRefreshInfo.TabIndex = 5;
            this.btnRefreshInfo.Text = "Refresh Info";
            this.btnRefreshInfo.UseVisualStyleBackColor = true;
            this.btnRefreshInfo.Click += new System.EventHandler(this.btnRefreshInfo_Click);
            // 
            // lblFrameworkValue
            // 
            this.lblFrameworkValue.AutoSize = true;
            this.lblFrameworkValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFrameworkValue.ForeColor = System.Drawing.Color.White;
            this.lblFrameworkValue.Location = new System.Drawing.Point(119, 65);
            this.lblFrameworkValue.Name = "lblFrameworkValue";
            this.lblFrameworkValue.Size = new System.Drawing.Size(138, 19);
            this.lblFrameworkValue.TabIndex = 4;
            this.lblFrameworkValue.Text = ".NET Framework 4.7.2";
            // 
            // lblFrameworkTitle
            // 
            this.lblFrameworkTitle.AutoSize = true;
            this.lblFrameworkTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFrameworkTitle.ForeColor = System.Drawing.Color.White;
            this.lblFrameworkTitle.Location = new System.Drawing.Point(18, 65);
            this.lblFrameworkTitle.Name = "lblFrameworkTitle";
            this.lblFrameworkTitle.Size = new System.Drawing.Size(88, 19);
            this.lblFrameworkTitle.TabIndex = 3;
            this.lblFrameworkTitle.Text = "Framework:";
            // 
            // lblVersionValue
            // 
            this.lblVersionValue.AutoSize = true;
            this.lblVersionValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVersionValue.ForeColor = System.Drawing.Color.White;
            this.lblVersionValue.Location = new System.Drawing.Point(119, 39);
            this.lblVersionValue.Name = "lblVersionValue";
            this.lblVersionValue.Size = new System.Drawing.Size(49, 19);
            this.lblVersionValue.TabIndex = 2;
            this.lblVersionValue.Text = "1.0.0.0";
            // 
            // lblVersionTitle
            // 
            this.lblVersionTitle.AutoSize = true;
            this.lblVersionTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblVersionTitle.ForeColor = System.Drawing.Color.White;
            this.lblVersionTitle.Location = new System.Drawing.Point(18, 39);
            this.lblVersionTitle.Name = "lblVersionTitle";
            this.lblVersionTitle.Size = new System.Drawing.Size(62, 19);
            this.lblVersionTitle.TabIndex = 1;
            this.lblVersionTitle.Text = "Version:";
            // 
            // lblAboutTitle
            // 
            this.lblAboutTitle.AutoSize = true;
            this.lblAboutTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblAboutTitle.ForeColor = System.Drawing.Color.White;
            this.lblAboutTitle.Location = new System.Drawing.Point(17, 12);
            this.lblAboutTitle.Name = "lblAboutTitle";
            this.lblAboutTitle.Size = new System.Drawing.Size(62, 25);
            this.lblAboutTitle.TabIndex = 0;
            this.lblAboutTitle.Text = "About";
            // 
            // SettingsForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlAbout);
            this.Controls.Add(this.pnlAppearance);
            this.Controls.Add(this.pnlDatabase);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "SettingsForm";
            this.Text = "SettingsForm";
            this.pnlDatabase.ResumeLayout(false);
            this.pnlDatabase.PerformLayout();
            this.pnlAppearance.ResumeLayout(false);
            this.pnlAppearance.PerformLayout();
            this.pnlAbout.ResumeLayout(false);
            this.pnlAbout.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlDatabase;
        private System.Windows.Forms.Label lblDatabaseTitle;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.Label lblConnectionValue;
        private System.Windows.Forms.Label lblConnectionTitle;
        private System.Windows.Forms.Label lblDbStatus;
        private System.Windows.Forms.Label lblDbStatusTitle;
        private System.Windows.Forms.Label lblLastChecked;
        private System.Windows.Forms.Label lblLastCheckedTitle;
        private System.Windows.Forms.Panel pnlAppearance;
        private System.Windows.Forms.Label lblAppearanceTitle;
        private System.Windows.Forms.Button btnApplyDarkTheme;
        private System.Windows.Forms.Button btnApplyLightTheme;
        private System.Windows.Forms.Label lblThemeValue;
        private System.Windows.Forms.Label lblThemeTitle;
        private System.Windows.Forms.Panel pnlAbout;
        private System.Windows.Forms.Label lblAboutTitle;
        private System.Windows.Forms.Button btnRefreshInfo;
        private System.Windows.Forms.Label lblFrameworkValue;
        private System.Windows.Forms.Label lblFrameworkTitle;
        private System.Windows.Forms.Label lblVersionValue;
        private System.Windows.Forms.Label lblVersionTitle;
    }
}
