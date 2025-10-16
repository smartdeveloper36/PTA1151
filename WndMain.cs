using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading;
using System.Windows.Forms.DataVisualization.Charting;
using System.Globalization;
using System.IO.Ports;
using System.Diagnostics;
using System.Runtime.Remoting.Messaging;
using System.Runtime.InteropServices;
using System.Net.NetworkInformation;

namespace OTA
{
    public delegate void UpdateForm(Byte[] buffer);

    public partial class WndMain : Form
    {
        private Dictionary<decimal, double> TAabsFinal = new Dictionary<decimal, double>();
        private Dictionary<decimal, double> OTAabsFinal = new Dictionary<decimal, double>();

        public delegate void RRatioChangeHandler(double rratio);
        public event RRatioChangeHandler RRatioChanged;

        private Object RRatioLock = new Object();

        ThermoOrion720A mPHmeter = null;
        private SerialPort relayBoardControl = null;
        MeasurementLogger measurementLogger = null;

        private bool changedTADosingValue = false;
        private bool changedOTADosingValue = false;
        private double currentDosingValue = 0.0;
        private double currentPHValue = 0.0;
        private double initialPHValue = 0.0;
        private double purgedPHValue = 0.0;
        private bool isPurging = false;
        private DateTime purgingtime = DateTime.Now;

        private int currentSteps = 0;
        private int purgingWaitTime = 30;

        private double sampleT = 0.0;
        private double sampleM = 0.0;
        private double salinity = 0.0;
        private double acidConc = 0.0;

