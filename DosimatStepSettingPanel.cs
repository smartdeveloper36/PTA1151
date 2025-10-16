using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace OTA
{
    public partial class DosimatStepSettingPanel : UserControl
    {
        public enum DOSSTATUS { STARTED, RUNNING, WAITING, CANCELLED, ERROR, FINISHED };
        public delegate void DosimatProgressChangedHandler(DOSSTATUS status, String message, bool onPurging = false);
        public event DosimatProgressChangedHandler ProgressChanged;

        public delegate void DosimatUpdateHandler(string dosimatValue);
        public event DosimatUpdateHandler DosingUpdate;

        String settingsPrefix = "";
        public String SettingsPrefix
        {
            get { return this.settingsPrefix; }
            set { this.settingsPrefix = value; }
        }

        Metrohm665Dosimat dos = null;
        String dosimatPort;

        Object RRatioLock = new Object();
        private double currentPHValue = 0;
        public double CurrentPHValue
        {
            get { return this.currentPHValue; }
            set
            {
                lock (RRatioLock)
                {
                    this.currentPHValue = value;
                }
            }
        }

        public enum RRATIODIRECTION { DOWN, UP };
        private RRATIODIRECTION rratioDirection;
        public RRATIODIRECTION RRatioDirection
        {
            get { return this.rratioDirection; }
            set
            {
                lock (RRatioLock)
                {
                    this.rratioDirection = value;
                }
            }
        }
        private double initPHValue = 0.0;
        private double finalPHValue = 0.0;
        DosimatTargetList dosimatSteps = new DosimatTargetList();

        private bool autoDosing = false;
        private bool manualDosing = false;

        private double manualRate;

        private int waitedMilliseconds;
        private int waitingMilliseconds;
        private int bumpingMilliseconds;
        private int bumpedMilliseconds;

        private bool onPurging = false;

        private int currentStep;

        private Stopwatch dosimatBumpStopwatch = new Stopwatch();

        private string dosimatValue = "";

        private Object delayLock = new Object();
        public DosimatStepSettingPanel()
        {
            InitializeComponent();
        }
        public bool openDosimat()
        {
            try
            {
                if (this.dos != null && this.dos.IsConnected) this.dos.Disconnect();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{this.settingsPrefix} Dosimat Error: {ex}");
                return false;
            }
            try
            {
                this.dosimatPort = (String)Properties.Settings.Default[this.settingsPrefix + "DosPort"];
                this.dos = new Metrohm665Dosimat(this.dosimatPort);
                this.dos.Connect();
                DosimatInfo mDosinfo = this.dos.getInformation();
            }
            catch (Exception ex)
            {
                this.dos.Disconnect();
                this.dos = null;
                Console.WriteLine($"{this.settingsPrefix} Dosimat Error: {ex}");
                return false;
            }
            return true;
        }
        public bool loadSettings(double initPHValue, double finalPHValue)
        {
            this.initPHValue = initPHValue;
            this.finalPHValue = finalPHValue;
            // Load settings
            if (this.settingsPrefix == "TA")
                this.loadDosimatSteps();
            else
                this.calcDosimatSteps();
            this.resetDosimatStatus();
            this.manualRateBox.Text = (String)Properties.Settings.Default[this.settingsPrefix + "ManDosRate"];
            this.manualSecondsBox.Text = (String)Properties.Settings.Default[this.settingsPrefix + "ManDosTime"];
            this.setEnabled(true);
            return true;
        }
        public void setEnabled(bool enabled)
        {
            autoDoseGroupBox.Enabled = enabled;
            ReadingDosingGroupBox.Enabled = enabled;
            manualdosingGroupBox.Enabled = enabled;
            targetRatiosGrid.Enabled = true;
        }
        public void resetPanel()
        {
            this.pHValueBox.Text = "";
            this.dosimatVolumeBox.Text = "";
            stopTimers();
            stopDosing();
            this.refillDosimat();
            this.resetDosimatStatus();
        }
        private void refillDosimat()
        {
            try
            {
                if (this.dos != null)
                {
                    this.dos.Fill();
                }
                this.dosimatVolumeBox.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, $"{SettingsPrefix} Dosimat [refillDosimat] Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        private void refillDosButton_Click(object sender, EventArgs e)
        {
            refillDosimat();
        }
        private void ReportProgress(DOSSTATUS status, String message)
        {
            if (this.ProgressChanged != null)
            {
                this.ProgressChanged(status, message, onPurging);
            }
        }
        private void resetDosimatStatus()
        {
            foreach (DosimatTarget t in this.dosimatTargetBindingSource.List)
            {
                t.resetStatus();
            }
            this.dosimatTargetBindingSource.ResetBindings(false);
        }
        public void calcDosimatSteps()
        {
            if (this.finalPHValue == this.initPHValue)
                return;
            int purgingWaitTime = int.Parse(Properties.Settings.Default.PurgingWaitTime, CultureInfo.InvariantCulture);
            this.targetRatiosGrid.Columns[0].DefaultCellStyle.Format = "F3";
            this.dosimatTargetBindingSource.Clear();
            double delta = Math.Round(
                (this.finalPHValue - this.initPHValue) / (double)this.ctlDivision.Value,
                3,
                MidpointRounding.AwayFromZero
            );

            double step = this.finalPHValue;
            for (int i = (int)this.ctlDivision.Value - 1; i >= 0; i--)
            {
                step -= delta * i;
                this.dosimatTargetBindingSource.List.Add(new DosimatTarget(this.finalPHValue - delta * i, 0.1, purgingWaitTime));
            }
            setSortDataSource();
        }
        public void loadDosimatSteps()
        {
            String targetListXML = (String)Properties.Settings.Default[this.settingsPrefix + "TargetRatios"];
            if (targetListXML.Length > 0)
            {
                XmlSerializer xs = new XmlSerializer(typeof(DosimatTargetList));
                DosimatTargetList list = (DosimatTargetList)xs.Deserialize(new StringReader(targetListXML));

                this.dosimatTargetBindingSource.Clear();
                foreach (DosimatTarget t in list)
                {
                    this.dosimatTargetBindingSource.List.Add(t);
                }
            }
            setSortDataSource();
        }
        public void saveDosimatSteps()
        {
            try
            {
                if (dosimatTargetBindingSource.List.Count < 1)
                    return;
                setSortDataSource();
                XmlSerializer xs = new XmlSerializer(typeof(DosimatTargetList));
                MemoryStream ms = new MemoryStream();
                DosimatTargetList list = new DosimatTargetList();
                foreach (DosimatTarget t in this.dosimatTargetBindingSource.List)
                {
                    //t.resetStatus();
                    list.Add(t);
                }
                xs.Serialize(ms, list);
                ms.Seek(0, SeekOrigin.Begin);
                StreamReader reader = new StreamReader(ms);
                Properties.Settings.Default[this.settingsPrefix + "TargetRatios"] = reader.ReadToEnd();
                Properties.Settings.Default.Save();
                reader.Close();
                ms.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to Save Procedure.  Error: " + ex.Message, "Unable to Save Procedure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void setSortDataSource()
        {
            var list = this.dosimatTargetBindingSource.List.Cast<DosimatTarget>().ToList();
            List<DosimatTarget> sortedList;
            if (this.RRatioDirection == RRATIODIRECTION.UP)
            {
                sortedList = list.OrderBy(t => t.Target).ToList();
            }
            else
            {
                sortedList = list.OrderByDescending(t => t.Target).ToList();
            }
            if (sortedList.Count > 0)
            {
                this.setDosimatSteps(new DosimatTargetList(sortedList));
            }
        }
        public void setDosimatSteps(DosimatTargetList list)
        {
            this.dosimatSteps.Clear();
            this.dosimatTargetBindingSource.Clear();
            bool notFinalValue = true;
            foreach (DosimatTarget t in list)
            {
                this.dosimatTargetBindingSource.Add(t);
                if (notFinalValue)
                {
                    DosimatTarget dosimatTarget = new DosimatTarget(t.Target, t.Rate, t.Wait, t.Purging);
                    if (this.RRatioDirection == RRATIODIRECTION.UP)
                    {
                        this.finalPHValue = dosimatTarget.Target;
                        this.dosimatSteps.Add(dosimatTarget);
                    }
                    else if (this.RRatioDirection == RRATIODIRECTION.DOWN && dosimatTarget.Target < this.finalPHValue)
                    {
                        dosimatTarget.Target = this.finalPHValue;
                        this.dosimatSteps.Add(dosimatTarget);
                        notFinalValue = false;
                    }
                    else
                    {
                        this.dosimatSteps.Add(dosimatTarget);
                    }
                }
            }
            if (this.dosimatSteps[this.dosimatSteps.Count - 1].Target != this.finalPHValue)
            {
                this.dosimatSteps[this.dosimatSteps.Count - 1].Target = this.finalPHValue;
            }
        }
        private bool isTargetReached(double currentRatio, double targetRatio)
        {
            if (this.RRatioDirection == RRATIODIRECTION.UP)
            {
                return currentRatio >= targetRatio;
            }
            else
            {
                return currentRatio <= targetRatio;
            }
        }
        private void startDosing()
        {
            try
            {
                DosimatTarget t = (DosimatTarget)this.dosimatSteps[currentStep];
                this.bumpedMilliseconds = 0; // (int)t.MSecondsDelayed;
                this.dos.setRateUp(t.Rate);
                this.dos.Go();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, $"{SettingsPrefix} Dosimat Error [startDosing()]", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        private void stopDosing()
        {
            try
            {
                if (this.dos != null)
                {
                    this.dos.Stop();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, $"{SettingsPrefix} Dosimat Error [stopDosing()]", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        private void updateDataSource(int id, double pHValue, string dosimatValue)
        {
            if (id >= 0 && id < this.dosimatTargetBindingSource.List.Count)
            {
                DosimatTarget t = (DosimatTarget)this.dosimatTargetBindingSource.List[id];
                t.PHValue = pHValue;
                t.Dosing = dosimatValue;
                this.dosimatTargetBindingSource.List[id] = t;
            }
        }
        public String getDosimatVolume()
        {
            try
            {
                this.dosimatValue = this.dos.queryVolumeValue();
                this.dosimatVolumeBox.Text = this.dosimatValue;
                return this.dosimatValue;
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message, "Dosimat Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "0";
            }
        }
        private void UpdateDosing()
        {
            if (this.DosingUpdate != null)
            {
                this.DosingUpdate(this.dosimatValue);
            }
        }
        private bool getDosimatValue()
        {
            try
            {
                string dosimatValue = this.dos.queryVolumeValue();
                if (!string.Equals(this.dosimatValue, dosimatValue))
                {
                    this.dosimatValue = dosimatValue;
                    return true;
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message, "Dosimat Error [getDosimatValue()]", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }
        public void upgradeDosimatValue()
        {
            try
            {
                if (getDosimatValue())
                {
                    //UpdateDosing();
                    this.dosimatVolumeBox.Text = this.dosimatValue;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Dosimat Error [upgradeDosimatValue()]", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        private bool getDosingStep()
        {
            try
            {
                for (int i = this.currentStep; i < this.dosimatSteps.Count; i++)
                {
                    DosimatTarget t = (DosimatTarget)this.dosimatSteps[i];
                    if (t.Rate <= 0 || isTargetReached(this.CurrentPHValue, t.Target))
                    {
                        this.currentStep++;
                    }
                    else
                    {
                        this.onPurging = t.Purging;
                        return true;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
        private void dosimatWaitTimer_Tick(object sender, EventArgs e)
        {
            this.upgradeDosimatValue();
            if (this.waitedMilliseconds < this.waitingMilliseconds)
            {
                this.waitedMilliseconds += this.dosimatWaitTimer.Interval;
                int progress = (int)(100 * waitedMilliseconds / this.waitingMilliseconds);
                this.ReportProgress(DOSSTATUS.WAITING, $"{this.settingsPrefix} auto dosing wait:  {((this.waitingMilliseconds - this.waitedMilliseconds) / 1000.0):0.0}/{(this.waitingMilliseconds / 1000)} seconds remaining.");
            }
            else
            {
                this.dosimatWaitTimer.Stop();
            }
        }
        private void dosimatAutoTimer_Tick(object sender, EventArgs e)
        {
            this.upgradeDosimatValue();
            if (this.dos != null && this.dos.IsDosing)
            {
                this.bumpedMilliseconds += this.dosimatAutoTimer.Interval;
                DosimatTarget t = (DosimatTarget)this.dosimatSteps[currentStep];
                int progress = Math.Max((int)(this.currentPHValue * 100 / t.Target), 100);
                this.ReportProgress(DOSSTATUS.RUNNING, $"{this.settingsPrefix} auto dosing State: {(this.bumpedMilliseconds / 1000.0):0.00} seconds");
            }
            else
            {
                this.dosimatAutoTimer.Stop();
                this.dosimatBumpStopwatch.Stop();
            }
        }
        private void dosimatManualTimer_Tick(object sender, EventArgs e)
        {
            this.upgradeDosimatValue();
            if (this.dos != null && this.dos.IsDosing)
            {
                if (this.bumpedMilliseconds < this.bumpingMilliseconds)
                {
                    this.bumpedMilliseconds += this.dosimatManualTimer.Interval;
                    int progress = (int)(100 * this.bumpedMilliseconds / this.bumpingMilliseconds);
                    this.ReportProgress(DOSSTATUS.RUNNING, $"{this.settingsPrefix} manual dosing State: {(this.bumpedMilliseconds / 1000.0):0.00}/{(this.bumpingMilliseconds / 1000)}");
                }
                else
                {
                    this.dosimatManualTimer.Stop();
                    this.dosimatBumpStopwatch.Stop();
                    stopDosing();
                    this.ReportProgress(DOSSTATUS.CANCELLED, $"{this.settingsPrefix} manual dosing finished.");
                }
            }
            else
            {
                this.dosimatManualTimer.Stop();
                this.dosimatBumpStopwatch.Stop();
            }
        }
        private void setCurrentPHValue(double pHValue)
        {
            if (this.CurrentPHValue != pHValue)
            {
                this.CurrentPHValue = pHValue;
                this.pHValueBox.Text = pHValue.ToString();
            }
        }
        public void RRatioChangedHandler(double pHValue)
        {
            this.setCurrentPHValue(pHValue);

            if (this.autoDosing)
            {
                if (this.dos != null && this.dos.IsDosing)
                {
                    DosimatTarget t = (DosimatTarget)this.dosimatSteps[currentStep];
                    if (isTargetReached(pHValue, t.Target))
                    {
                        this.stopDosing();
                        this.stopTimers();
                        this.waitedMilliseconds = 0;
                        this.waitingMilliseconds = t.Wait * 1000;
                        if (waitingMilliseconds > 0)
                            this.dosimatWaitTimer.Start();
                        this.updateDataSource(this.currentStep, 0, "waiting...");
                    }
                }
                else if (!this.dosimatWaitTimer.Enabled)
                {
                    this.UpdateDosing();
                    this.updateDataSource(this.currentStep, this.currentPHValue, this.dosimatValue);
                    if (this.getDosingStep())
                    {
                        this.bumpedMilliseconds = 0;
                        this.startDosing();
                        this.dosimatAutoTimer.Start();
                        this.dosimatBumpStopwatch.Restart();
                        this.updateDataSource(this.currentStep, 0, "Running");
                        this.ReportProgress(DOSSTATUS.STARTED, $"{this.settingsPrefix} auto dosing started (step{this.currentStep}).");
                    }
                    else
                    {
                        this.autoDosing = false;
                        this.manualDosing = false;
                        this.setEnabled(true);
                        this.startDosButton.Text = "Auto Dose";
                        this.ReportProgress(DOSSTATUS.FINISHED, $"Successfully Completed All Steps for {this.settingsPrefix} Dosimat");
                    }
                }
            }
        }
        private void startDosButton_Click(object sender, EventArgs e)
        {
            if (!this.autoDosing)
            {
                if (this.dosimatSteps.Count < 1)
                {
                    MessageBox.Show("Dosimat steps has not been established.", "Ratio Inputs Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                this.saveDosimatSteps();
                this.currentStep = 0;
                if (this.getDosingStep())
                {
                    this.startDosButton.Text = "Cancel Dosing";
                    this.manualdosingGroupBox.Enabled = false;
                    this.ReadingDosingGroupBox.Enabled = false;
                    this.autoDosing = true;

                    this.bumpedMilliseconds = 0;
                    this.startDosing();
                    this.dosimatAutoTimer.Start();
                    this.dosimatBumpStopwatch.Restart();
                    this.updateDataSource(this.currentStep, 0, "Running");
                    this.ReportProgress(DOSSTATUS.STARTED, $"{this.settingsPrefix} dosing started.");
                }
                else
                {
                    this.ReportProgress(DOSSTATUS.FINISHED, $"Successfully Completed All Steps for {this.settingsPrefix} Dosimat");
                }
            }
            else
            {
                this.stopDosing();
                this.stopTimers();
                this.setEnabled(true);
                this.autoDosing = false;
                this.startDosButton.Text = "Auto Dose";
                this.ReportProgress(DOSSTATUS.CANCELLED, $"{this.settingsPrefix} auto dosing canceled.");
            }
        }
        private void manualDoseButton_Click(object sender, EventArgs e)
        {
            if (!this.dos.IsDosing)
            {
                try
                {
                    manualRate = Double.Parse(this.manualRateBox.Text);
                }
                catch
                {
                    MessageBox.Show("Rate must be a number", "Unable to Read Rate", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                try
                {
                    double delay = Double.Parse(this.manualSecondsBox.Text);
                    bumpingMilliseconds = (int)delay * 1000;
                }
                catch
                {
                    MessageBox.Show("Seconds must be a number", "Unable to Read Seconds", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                try
                {
                    this.saveManualDosingValue();
                    this.currentStep = -1;
                    this.dos.setRateUp(this.manualRate);
                    this.dos.Go();

                    this.manualDosing = true;
                    this.manualDoseButton.Text = "Dosing...";
                    this.manualdosingGroupBox.Enabled = false;
                    this.autoDoseGroupBox.Enabled = false;

                    this.bumpedMilliseconds = 0;
                    this.dosimatManualTimer.Start();
                    this.dosimatBumpStopwatch.Restart();
                }
                catch (Exception ex)
                {
                    this.ReportProgress(DOSSTATUS.ERROR, $"{this.settingsPrefix} manual dosing  start error [{ex.ToString()}]");
                    return;
                }
            }
        }
        private void saveManualDosingValue()
        {
            Properties.Settings.Default[this.settingsPrefix + "ManDosRate"] = this.manualRateBox.Text;
            Properties.Settings.Default[this.settingsPrefix + "ManDosTime"] = this.manualSecondsBox.Text;
            Properties.Settings.Default.Save();
        }
        private void stopTimers()
        {
            if (dosimatAutoTimer.Enabled)
            {
                dosimatAutoTimer.Stop();
            }
            if (dosimatManualTimer.Enabled)
            {
                dosimatManualTimer.Stop();
            }
            if (dosimatBumpStopwatch.IsRunning)
            {
                dosimatBumpStopwatch.Stop();
                this.bumpedMilliseconds += (int)this.dosimatBumpStopwatch.ElapsedMilliseconds;
            }
        }
        public void Disconnect()
        {
            try
            {
                stopTimers();
                stopDosing();
                if (this.dos != null)
                    this.dos.Disconnect();
                this.dos = null;
            }
            catch (Exception ex)
            {
                this.dos = null;
                MessageBox.Show(ex.Message, "Dosimat Error [Disconnect]", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        private void targetRatiosGrid_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0 || e.ColumnIndex == 1) // optional: only sort when specific column is edited
            {
                setSortDataSource();
            }
        }
        private void DosimatStepSettingPanel_Load(object sender, EventArgs e)
        {
            this.dosimatTargetBindingSource.DataSource = typeof(OTA.DosimatTarget);
            if (this.settingsPrefix == "OTA")
            {
                this.ctlDivision.Visible = true;
                this.lbDivision.Visible = true;
                this.ctlDivision.Text = (String)Properties.Settings.Default[this.settingsPrefix + "Division"];
                this.targetRatiosGrid.AllowUserToAddRows = false;
                // Make Purging column read-only for OTA
                this.targetRatiosGrid.Columns["Purging"].ReadOnly = true;
            }
            else if (this.settingsPrefix == "TA")
            {
                // Make Purging column editable for TA
                this.targetRatiosGrid.Columns["Purging"].ReadOnly = false;
            }
        }
        private void ctlDivision_ValueChanged(object sender, EventArgs e)
        {
            if (!ctlDivision.Visible) return;
            var control = sender as NumericUpDown;
            if (control != null)
            {
                decimal divisionValue = control.Value;
                Properties.Settings.Default[this.settingsPrefix + "Division"] = divisionValue.ToString();
                Properties.Settings.Default.Save();
                this.calcDosimatSteps();
            }
        }
    }
}
