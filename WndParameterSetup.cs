using System;
using System.Globalization;
using System.Windows.Forms;

namespace OTA
{
    public partial class WndParameterSetup : Form
    {
        public WndParameterSetup()
        {
            InitializeComponent();
        }
        private void WndStepVolumeConfig_Load(object sender, EventArgs e)
        {
            try
            {
                double fillRate = double.Parse(Properties.Settings.Default.DosimatFillingSpeed, CultureInfo.InvariantCulture);
                double purgingWaitTime = int.Parse(Properties.Settings.Default.PurgingWaitTime, CultureInfo.InvariantCulture);
                string folder = Properties.Settings.Default.FilePath;
                if (!string.IsNullOrWhiteSpace(folder))
                {
                    string dir = System.IO.Path.GetDirectoryName(folder);
                    if (!string.IsNullOrEmpty(dir) && !System.IO.Directory.Exists(dir))
                    {
                        System.IO.Directory.CreateDirectory(dir);
                    }
                }
                ctlDosimatFillingSpeed.Value = ClampToNumericUpDown(fillRate, ctlDosimatFillingSpeed);
                ctlWaitTime.Value = ClampToNumericUpDown(purgingWaitTime, ctlWaitTime);
                textFilePath.Text = folder;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading configuration: " + ex.Message);
            }
        }
        private decimal ClampToNumericUpDown(double value, NumericUpDown control)
        {
            return (decimal)Math.Min(Math.Max(value, (double)control.Minimum), (double)control.Maximum);
        }
        private void stepVolumeCancelBtn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        private void btnFilePath_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                string currentPath = textFilePath.Text;
                try
                {
                    if (!string.IsNullOrWhiteSpace(currentPath) && System.IO.Directory.Exists(currentPath))
                    {
                        folderDialog.SelectedPath = currentPath;
                    }
                }
                catch { /* Ignore errors in path parsing */ }

                folderDialog.Description = "Select folder to save files";
                folderDialog.ShowNewFolderButton = true;

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    textFilePath.Text = folderDialog.SelectedPath;
                }
            }
        }
        private void stepVolumeSetBtn_Click(object sender, EventArgs e)
        {
            string folderPath = textFilePath.Text;
            if (string.IsNullOrWhiteSpace(folderPath))
            {
                MessageBox.Show("Please select a valid folder path.", "Missing Path", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!System.IO.Directory.Exists(folderPath))
            {
                try
                {
                    System.IO.Directory.CreateDirectory(folderPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to create the directory:\n" + ex.Message, "Directory Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            Properties.Settings.Default.DosimatFillingSpeed = ctlDosimatFillingSpeed.Value.ToString(CultureInfo.InvariantCulture);
            Properties.Settings.Default.PurgingWaitTime = ctlWaitTime.Value.ToString(CultureInfo.InvariantCulture);
            Properties.Settings.Default.FilePath = textFilePath.Text;
            Properties.Settings.Default.Save();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

    }
}
