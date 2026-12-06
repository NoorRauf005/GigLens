using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GiglensApp
{
    public partial class SettingsForm : Form
    {
        private DatabaseHelper _db = new DatabaseHelper();

        public SettingsForm()
        {
            InitializeComponent();
            LoadSettingsInfo();
            ThemeManager.ApplyTheme(this);
        }

        private void LoadSettingsInfo()
        {
            lblConnectionValue.Text = _db.GetConnectionSummary();
            lblVersionValue.Text = Application.ProductVersion;
            lblFrameworkValue.Text = ".NET Framework 4.7.2";
            lblLastChecked.Text = "Not checked yet";
            lblDbStatus.Text = "Unknown";
            lblDbStatus.ForeColor = Color.Goldenrod;
            UpdateThemeLabel();
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            string message;
            bool isConnected = _db.TestConnection(out message);

            lblDbStatus.Text = isConnected ? "Connected" : "Not Connected";
            lblDbStatus.ForeColor = isConnected ? Color.LightGreen : Color.IndianRed;
            lblLastChecked.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            UpdateThemeLabel();

            MessageBox.Show(message, "Database Connection",
                MessageBoxButtons.OK,
                isConnected ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        private void btnApplyDarkTheme_Click(object sender, EventArgs e)
        {
            ThemeManager.SetTheme(AppTheme.Dark);
            UpdateThemeLabel();
        }

        private void btnApplyLightTheme_Click(object sender, EventArgs e)
        {
            ThemeManager.SetTheme(AppTheme.Light);
            UpdateThemeLabel();
        }

        private void btnRefreshInfo_Click(object sender, EventArgs e)
        {
            LoadSettingsInfo();
        }

        private void UpdateThemeLabel()
        {
            lblThemeValue.Text = ThemeManager.CurrentTheme.ToString();
            lblDbStatus.ForeColor =
                lblDbStatus.Text == "Connected" ? Color.ForestGreen :
                lblDbStatus.Text == "Not Connected" ? Color.IndianRed :
                Color.Goldenrod;
        }
    }
}