        public WndMain()
        {
            InitializeComponent();
        }
        private void OnLoading(object sender, EventArgs e)
        {
            InitializeDevices();
        }
        private void InitializeDevices()
        {
            this.RRatioChanged += this.UpdateChart_Log;
            this.TADosimatSettingsPanel.ProgressChanged += new DosimatStepSettingPanel.DosimatProgressChangedHandler(TADosimatSettingsPanel_ProgressChanged);
            this.TADosimatSettingsPanel.DosingUpdate += new DosimatStepSettingPanel.DosimatUpdateHandler(TADosimatSettingsPanel_EndDosing);
            this.OTADosimatSettingsPanel.ProgressChanged += new DosimatStepSettingPanel.DosimatProgressChangedHandler(OTADosimatSettingsPanel_ProgressChanged);
            this.OTADosimatSettingsPanel.DosingUpdate += new DosimatStepSettingPanel.DosimatUpdateHandler(OTADosimatSettingsPanel_EndDosing);

            this.purgingWaitTime = int.Parse(Properties.Settings.Default.PurgingWaitTime, CultureInfo.InvariantCulture);
            //this.OpenWndPortAssignmentDlg();
            if (this.OpenDevices())
            {
                this.mPHmeter.startGetValueThread();
                this.TmrMain.Start();
                this.setStep0();
            }
            else
            {
                Application.Exit();
            }
        }
        private bool OpenDevices()
        {
            bool result = true;
            String pHmeterPort = Properties.Settings.Default.pHmeterPort;
            String relayBoardPort = Properties.Settings.Default.RelayBoardPort;
            String acidDosPort = Properties.Settings.Default.TADosPort;
            String baseDosPort = Properties.Settings.Default.OTADosPort;
            if (string.IsNullOrWhiteSpace(pHmeterPort))
            {
                MessageBox.Show("Please check the PH Meter port!", "PH Meter Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                result = false;
            }
            else if (string.IsNullOrWhiteSpace(relayBoardPort))
            {
                MessageBox.Show("Please check the Relay Borad Port!", "Relay Borad Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                result = false;
            }
            else if (string.IsNullOrWhiteSpace(acidDosPort))
            {
                MessageBox.Show("Please check the Acid Dosimat Port!", "Acid Dosimat Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                result = false;
            }
            else if (string.IsNullOrWhiteSpace(baseDosPort))
            {
                MessageBox.Show("Please check the Base Dosimat Port!", "Base Dosimat Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                result = false;
            }
            // Open PH Meter Device
            if (result)
            {
                try
                {
                    if (this.mPHmeter == null)
                    {
                        this.mPHmeter = new ThermoOrion720A(pHmeterPort);
                    }
                    this.mPHmeter.Open();
                    result = this.mPHmeter.remoteOn();// Check PH Meter
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"PH Meter Error: {ex}");
                }
                if (!result)
                {
                    MessageBox.Show("Please check the PH Meter!", "PH Meter Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            // Open Relay Board Device
            if (result)
            {
                result = ConnectRelayBoard(relayBoardPort);
                if (!result)
                {
                    MessageBox.Show("Please check the Relay Board!", "Relay Board Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            // Open Acid Dosimat Device
            if (result)
            {
                result = false;
                result = this.TADosimatSettingsPanel.openDosimat();
                if (!result)
                {
                    MessageBox.Show("Please check the Acid Dosimat!", "Acid Dosimat Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            // Open Base Dosimat Device
            if (result)
            {
                result = false;
                result = this.OTADosimatSettingsPanel.openDosimat();
                if (!result)
                {
                    MessageBox.Show("Please check the Base Dosimat!", "Base Dosimat Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            //Open PortAssignment Dialog
            if (!result)
            {
                if (OpenWndPortAssignmentDlg())
                {
                    this.OpenDevices();
                }
                else
                {
                    return false;
                }
            }
            return result;
        }
        private void CloseDevices()
        {
            this.TADosimatSettingsPanel.saveDosimatSteps();
            //this.OTADosimatSettingsPanel.saveDosimatSteps();
            this.TADosimatSettingsPanel.Disconnect();
            this.OTADosimatSettingsPanel.Disconnect();
            this.DisconnectRelayBoard();
            StopPHMeter();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.measurementLogger != null)
                this.measurementLogger.Flush();
            this.CloseDevices();
        }
        private void MainMenuConfigParameterSetup_Click(object sender, EventArgs e)
        {
            OpenWndParameterSetupDlg();
        }
        private bool OpenWndParameterSetupDlg()
        {
            WndParameterSetup StepwiseVolumeConfigDlg = new WndParameterSetup();
            if (StepwiseVolumeConfigDlg.ShowDialog() == DialogResult.OK)
            {
                this.purgingWaitTime = int.Parse(Properties.Settings.Default.PurgingWaitTime, CultureInfo.InvariantCulture);
                return true;
            }
            return false;
        }
        private void MainMenuConfigPortAssignment_Click(object sender, EventArgs e)
        {
            this.CloseDevices();
            this.OpenWndPortAssignmentDlg();
            if (!this.OpenDevices())
            {
                Application.Exit();
            }
            this.mPHmeter.startGetValueThread();
            this.TmrMain.Start();
            setStep0();
        }
        private bool OpenWndPortAssignmentDlg()
        {
            WndPortAssignment wndPortAssignment = new WndPortAssignment();
            if (wndPortAssignment.ShowDialog() == DialogResult.OK)
                return true;
            else return false;
        }
        void DefaultDosimatSettingPanel_ProgressChanged(string message)
        {
            this.setStatusMessage(message);
        }
        void TADosimatSettingsPanel_ProgressChanged(DosimatStepSettingPanel.DOSSTATUS status, string message, bool onPurging = false)
        {
            DefaultDosimatSettingPanel_ProgressChanged(message);
            if (status == DosimatStepSettingPanel.DOSSTATUS.STARTED)
            {
                this.ControlPurging(onPurging);
            }
            if (status == DosimatStepSettingPanel.DOSSTATUS.FINISHED)
            {
                this.ControlPurging(true);
                this.setStep3();
            }
        }
        void OTADosimatSettingsPanel_ProgressChanged(DosimatStepSettingPanel.DOSSTATUS status, string message, bool onPurging = false)
        {
            DefaultDosimatSettingPanel_ProgressChanged(message);
            if (status == DosimatStepSettingPanel.DOSSTATUS.FINISHED)
            {
                this.setStep4();
            }
        }
        void TADosimatSettingsPanel_EndDosing(string dosimatValue)
        {
            if (double.TryParse(dosimatValue, out double dosingValue))
            {
                this.currentDosingValue = dosingValue;
                //this.changedTADosingValue = true;
                this.HCL_pHChartControl.setChartData(this.currentDosingValue, this.currentPHValue);
                measurementLogger.AddMeasurement(this.currentPHValue, this.currentDosingValue);
            }
        }
        void OTADosimatSettingsPanel_EndDosing(string dosimatValue)
        {
            if (double.TryParse(dosimatValue, out double dosingValue))
            {
                this.currentDosingValue = dosingValue;
                //this.changedOTADosingValue = true;
                this.NaOH_pHChartControl.setChartData(this.currentDosingValue, this.currentPHValue);
                measurementLogger.AddMeasurement(this.currentPHValue, this.currentDosingValue);
            }
        }
        void UpdateChart_Log(double pHValue)
        {
            if (Double.IsNaN(pHValue))
            {
                return;
            }
            this.toolStripPHValue.Text = pHValue.ToString();

            //if (this.changedTADosingValue == true)
            //{
            //    this.changedTADosingValue = false;
            //    this.HCL_pHChartControl.setChartData(this.currentDosingValue, this.currentPHValue);
            //    measurementLogger.AddMeasurement(this.currentPHValue, this.currentDosingValue);
            //}
            //else if (this.changedOTADosingValue == true)
            //{
            //    this.changedOTADosingValue = false;
            //    this.NaOH_pHChartControl.setChartData(this.currentDosingValue, this.currentPHValue);
            //    measurementLogger.AddMeasurement(this.currentPHValue, this.currentDosingValue);
            //}
        }
        private void setStatusMessage(String message)
        {
            this.toolStripStatusLabel.Text = message;
        }
        private void setCurrentStep(string step)
        {
            this.toolStripStepLabel.Text = step;
        }
        private void TmrMain_Tick(object sender, EventArgs e)
        {
            this.currentPHValue = mPHmeter.GetValue();

            lock (this.RRatioLock)
            {
                this.RRatioChanged?.Invoke(this.currentPHValue);
            }
        }
        private void updateInitialmVBox(double pHValue)
        {
            if (Double.IsNaN(pHValue))
            {
                return;
            }
            this.textInitialmV.Text = pHValue.ToString();
        }
        private void newSampleButton_Click(object sender, EventArgs e)
        {
            string folderPath = Properties.Settings.Default.FilePath;
            if (string.IsNullOrWhiteSpace(folderPath) || !System.IO.Directory.Exists(folderPath))
            {
                WndParameterSetup StepwiseVolumeConfigDlg = new WndParameterSetup();
                if (StepwiseVolumeConfigDlg.ShowDialog() == DialogResult.OK)
                {
                    folderPath = Properties.Settings.Default.FilePath;
                }
                else
                    return;
            }
            string sampleID = textSampleID.Text;
            string bottleID = textBottleID.Text;
            if (string.IsNullOrWhiteSpace(sampleID))
            {
                MessageBox.Show("Sample ID is required.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(bottleID))
            {
                MessageBox.Show("Bottle ID is required.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(textSampleT.Text, out double sampleTemp))
            {
                MessageBox.Show("Invalid sample temperature.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!double.TryParse(textSampleM.Text, out double sampleMass))
            {
                MessageBox.Show("Invalid sample mass.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!double.TryParse(textSalinity.Text, out double sampleSalinity))
            {
                MessageBox.Show("Invalid salinity value.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!double.TryParse(textAcidConc.Text, out double acidConcentration))
            {
                MessageBox.Show("Invalid acid concentration.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string filePath = System.IO.Path.Combine(folderPath, $"{sampleID}[{bottleID}].csv");
            if (System.IO.File.Exists(filePath))
            {
                DialogResult result = MessageBox.Show(
                    $"The file \"{filePath}\" already exists.\nDo you want to overwrite it?",
                    "Confirm Overwrite",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result != DialogResult.Yes)
                {
                    return;
                }
                System.IO.File.WriteAllText(filePath, string.Empty);
            }
            this.sampleT = sampleTemp;
            this.sampleM = sampleMass;
            this.salinity = sampleSalinity;
            this.acidConc = acidConcentration;

            if (measurementLogger != null)
                this.measurementLogger.Flush();
            measurementLogger = new MeasurementLogger(filePath);
            measurementLogger.InsertHeader($"Sample Temperature, {sampleTemp}");
            measurementLogger.InsertHeader($"Sample Mass, {sampleMass}");
            measurementLogger.InsertHeader($"Salinity, {sampleSalinity}");
            measurementLogger.InsertHeader($"Acid Concentration, {acidConcentration}");
            measurementLogger.InsertHeader($" ");
            this.setStep0();
            this.setStep1();                                    // Goto Step1
        }
        private void StopPHMeter()
        {
            try
            {
                if (TmrMain.Enabled)
                {
                    TmrMain.Stop();
                }
                if (mPHmeter != null)
                {
                    this.mPHmeter.Close();
                    this.mPHmeter = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Warning!");
            }
            MainMenuConfigPortAssginment.Enabled = true;    // Port Menu Enable
            MainMenuConfigParameterSetup.Enabled = true;    // Parameter Menu Enable
        }
        private bool ConnectRelayBoard(String relayBoardPort)
        {
            try
            {
                if (this.relayBoardControl == null)
                {
                    this.relayBoardControl = new SerialPort(relayBoardPort, 9600, Parity.Even, 7, StopBits.One);
                    this.relayBoardControl.ReadTimeout = 1000;
                    this.relayBoardControl.RtsEnable = true;
                    this.relayBoardControl.DtrEnable = true;
                }
                if (!this.relayBoardControl.IsOpen)
                {
                    this.relayBoardControl.Open();
                }
                this.relayBoardControl.Write(new byte[] { 0x27 }, 0, 1);
                int timeout_count = 0;
                int response = this.relayBoardControl.ReadByte();
                while (response != 0x52 && timeout_count <= 5)
                {
                    Thread.Sleep(300);
                    response = this.relayBoardControl.ReadByte();
                    timeout_count++;
                }
                if (response == 0x52)
                {
                    this.relayBoardControl.Write(new byte[] { 0x51 }, 0, 1);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                DisconnectRelayBoard();
                Console.WriteLine($"Relay Board Error: {ex}");
                //MessageBox.Show("Please check the Relay Board!\n" + ex.Message, "Relay Board Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private bool DisconnectRelayBoard()
        {
            try
            {
                if (this.relayBoardControl != null && this.relayBoardControl.IsOpen)
                {
                    this.relayBoardControl.Write(new byte[] { 0x51 }, 0, 1);
                    this.relayBoardControl.Close();
                    this.relayBoardControl = null;
                    if (this.isPurging)
                        this.measurementLogger.InsertStatus("Purging Stop");
                    this.isPurging = false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error [DisconnectRelayBoard]: {ex}");
                return false;
            }
            return true;
        }
        private bool ControlPurging(bool onPurging = true)
        {
            try
            {
                if (this.relayBoardControl != null && this.relayBoardControl.IsOpen)
                {
                    if (onPurging)
                    {
                        this.relayBoardControl.Write(new byte[] { 0x31 }, 0, 1);
                        this.isPurging = true;
                        this.toolStripPurgingStatus.Text = "On";
                    }
                    else
                    {
                        this.relayBoardControl.Write(new byte[] { 0x51 }, 0, 1);
                        this.isPurging = false;
                        this.toolStripPurgingStatus.Text = "Off";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error [ControlPurging]: {ex}");
                return false;
            }
            return true;
        }
        private void setStep0()
        {

            this.MainMenuConfigPortAssginment.Enabled = true;   // Port Menu Enable
            this.MainMenuConfigParameterSetup.Enabled = true;   // Parameter Menu Enable

            this.groupBoxInitialmV.Enabled = false;
            this.TADosimatSettingsPanel.setEnabled(false);
            this.OTADosimatSettingsPanel.setEnabled(false);

            this.currentSteps = 0;

            this.RRatioChanged -= this.updateInitialmVBox;      // set Update Event
            this.RRatioChanged -= this.TADosimatSettingsPanel.RRatioChangedHandler;
            this.RRatioChanged -= this.OTADosimatSettingsPanel.RRatioChangedHandler;

            this.setCurrentStep("Initial Step: ");
            this.setStatusMessage("Click the New Sample button!");
        }
        private void setStep1()
        {
            this.currentSteps = 1;

            this.RRatioChanged -= this.updateInitialmVBox;      // set Update Event
            this.RRatioChanged += this.updateInitialmVBox;      // set Update Event

            this.MainMenuConfigPortAssginment.Enabled = false;  // Port Menu Disable
            this.MainMenuConfigParameterSetup.Enabled = false;  // Parameter Menu Disable
            this.groupBoxInitialmV.Enabled = true;              // Step1 Enable

            this.TADosimatSettingsPanel.resetPanel();           // TA Dosimat Reset
            this.OTADosimatSettingsPanel.resetPanel();          // OTA Dosimat Reset
            this.HCL_pHChartControl.initData();                 // Acid Chart Reset
            this.NaOH_pHChartControl.initData();                // Base Chart Reset

            this.setCurrentStep("Step 1: ");
        }
        private void buttonCaptureInitialmV_Click(object sender, EventArgs e)
        {
            setStep2();
        }
        private void setStep2()
        {
            try
            {
                this.currentSteps = 2;
                this.initialPHValue = this.currentPHValue;
                this.groupBoxInitialmV.Enabled = false;             // Step1 Disable

                this.measurementLogger.InsertStatus($"Initial pH: {this.initialPHValue}");
                this.RRatioChanged -= this.updateInitialmVBox;      // delete Update Event
                this.RRatioChanged -= this.TADosimatSettingsPanel.RRatioChangedHandler;
                this.RRatioChanged += this.TADosimatSettingsPanel.RRatioChangedHandler;

                this.measurementLogger.InsertStatus($"TA Dosing Start");
                //this.measurementLogger.InsertHeader("PH(mV),Volume(ml),Timestamp");
                if (this.TADosimatSettingsPanel.loadSettings(this.initialPHValue, 0))
                {
                    //this.TADosimatSettingsPanel_EndDosing(this.TADosimatSettingsPanel.getDosimatVolume());
                    this.HCL_pHChartControl.setChartData(0, this.currentPHValue);
                    measurementLogger.AddMeasurement(this.currentPHValue, 0);
                    this.TADosimatSettingsPanel.setEnabled(true);        // Step2 Enable
                    this.setCurrentStep("Step 2: ");
                }
                else
                {
                    this.setStatusMessage("TA dosing completed for target");
                    this.ControlPurging(true);
                    this.setStep3();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Warning [setStep2]!");
            }
        }
        private void setStep3()
        {
            try
            {
                this.currentSteps = 3;
                this.purgedPHValue = this.currentPHValue;

                this.RRatioChanged -= this.TADosimatSettingsPanel.RRatioChangedHandler;

                this.measurementLogger.TitratorTACalc(this.sampleM, this.sampleT, this.salinity, this.acidConc);
                this.measurementLogger.Flush(true);
                this.measurementLogger.InsertStatus($"Purged pH: {purgedPHValue}");

                this.RRatioChanged -= this.OTADosimatSettingsPanel.RRatioChangedHandler;
                this.RRatioChanged += this.OTADosimatSettingsPanel.RRatioChangedHandler;

                this.measurementLogger.InsertStatus($"OTA Dosing Start");
                //this.measurementLogger.InsertHeader("PH(mV),Volume(ml),Timestamp");
                this.TADosimatSettingsPanel.setEnabled(false);       // Step2 Disable
                if (this.OTADosimatSettingsPanel.loadSettings(this.purgedPHValue, this.initialPHValue))
                {
                    //this.OTADosimatSettingsPanel_EndDosing(this.OTADosimatSettingsPanel.getDosimatVolume());
                    this.NaOH_pHChartControl.setChartData(0, this.currentPHValue);
                    measurementLogger.AddMeasurement(this.currentPHValue, 0);
                    this.OTADosimatSettingsPanel.setEnabled(true);         // Step2 Enable
                    this.setCurrentStep("Step 3: ");
                }
                else
                {
                    this.setStatusMessage("OTA dosing completed for target");
                    this.setStep4();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Warning [setStep3]!");
            }
        }
        private void setStep4()
        {
            try
            {
                this.currentSteps = 4;
                this.ControlPurging(false);

                this.RRatioChanged -= this.OTADosimatSettingsPanel.RRatioChangedHandler;

                this.measurementLogger.Flush(false);
                this.OTADosimatSettingsPanel.setEnabled(false);        // Step4 Disable

                this.setCurrentStep("Step 4: ");
                this.setStatusMessage("Completed!");

                MessageBox.Show("Completed", "Great!");
                this.setStep0();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error [setStep4]!");
                Application.Exit();
            }
        }
    }
}
