namespace OTA
{
    partial class DosimatStepSettingPanel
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dosimatStepPanel = new System.Windows.Forms.TableLayoutPanel();
            this.autoDoseGroupBox = new System.Windows.Forms.GroupBox();
            this.automaticDosingPanel = new System.Windows.Forms.TableLayoutPanel();
            this.targetRatiosGrid = new System.Windows.Forms.DataGridView();
            this.targetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.waitDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Purging = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.pHValueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dosingDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dosimatTargetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.startDosButton = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.ctlDivision = new System.Windows.Forms.NumericUpDown();
            this.lbDivision = new System.Windows.Forms.Label();
            this.manualDosingPanel = new System.Windows.Forms.TableLayoutPanel();
            this.ReadingDosingGroupBox = new System.Windows.Forms.GroupBox();
            this.refillDosButton = new System.Windows.Forms.Button();
            this.pHValueBox = new System.Windows.Forms.TextBox();
            this.dosimatVolumeBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.manualdosingGroupBox = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.manualDoseButton = new System.Windows.Forms.Button();
            this.manualSecondsBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.manualRateBox = new System.Windows.Forms.TextBox();
            this.dosimatAutoTimer = new System.Windows.Forms.Timer(this.components);
            this.dosimatManualTimer = new System.Windows.Forms.Timer(this.components);
            this.dosimatWaitTimer = new System.Windows.Forms.Timer(this.components);
            this.dosimatStepPanel.SuspendLayout();
            this.autoDoseGroupBox.SuspendLayout();
            this.automaticDosingPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.targetRatiosGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dosimatTargetBindingSource)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ctlDivision)).BeginInit();
            this.manualDosingPanel.SuspendLayout();
            this.ReadingDosingGroupBox.SuspendLayout();
            this.manualdosingGroupBox.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dosimatStepPanel
            // 
            this.dosimatStepPanel.ColumnCount = 2;
            this.dosimatStepPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dosimatStepPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.dosimatStepPanel.Controls.Add(this.autoDoseGroupBox, 0, 0);
            this.dosimatStepPanel.Controls.Add(this.manualDosingPanel, 1, 0);
            this.dosimatStepPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dosimatStepPanel.Location = new System.Drawing.Point(0, 0);
            this.dosimatStepPanel.Name = "dosimatStepPanel";
            this.dosimatStepPanel.RowCount = 1;
            this.dosimatStepPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.dosimatStepPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 341F));
            this.dosimatStepPanel.Size = new System.Drawing.Size(508, 341);
            this.dosimatStepPanel.TabIndex = 0;
            // 
            // autoDoseGroupBox
            // 
            this.autoDoseGroupBox.Controls.Add(this.automaticDosingPanel);
            this.autoDoseGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.autoDoseGroupBox.ForeColor = System.Drawing.Color.Navy;
            this.autoDoseGroupBox.Location = new System.Drawing.Point(3, 3);
            this.autoDoseGroupBox.Name = "autoDoseGroupBox";
            this.autoDoseGroupBox.Size = new System.Drawing.Size(382, 335);
            this.autoDoseGroupBox.TabIndex = 1;
            this.autoDoseGroupBox.TabStop = false;
            this.autoDoseGroupBox.Text = "Automatic Dosing";
            // 
            // automaticDosingPanel
            // 
            this.automaticDosingPanel.ColumnCount = 1;
            this.automaticDosingPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.automaticDosingPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.automaticDosingPanel.Controls.Add(this.targetRatiosGrid, 0, 0);
            this.automaticDosingPanel.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.automaticDosingPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.automaticDosingPanel.Location = new System.Drawing.Point(3, 16);
            this.automaticDosingPanel.Name = "automaticDosingPanel";
            this.automaticDosingPanel.RowCount = 2;
            this.automaticDosingPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.automaticDosingPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.automaticDosingPanel.Size = new System.Drawing.Size(376, 316);
            this.automaticDosingPanel.TabIndex = 0;
            // 
            // targetRatiosGrid
            // 
            this.targetRatiosGrid.AutoGenerateColumns = false;
            this.targetRatiosGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.targetRatiosGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.targetDataGridViewTextBoxColumn,
            this.rateDataGridViewTextBoxColumn,
            this.waitDataGridViewTextBoxColumn,
            this.Purging,
            this.pHValueDataGridViewTextBoxColumn,
            this.dosingDataGridViewTextBoxColumn});
            this.targetRatiosGrid.DataSource = this.dosimatTargetBindingSource;
            this.targetRatiosGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.targetRatiosGrid.Location = new System.Drawing.Point(3, 3);
            this.targetRatiosGrid.Name = "targetRatiosGrid";
            this.targetRatiosGrid.RowHeadersVisible = false;
            this.targetRatiosGrid.Size = new System.Drawing.Size(370, 280);
            this.targetRatiosGrid.TabIndex = 0;
            this.targetRatiosGrid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.targetRatiosGrid_CellEndEdit);
            // 
            // targetDataGridViewTextBoxColumn
            // 
            this.targetDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.targetDataGridViewTextBoxColumn.DataPropertyName = "Target";
            this.targetDataGridViewTextBoxColumn.HeaderText = "Target(mV)";
            this.targetDataGridViewTextBoxColumn.MinimumWidth = 75;
            this.targetDataGridViewTextBoxColumn.Name = "targetDataGridViewTextBoxColumn";
            // 
            // rateDataGridViewTextBoxColumn
            // 
            this.rateDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.rateDataGridViewTextBoxColumn.DataPropertyName = "Rate";
            this.rateDataGridViewTextBoxColumn.HeaderText = "Rate(ml/min)";
            this.rateDataGridViewTextBoxColumn.MinimumWidth = 80;
            this.rateDataGridViewTextBoxColumn.Name = "rateDataGridViewTextBoxColumn";
            // 
            // waitDataGridViewTextBoxColumn
            // 
            this.waitDataGridViewTextBoxColumn.DataPropertyName = "Wait";
            this.waitDataGridViewTextBoxColumn.HeaderText = "Wait(s)";
            this.waitDataGridViewTextBoxColumn.MinimumWidth = 50;
            this.waitDataGridViewTextBoxColumn.Name = "waitDataGridViewTextBoxColumn";
            this.waitDataGridViewTextBoxColumn.Width = 50;
            // 
            // Purging
            // 
            this.Purging.DataPropertyName = "Purging";
            this.Purging.HeaderText = "Purging";
            this.Purging.MinimumWidth = 10;
            this.Purging.Name = "Purging";
            this.Purging.Width = 50;
            // 
            // pHValueDataGridViewTextBoxColumn
            // 
            this.pHValueDataGridViewTextBoxColumn.DataPropertyName = "PHValue";
            this.pHValueDataGridViewTextBoxColumn.HeaderText = "PHValue(mV)";
            this.pHValueDataGridViewTextBoxColumn.MinimumWidth = 75;
            this.pHValueDataGridViewTextBoxColumn.Name = "pHValueDataGridViewTextBoxColumn";
            this.pHValueDataGridViewTextBoxColumn.ReadOnly = true;
            this.pHValueDataGridViewTextBoxColumn.Width = 75;
            // 
            // dosingDataGridViewTextBoxColumn
            // 
            this.dosingDataGridViewTextBoxColumn.DataPropertyName = "Dosing";
            this.dosingDataGridViewTextBoxColumn.HeaderText = "Dosing(ml)";
            this.dosingDataGridViewTextBoxColumn.MinimumWidth = 60;
            this.dosingDataGridViewTextBoxColumn.Name = "dosingDataGridViewTextBoxColumn";
            this.dosingDataGridViewTextBoxColumn.ReadOnly = true;
            this.dosingDataGridViewTextBoxColumn.Width = 60;
            // 
            // dosimatTargetBindingSource
            // 
            this.dosimatTargetBindingSource.DataSource = typeof(OTA.DosimatTarget);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.startDosButton, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 286);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(376, 30);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // startDosButton
            // 
            this.startDosButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.startDosButton.ForeColor = System.Drawing.Color.Navy;
            this.startDosButton.Location = new System.Drawing.Point(229, 3);
            this.startDosButton.Name = "startDosButton";
            this.startDosButton.Size = new System.Drawing.Size(106, 23);
            this.startDosButton.TabIndex = 1;
            this.startDosButton.Text = "Auto Dose";
            this.startDosButton.UseVisualStyleBackColor = true;
            this.startDosButton.Click += new System.EventHandler(this.startDosButton_Click);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel3.Controls.Add(this.ctlDivision, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.lbDivision, 0, 0);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(188, 30);
            this.tableLayoutPanel3.TabIndex = 2;
            // 
            // ctlDivision
            // 
            this.ctlDivision.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.ctlDivision.Location = new System.Drawing.Point(141, 5);
            this.ctlDivision.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.ctlDivision.Name = "ctlDivision";
            this.ctlDivision.Size = new System.Drawing.Size(44, 20);
            this.ctlDivision.TabIndex = 0;
            this.ctlDivision.ThousandsSeparator = true;
            this.ctlDivision.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.ctlDivision.Visible = false;
            this.ctlDivision.ValueChanged += new System.EventHandler(this.ctlDivision_ValueChanged);
            // 
            // lbDivision
            // 
            this.lbDivision.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lbDivision.AutoSize = true;
            this.lbDivision.ForeColor = System.Drawing.Color.Black;
            this.lbDivision.Location = new System.Drawing.Point(85, 8);
            this.lbDivision.Name = "lbDivision";
            this.lbDivision.Size = new System.Drawing.Size(50, 13);
            this.lbDivision.TabIndex = 1;
            this.lbDivision.Text = "Division: ";
            this.lbDivision.Visible = false;
            // 
            // manualDosingPanel
            // 
            this.manualDosingPanel.ColumnCount = 1;
            this.manualDosingPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.manualDosingPanel.Controls.Add(this.ReadingDosingGroupBox, 0, 0);
            this.manualDosingPanel.Controls.Add(this.manualdosingGroupBox, 0, 1);
            this.manualDosingPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.manualDosingPanel.Location = new System.Drawing.Point(388, 0);
            this.manualDosingPanel.Margin = new System.Windows.Forms.Padding(0);
            this.manualDosingPanel.Name = "manualDosingPanel";
            this.manualDosingPanel.RowCount = 2;
            this.manualDosingPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.manualDosingPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.manualDosingPanel.Size = new System.Drawing.Size(120, 341);
            this.manualDosingPanel.TabIndex = 2;
            // 
            // ReadingDosingGroupBox
            // 
            this.ReadingDosingGroupBox.Controls.Add(this.refillDosButton);
            this.ReadingDosingGroupBox.Controls.Add(this.pHValueBox);
            this.ReadingDosingGroupBox.Controls.Add(this.dosimatVolumeBox);
            this.ReadingDosingGroupBox.Controls.Add(this.label2);
            this.ReadingDosingGroupBox.Controls.Add(this.label1);
            this.ReadingDosingGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReadingDosingGroupBox.ForeColor = System.Drawing.Color.Navy;
            this.ReadingDosingGroupBox.Location = new System.Drawing.Point(3, 3);
            this.ReadingDosingGroupBox.Name = "ReadingDosingGroupBox";
            this.ReadingDosingGroupBox.Size = new System.Drawing.Size(114, 144);
            this.ReadingDosingGroupBox.TabIndex = 0;
            this.ReadingDosingGroupBox.TabStop = false;
            this.ReadingDosingGroupBox.Text = "Reading";
            // 
            // refillDosButton
            // 
            this.refillDosButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.refillDosButton.Location = new System.Drawing.Point(6, 103);
            this.refillDosButton.Name = "refillDosButton";
            this.refillDosButton.Size = new System.Drawing.Size(103, 34);
            this.refillDosButton.TabIndex = 5;
            this.refillDosButton.Text = "Refill Dosimat";
            this.refillDosButton.UseVisualStyleBackColor = true;
            this.refillDosButton.Click += new System.EventHandler(this.refillDosButton_Click);
            // 
            // pHValueBox
            // 
            this.pHValueBox.Location = new System.Drawing.Point(12, 78);
            this.pHValueBox.Name = "pHValueBox";
            this.pHValueBox.ReadOnly = true;
            this.pHValueBox.Size = new System.Drawing.Size(90, 20);
            this.pHValueBox.TabIndex = 1;
            // 
            // dosimatVolumeBox
            // 
            this.dosimatVolumeBox.Location = new System.Drawing.Point(12, 37);
            this.dosimatVolumeBox.Name = "dosimatVolumeBox";
            this.dosimatVolumeBox.ReadOnly = true;
            this.dosimatVolumeBox.Size = new System.Drawing.Size(90, 20);
            this.dosimatVolumeBox.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(14, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "pH Value (mV)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(14, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Dosimat (mL):";
            // 
            // manualdosingGroupBox
            // 
            this.manualdosingGroupBox.Controls.Add(this.tableLayoutPanel1);
            this.manualdosingGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.manualdosingGroupBox.ForeColor = System.Drawing.Color.Navy;
            this.manualdosingGroupBox.Location = new System.Drawing.Point(3, 153);
            this.manualdosingGroupBox.Name = "manualdosingGroupBox";
            this.manualdosingGroupBox.Size = new System.Drawing.Size(114, 185);
            this.manualdosingGroupBox.TabIndex = 1;
            this.manualdosingGroupBox.TabStop = false;
            this.manualdosingGroupBox.Text = "Manual Dosing";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.manualDoseButton, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.manualSecondsBox, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.label4, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label6, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.manualRateBox, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 16);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 7;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(108, 166);
            this.tableLayoutPanel1.TabIndex = 10;
            // 
            // manualDoseButton
            // 
            this.manualDoseButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.manualDoseButton.Location = new System.Drawing.Point(3, 139);
            this.manualDoseButton.Name = "manualDoseButton";
            this.manualDoseButton.Size = new System.Drawing.Size(102, 23);
            this.manualDoseButton.TabIndex = 7;
            this.manualDoseButton.Text = "Manual Dose";
            this.manualDoseButton.UseVisualStyleBackColor = true;
            this.manualDoseButton.Click += new System.EventHandler(this.manualDoseButton_Click);
            // 
            // manualSecondsBox
            // 
            this.manualSecondsBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.manualSecondsBox.Location = new System.Drawing.Point(9, 87);
            this.manualSecondsBox.Name = "manualSecondsBox";
            this.manualSecondsBox.Size = new System.Drawing.Size(90, 20);
            this.manualSecondsBox.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(10, 28);
            this.label4.Margin = new System.Windows.Forms.Padding(10, 0, 3, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Rate (mL/min):";
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(10, 69);
            this.label6.Margin = new System.Windows.Forms.Padding(10, 0, 3, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "Seconds:";
            // 
            // manualRateBox
            // 
            this.manualRateBox.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.manualRateBox.Location = new System.Drawing.Point(9, 46);
            this.manualRateBox.Name = "manualRateBox";
            this.manualRateBox.Size = new System.Drawing.Size(90, 20);
            this.manualRateBox.TabIndex = 6;
            // 
            // dosimatAutoTimer
            // 
            this.dosimatAutoTimer.Interval = 500;
            this.dosimatAutoTimer.Tick += new System.EventHandler(this.dosimatAutoTimer_Tick);
            // 
            // dosimatManualTimer
            // 
            this.dosimatManualTimer.Interval = 500;
            this.dosimatManualTimer.Tick += new System.EventHandler(this.dosimatManualTimer_Tick);
            // 
            // dosimatWaitTimer
            // 
            this.dosimatWaitTimer.Interval = 500;
            this.dosimatWaitTimer.Tick += new System.EventHandler(this.dosimatWaitTimer_Tick);
            // 
            // DosimatStepSettingPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dosimatStepPanel);
            this.Name = "DosimatStepSettingPanel";
            this.Size = new System.Drawing.Size(508, 341);
            this.Load += new System.EventHandler(this.DosimatStepSettingPanel_Load);
            this.dosimatStepPanel.ResumeLayout(false);
            this.autoDoseGroupBox.ResumeLayout(false);
            this.automaticDosingPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.targetRatiosGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dosimatTargetBindingSource)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ctlDivision)).EndInit();
            this.manualDosingPanel.ResumeLayout(false);
            this.ReadingDosingGroupBox.ResumeLayout(false);
            this.ReadingDosingGroupBox.PerformLayout();
            this.manualdosingGroupBox.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel dosimatStepPanel;
        private System.Windows.Forms.DataGridView targetRatiosGrid;
        private System.Windows.Forms.GroupBox autoDoseGroupBox;
        private System.Windows.Forms.TableLayoutPanel automaticDosingPanel;
        private System.Windows.Forms.Button startDosButton;
        private System.Windows.Forms.TableLayoutPanel manualDosingPanel;
        private System.Windows.Forms.GroupBox ReadingDosingGroupBox;
        private System.Windows.Forms.GroupBox manualdosingGroupBox;
        private System.Windows.Forms.Button refillDosButton;
        private System.Windows.Forms.TextBox dosimatVolumeBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox manualSecondsBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button manualDoseButton;
        private System.Windows.Forms.TextBox manualRateBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Timer dosimatAutoTimer;
        private System.Windows.Forms.Timer dosimatManualTimer;
        private System.Windows.Forms.TextBox pHValueBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn ratioDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn mSecondsDelayedDataGridViewTextBoxColumn;
        private System.Windows.Forms.Timer dosimatWaitTimer;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.NumericUpDown ctlDivision;
        private System.Windows.Forms.Label lbDivision;
        private System.Windows.Forms.BindingSource dosimatTargetBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn targetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn waitDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Purging;
        private System.Windows.Forms.DataGridViewTextBoxColumn pHValueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dosingDataGridViewTextBoxColumn;
    }
}
