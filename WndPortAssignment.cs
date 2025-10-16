using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OTA
{
    public partial class WndPortAssignment : Form
    {
        public WndPortAssignment()
        {
            InitializeComponent();
        }
        private void WndPortAssignment_Load(object sender, EventArgs e)
        {
            String pHmeterPort = Properties.Settings.Default.pHmeterPort;
            String relayBoardPort = Properties.Settings.Default.RelayBoardPort;
            String acidDosPort = Properties.Settings.Default.TADosPort;
            String baseDosPort = Properties.Settings.Default.OTADosPort;

            string[] ports = System.IO.Ports.SerialPort.GetPortNames();
            cbxAcidDosimatPort.Items.Clear();
            cbxPHmeterPort.Items.Clear();
            foreach (string port in ports)
            {
                cbxPHmeterPort.Items.Add(port);
                cbxRelayBoardPort.Items.Add(port);
                cbxAcidDosimatPort.Items.Add(port);
                cbxBaseDosimatPort.Items.Add(port);
            }
            if (!string.IsNullOrEmpty(pHmeterPort) && cbxPHmeterPort.Items.Contains(pHmeterPort))
            {
                cbxPHmeterPort.SelectedItem = pHmeterPort;
            }
            if (!string.IsNullOrEmpty(relayBoardPort) && cbxRelayBoardPort.Items.Contains(relayBoardPort))
            {
                cbxRelayBoardPort.SelectedItem = relayBoardPort;
            }
            if (!string.IsNullOrEmpty(acidDosPort) && cbxAcidDosimatPort.Items.Contains(acidDosPort))
            {
                cbxAcidDosimatPort.SelectedItem = acidDosPort;
            }
            if (!string.IsNullOrEmpty(baseDosPort) && cbxBaseDosimatPort.Items.Contains(baseDosPort))
            {
                cbxBaseDosimatPort.SelectedItem = baseDosPort;
            }
        }
        private void PopulatePorts(ComboBox comboBox)
        {
            string[] ports = System.IO.Ports.SerialPort.GetPortNames();
            comboBox.Items.Clear();
            comboBox.Items.AddRange(ports);
        }
        private void cbxPhmeterPort_DropDown(object sender, EventArgs e) => PopulatePorts(cbxPHmeterPort);
        private void cbxRelayBoardPort_DropDown(object sender, EventArgs e) => PopulatePorts(cbxRelayBoardPort);
        private void cbxAcidDosimatPort_DropDown(object sender, EventArgs e) => PopulatePorts(cbxAcidDosimatPort);
        private void cbxBaseDosimatPort_DropDown(object sender, EventArgs e) => PopulatePorts(cbxBaseDosimatPort);
        private bool HasDuplicatePorts()
        {
            var comboBoxes = new[] { cbxPHmeterPort, cbxRelayBoardPort, cbxAcidDosimatPort, cbxBaseDosimatPort };
            var ports = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var cbx in comboBoxes)
            {
                if (cbx.SelectedItem == null)
                {
                    MessageBox.Show("Please select all ports.");
                    return false;
                }
                if (!ports.Add(cbx.SelectedItem.ToString().Trim()))
                {
                    MessageBox.Show("Some ports are duplicated!");
                    return false;
                }
            }
            return true;
        }
        private void saveComports()
        {
            String pHmeterPort = cbxPHmeterPort.SelectedItem.ToString().Trim();
            String relayBoardPort = cbxRelayBoardPort.SelectedItem.ToString().Trim();
            String acidDosPort = cbxAcidDosimatPort.SelectedItem.ToString().Trim();
            String baseDosPort = cbxBaseDosimatPort.SelectedItem.ToString().Trim();

            Properties.Settings.Default.pHmeterPort = pHmeterPort;
            Properties.Settings.Default.RelayBoardPort = relayBoardPort;
            Properties.Settings.Default.TADosPort = acidDosPort;
            Properties.Settings.Default.OTADosPort = baseDosPort;
            Properties.Settings.Default.Save();
        }
        private void btnPortAssignmentOK_Click(object sender, EventArgs e)
        {
            //Check that every device has an assigned port
            if (HasDuplicatePorts())
            {
                saveComports();
                //Update WndMain's device objects with the new ports
                this.DialogResult = DialogResult.OK;
                Close();
            }            
        }
        private void btnPortAssignmentCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

