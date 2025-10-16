namespace OTA
{
    partial class WndMain
    {
        /// <summary>
        /// 
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"> Managed  true， false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 

        /// <summary>
        /// 
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WndMain));
            this.MainMenu = new System.Windows.Forms.MenuStrip();
            this.configToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenuConfigPortAssginment = new System.Windows.Forms.ToolStripMenuItem();
            this.MainMenuConfigParameterSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpTopicsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.TmrMain = new System.Windows.Forms.Timer(this.components);
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripPHValueLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripPHValue = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStepLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripPurgingStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripPurgingStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.mainPanel = new System.Windows.Forms.TableLayoutPanel();
            this.viewPanel = new System.Windows.Forms.TableLayoutPanel();
            this.samplePanel = new System.Windows.Forms.TableLayoutPanel();
            this.newSampleButton = new System.Windows.Forms.Button();
            this.sampleValuesGroupBox = new System.Windows.Forms.GroupBox();
            this.textSampleM = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textAcidConc = new System.Windows.Forms.TextBox();
            this.textSalinity = new System.Windows.Forms.TextBox();
            this.textSampleT = new System.Windows.Forms.TextBox();
            this.textBottleID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textSampleID = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pHChartViewerGroupBox = new System.Windows.Forms.GroupBox();
            this.pHChartViewerPanel = new System.Windows.Forms.TableLayoutPanel();
            this.NaOH_pHChartControl = new OTA.ChartControl();
            this.HCL_pHChartControl = new OTA.ChartControl();
            this.controlPanel = new System.Windows.Forms.TableLayoutPanel();
            this.labelStep1 = new System.Windows.Forms.Label();
            this.labelStep2 = new System.Windows.Forms.Label();
            this.groupBoxInitialmV = new System.Windows.Forms.GroupBox();
            this.buttonCaptureInitialmV = new System.Windows.Forms.Button();
            this.textInitialmV = new System.Windows.Forms.TextBox();
            this.labelStep4 = new System.Windows.Forms.Label();
            this.TADosimatSettingsPanel = new OTA.DosimatStepSettingPanel();
            this.OTADosimatSettingsPanel = new OTA.DosimatStepSettingPanel();
            this.MainMenu.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.viewPanel.SuspendLayout();
            this.samplePanel.SuspendLayout();
            this.sampleValuesGroupBox.SuspendLayout();
            this.pHChartViewerGroupBox.SuspendLayout();
            this.pHChartViewerPanel.SuspendLayout();
            this.controlPanel.SuspendLayout();
            this.groupBoxInitialmV.SuspendLayout();
            this.SuspendLayout();
            // 
            // MainMenu
            // 
            this.MainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.configToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.MainMenu.Location = new System.Drawing.Point(0, 0);
            this.MainMenu.Name = "MainMenu";
            this.MainMenu.Size = new System.Drawing.Size(1006, 24);
            this.MainMenu.TabIndex = 16;
            this.MainMenu.Text = "MainMenu";
            // 
            // configToolStripMenuItem
            // 
            this.configToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MainMenuConfigPortAssginment,
            this.MainMenuConfigParameterSetup,
            this.toolStripSeparator1});
            this.configToolStripMenuItem.Name = "configToolStripMenuItem";
            this.configToolStripMenuItem.Size = new System.Drawing.Size(55, 20);
            this.configToolStripMenuItem.Text = "&Config";
            // 
            // MainMenuConfigPortAssginment
            // 
            this.MainMenuConfigPortAssginment.Name = "MainMenuConfigPortAssginment";
            this.MainMenuConfigPortAssginment.Size = new System.Drawing.Size(161, 22);
            this.MainMenuConfigPortAssginment.Text = "Port &Assignmet";
            this.MainMenuConfigPortAssginment.Click += new System.EventHandler(this.MainMenuConfigPortAssignment_Click);
            // 
            // MainMenuConfigParameterSetup
            // 
            this.MainMenuConfigParameterSetup.Name = "MainMenuConfigParameterSetup";
            this.MainMenuConfigParameterSetup.Size = new System.Drawing.Size(161, 22);
            this.MainMenuConfigParameterSetup.Text = "&Parameter Setup";
            this.MainMenuConfigParameterSetup.Click += new System.EventHandler(this.MainMenuConfigParameterSetup_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(158, 6);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.helpTopicsToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "&Help";
            // 
            // helpTopicsToolStripMenuItem
            // 
            this.helpTopicsToolStripMenuItem.Name = "helpTopicsToolStripMenuItem";
            this.helpTopicsToolStripMenuItem.Size = new System.Drawing.Size(135, 22);
            this.helpTopicsToolStripMenuItem.Text = "&Help Topics";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(135, 22);
            this.aboutToolStripMenuItem.Text = "&About";
            // 
            // TmrMain
            // 
            this.TmrMain.Interval = 1000;
            this.TmrMain.Tick += new System.EventHandler(this.TmrMain_Tick);
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripPHValueLabel,
            this.toolStripPHValue,
            this.toolStripStepLabel,
            this.toolStripStatusLabel,
            this.toolStripPurgingStatusLabel,
            this.toolStripPurgingStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 594);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1006, 22);
            this.statusStrip.TabIndex = 0;
            this.statusStrip.Text = "statusStrip1";
            // 
            // toolStripPHValueLabel
            // 
            this.toolStripPHValueLabel.ForeColor = System.Drawing.Color.Navy;
            this.toolStripPHValueLabel.Margin = new System.Windows.Forms.Padding(10, 3, 0, 2);
            this.toolStripPHValueLabel.Name = "toolStripPHValueLabel";
            this.toolStripPHValueLabel.Size = new System.Drawing.Size(132, 17);
            this.toolStripPHValueLabel.Text = "Current PH Value (mV): ";
            // 
            // toolStripPHValue
            // 
            this.toolStripPHValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.toolStripPHValue.Name = "toolStripPHValue";
            this.toolStripPHValue.Size = new System.Drawing.Size(13, 17);
            this.toolStripPHValue.Text = "0";
            // 
            // toolStripStepLabel
            // 
            this.toolStripStepLabel.ForeColor = System.Drawing.Color.Maroon;
            this.toolStripStepLabel.Margin = new System.Windows.Forms.Padding(20, 3, 0, 2);
            this.toolStripStepLabel.Name = "toolStripStepLabel";
            this.toolStripStepLabel.Size = new System.Drawing.Size(68, 17);
            this.toolStripStepLabel.Text = "Initial Step: ";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.toolStripStatusLabel.Margin = new System.Windows.Forms.Padding(5, 3, 0, 2);
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(22, 17);
            this.toolStripStatusLabel.Text = "     ";
            // 
            // toolStripPurgingStatusLabel
            // 
            this.toolStripPurgingStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.toolStripPurgingStatusLabel.Margin = new System.Windows.Forms.Padding(10, 3, 0, 2);
            this.toolStripPurgingStatusLabel.Name = "toolStripPurgingStatusLabel";
            this.toolStripPurgingStatusLabel.Size = new System.Drawing.Size(55, 17);
            this.toolStripPurgingStatusLabel.Text = "Purging: ";
            // 
            // toolStripPurgingStatus
            // 
            this.toolStripPurgingStatus.Name = "toolStripPurgingStatus";
            this.toolStripPurgingStatus.Size = new System.Drawing.Size(24, 17);
            this.toolStripPurgingStatus.Text = "Off";
            // 
            // mainPanel
            // 
            this.mainPanel.ColumnCount = 1;
            this.mainPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainPanel.Controls.Add(this.viewPanel, 0, 0);
            this.mainPanel.Controls.Add(this.controlPanel, 0, 1);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 24);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.RowCount = 2;
            this.mainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 325F));
            this.mainPanel.Size = new System.Drawing.Size(1006, 570);
            this.mainPanel.TabIndex = 28;
            // 
            // viewPanel
            // 
            this.viewPanel.ColumnCount = 2;
            this.viewPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 155F));
            this.viewPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.viewPanel.Controls.Add(this.samplePanel, 0, 0);
            this.viewPanel.Controls.Add(this.pHChartViewerGroupBox, 1, 0);
            this.viewPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.viewPanel.Location = new System.Drawing.Point(3, 3);
            this.viewPanel.Name = "viewPanel";
            this.viewPanel.RowCount = 1;
            this.viewPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.viewPanel.Size = new System.Drawing.Size(1000, 239);
            this.viewPanel.TabIndex = 0;
            // 
            // samplePanel
            // 
            this.samplePanel.ColumnCount = 1;
            this.samplePanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.samplePanel.Controls.Add(this.newSampleButton, 0, 1);
            this.samplePanel.Controls.Add(this.sampleValuesGroupBox, 0, 0);
            this.samplePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.samplePanel.Location = new System.Drawing.Point(0, 0);
            this.samplePanel.Margin = new System.Windows.Forms.Padding(0);
            this.samplePanel.Name = "samplePanel";
            this.samplePanel.RowCount = 4;
            this.samplePanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.samplePanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.samplePanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.samplePanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.samplePanel.Size = new System.Drawing.Size(155, 239);
            this.samplePanel.TabIndex = 22;
            // 
            // newSampleButton
            // 
            this.newSampleButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.newSampleButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.newSampleButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.newSampleButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newSampleButton.ForeColor = System.Drawing.Color.White;
            this.newSampleButton.Location = new System.Drawing.Point(3, 183);
            this.newSampleButton.Name = "newSampleButton";
            this.newSampleButton.Size = new System.Drawing.Size(149, 29);
            this.newSampleButton.TabIndex = 9;
            this.newSampleButton.Text = "New Sample";
            this.newSampleButton.UseVisualStyleBackColor = false;
            this.newSampleButton.Click += new System.EventHandler(this.newSampleButton_Click);
            // 
            // sampleValuesGroupBox
            // 
            this.sampleValuesGroupBox.Controls.Add(this.textSampleM);
            this.sampleValuesGroupBox.Controls.Add(this.label5);
            this.sampleValuesGroupBox.Controls.Add(this.textAcidConc);
            this.sampleValuesGroupBox.Controls.Add(this.textSalinity);
            this.sampleValuesGroupBox.Controls.Add(this.textSampleT);
            this.sampleValuesGroupBox.Controls.Add(this.textBottleID);
            this.sampleValuesGroupBox.Controls.Add(this.label2);
            this.sampleValuesGroupBox.Controls.Add(this.label7);
            this.sampleValuesGroupBox.Controls.Add(this.textSampleID);
            this.sampleValuesGroupBox.Controls.Add(this.label6);
            this.sampleValuesGroupBox.Controls.Add(this.label3);
            this.sampleValuesGroupBox.Controls.Add(this.label1);
            this.sampleValuesGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sampleValuesGroupBox.ForeColor = System.Drawing.Color.Navy;
            this.sampleValuesGroupBox.Location = new System.Drawing.Point(3, 3);
            this.sampleValuesGroupBox.Name = "sampleValuesGroupBox";
            this.sampleValuesGroupBox.Padding = new System.Windows.Forms.Padding(0);
            this.sampleValuesGroupBox.Size = new System.Drawing.Size(149, 174);
            this.sampleValuesGroupBox.TabIndex = 1;
            this.sampleValuesGroupBox.TabStop = false;
            this.sampleValuesGroupBox.Text = "Sample Values";
            // 
            // textSampleM
            // 
            this.textSampleM.Location = new System.Drawing.Point(85, 94);
            this.textSampleM.Name = "textSampleM";
            this.textSampleM.Size = new System.Drawing.Size(52, 20);
            this.textSampleM.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(10, 98);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 13);
            this.label5.TabIndex = 16;
            this.label5.Text = "Sample M (g):";
            // 
            // textAcidConc
            // 
            this.textAcidConc.Location = new System.Drawing.Point(85, 146);
            this.textAcidConc.Name = "textAcidConc";
            this.textAcidConc.Size = new System.Drawing.Size(52, 20);
            this.textAcidConc.TabIndex = 6;
            // 
            // textSalinity
            // 
            this.textSalinity.Location = new System.Drawing.Point(85, 120);
            this.textSalinity.Name = "textSalinity";
            this.textSalinity.Size = new System.Drawing.Size(52, 20);
            this.textSalinity.TabIndex = 5;
            // 
            // textSampleT
            // 
            this.textSampleT.Location = new System.Drawing.Point(85, 68);
            this.textSampleT.Name = "textSampleT";
            this.textSampleT.Size = new System.Drawing.Size(52, 20);
            this.textSampleT.TabIndex = 3;
            // 
            // textBottleID
            // 
            this.textBottleID.Location = new System.Drawing.Point(85, 42);
            this.textBottleID.Name = "textBottleID";
            this.textBottleID.Size = new System.Drawing.Size(52, 20);
            this.textBottleID.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(10, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Bottle ID:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(10, 150);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(73, 13);
            this.label7.TabIndex = 9;
            this.label7.Text = "Acid Conc(%):";
            // 
            // textSampleID
            // 
            this.textSampleID.Location = new System.Drawing.Point(85, 16);
            this.textSampleID.Name = "textSampleID";
            this.textSampleID.Size = new System.Drawing.Size(52, 20);
            this.textSampleID.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(10, 124);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(57, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Salinity(%):";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(10, 72);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Sample T(℃):";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(10, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Sample ID:";
            // 
            // pHChartViewerGroupBox
            // 
            this.pHChartViewerGroupBox.Controls.Add(this.pHChartViewerPanel);
            this.pHChartViewerGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pHChartViewerGroupBox.Location = new System.Drawing.Point(158, 3);
            this.pHChartViewerGroupBox.Name = "pHChartViewerGroupBox";
            this.pHChartViewerGroupBox.Size = new System.Drawing.Size(839, 233);
            this.pHChartViewerGroupBox.TabIndex = 23;
            this.pHChartViewerGroupBox.TabStop = false;
            this.pHChartViewerGroupBox.Text = "pH Chart Viewer";
            // 
            // pHChartViewerPanel
            // 
            this.pHChartViewerPanel.ColumnCount = 2;
            this.pHChartViewerPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pHChartViewerPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pHChartViewerPanel.Controls.Add(this.NaOH_pHChartControl, 1, 0);
            this.pHChartViewerPanel.Controls.Add(this.HCL_pHChartControl, 0, 0);
            this.pHChartViewerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pHChartViewerPanel.Location = new System.Drawing.Point(3, 16);
            this.pHChartViewerPanel.Margin = new System.Windows.Forms.Padding(0);
            this.pHChartViewerPanel.Name = "pHChartViewerPanel";
            this.pHChartViewerPanel.RowCount = 1;
            this.pHChartViewerPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pHChartViewerPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 214F));
            this.pHChartViewerPanel.Size = new System.Drawing.Size(833, 214);
            this.pHChartViewerPanel.TabIndex = 0;
            // 
            // NaOH_pHChartControl
            // 
            this.NaOH_pHChartControl.ChartPrefix = "NaOH";
            this.NaOH_pHChartControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NaOH_pHChartControl.Location = new System.Drawing.Point(419, 3);
            this.NaOH_pHChartControl.Name = "NaOH_pHChartControl";
            this.NaOH_pHChartControl.Size = new System.Drawing.Size(411, 208);
            this.NaOH_pHChartControl.TabIndex = 22;
            // 
            // HCL_pHChartControl
            // 
            this.HCL_pHChartControl.ChartPrefix = "HCL";
            this.HCL_pHChartControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HCL_pHChartControl.Location = new System.Drawing.Point(3, 3);
            this.HCL_pHChartControl.Name = "HCL_pHChartControl";
            this.HCL_pHChartControl.Size = new System.Drawing.Size(410, 208);
            this.HCL_pHChartControl.TabIndex = 23;
            // 
            // controlPanel
            // 
            this.controlPanel.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Inset;
            this.controlPanel.ColumnCount = 3;
            this.controlPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.controlPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.controlPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.controlPanel.Controls.Add(this.labelStep1, 0, 0);
            this.controlPanel.Controls.Add(this.labelStep2, 1, 0);
            this.controlPanel.Controls.Add(this.groupBoxInitialmV, 0, 1);
            this.controlPanel.Controls.Add(this.labelStep4, 2, 0);
            this.controlPanel.Controls.Add(this.TADosimatSettingsPanel, 1, 1);
            this.controlPanel.Controls.Add(this.OTADosimatSettingsPanel, 2, 1);
            this.controlPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.controlPanel.Location = new System.Drawing.Point(3, 245);
            this.controlPanel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.controlPanel.Name = "controlPanel";
            this.controlPanel.RowCount = 2;
            this.controlPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.controlPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.controlPanel.Size = new System.Drawing.Size(1000, 325);
            this.controlPanel.TabIndex = 1;
            // 
            // labelStep1
            // 
            this.labelStep1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelStep1.AutoEllipsis = true;
            this.labelStep1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStep1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.labelStep1.Location = new System.Drawing.Point(2, 6);
            this.labelStep1.Margin = new System.Windows.Forms.Padding(0);
            this.labelStep1.Name = "labelStep1";
            this.labelStep1.Size = new System.Drawing.Size(90, 16);
            this.labelStep1.TabIndex = 0;
            this.labelStep1.Text = "Step 1: Initial";
            this.labelStep1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelStep2
            // 
            this.labelStep2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelStep2.AutoEllipsis = true;
            this.labelStep2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStep2.ForeColor = System.Drawing.Color.Crimson;
            this.labelStep2.Location = new System.Drawing.Point(255, 6);
            this.labelStep2.Name = "labelStep2";
            this.labelStep2.Size = new System.Drawing.Size(129, 16);
            this.labelStep2.TabIndex = 4;
            this.labelStep2.Text = "Step 2: TA Titration";
            this.labelStep2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBoxInitialmV
            // 
            this.groupBoxInitialmV.Controls.Add(this.buttonCaptureInitialmV);
            this.groupBoxInitialmV.Controls.Add(this.textInitialmV);
            this.groupBoxInitialmV.ForeColor = System.Drawing.Color.Navy;
            this.groupBoxInitialmV.Location = new System.Drawing.Point(5, 32);
            this.groupBoxInitialmV.Name = "groupBoxInitialmV";
            this.groupBoxInitialmV.Size = new System.Drawing.Size(84, 90);
            this.groupBoxInitialmV.TabIndex = 1;
            this.groupBoxInitialmV.TabStop = false;
            this.groupBoxInitialmV.Text = "Initial mV";
            // 
            // buttonCaptureInitialmV
            // 
            this.buttonCaptureInitialmV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.buttonCaptureInitialmV.Location = new System.Drawing.Point(6, 61);
            this.buttonCaptureInitialmV.Name = "buttonCaptureInitialmV";
            this.buttonCaptureInitialmV.Size = new System.Drawing.Size(72, 23);
            this.buttonCaptureInitialmV.TabIndex = 1;
            this.buttonCaptureInitialmV.Text = "Capture";
            this.buttonCaptureInitialmV.UseVisualStyleBackColor = true;
            this.buttonCaptureInitialmV.Click += new System.EventHandler(this.buttonCaptureInitialmV_Click);
            // 
            // textInitialmV
            // 
            this.textInitialmV.Location = new System.Drawing.Point(6, 19);
            this.textInitialmV.Name = "textInitialmV";
            this.textInitialmV.ReadOnly = true;
            this.textInitialmV.Size = new System.Drawing.Size(72, 20);
            this.textInitialmV.TabIndex = 0;
            // 
            // labelStep4
            // 
            this.labelStep4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelStep4.AutoEllipsis = true;
            this.labelStep4.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStep4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.labelStep4.Location = new System.Drawing.Point(703, 6);
            this.labelStep4.Name = "labelStep4";
            this.labelStep4.Size = new System.Drawing.Size(139, 16);
            this.labelStep4.TabIndex = 4;
            this.labelStep4.Text = "Step 3: OTA Titration";
            this.labelStep4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TADosimatSettingsPanel
            // 
            this.TADosimatSettingsPanel.CurrentPHValue = 0D;
            this.TADosimatSettingsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TADosimatSettingsPanel.Location = new System.Drawing.Point(97, 32);
            this.TADosimatSettingsPanel.Name = "TADosimatSettingsPanel";
            this.TADosimatSettingsPanel.RRatioDirection = OTA.DosimatStepSettingPanel.RRATIODIRECTION.UP;
            this.TADosimatSettingsPanel.SettingsPrefix = "TA";
            this.TADosimatSettingsPanel.Size = new System.Drawing.Size(445, 288);
            this.TADosimatSettingsPanel.TabIndex = 5;
            // 
            // OTADosimatSettingsPanel
            // 
            this.OTADosimatSettingsPanel.CurrentPHValue = 0D;
            this.OTADosimatSettingsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OTADosimatSettingsPanel.Location = new System.Drawing.Point(550, 32);
            this.OTADosimatSettingsPanel.Name = "OTADosimatSettingsPanel";
            this.OTADosimatSettingsPanel.RRatioDirection = OTA.DosimatStepSettingPanel.RRATIODIRECTION.DOWN;
            this.OTADosimatSettingsPanel.SettingsPrefix = "OTA";
            this.OTADosimatSettingsPanel.Size = new System.Drawing.Size(445, 288);
            this.OTADosimatSettingsPanel.TabIndex = 6;
            // 
            // WndMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 616);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.MainMenu);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.MainMenu;
            this.MinimumSize = new System.Drawing.Size(970, 655);
            this.Name = "WndMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OTA Software";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.OnLoading);
            this.MainMenu.ResumeLayout(false);
            this.MainMenu.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.mainPanel.ResumeLayout(false);
            this.viewPanel.ResumeLayout(false);
            this.samplePanel.ResumeLayout(false);
            this.sampleValuesGroupBox.ResumeLayout(false);
            this.sampleValuesGroupBox.PerformLayout();
            this.pHChartViewerGroupBox.ResumeLayout(false);
            this.pHChartViewerPanel.ResumeLayout(false);
            this.controlPanel.ResumeLayout(false);
            this.groupBoxInitialmV.ResumeLayout(false);
            this.groupBoxInitialmV.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip MainMenu;
        private System.Windows.Forms.ToolStripMenuItem configToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MainMenuConfigParameterSetup;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpTopicsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MainMenuConfigPortAssginment;
        private System.Windows.Forms.Timer TmrMain;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.TableLayoutPanel mainPanel;
        private System.Windows.Forms.TableLayoutPanel viewPanel;
        private System.Windows.Forms.TableLayoutPanel samplePanel;
        private System.Windows.Forms.GroupBox sampleValuesGroupBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox pHChartViewerGroupBox;
        private System.Windows.Forms.TableLayoutPanel pHChartViewerPanel;
        private System.Windows.Forms.TableLayoutPanel controlPanel;
        private System.Windows.Forms.Label labelStep1;
        private System.Windows.Forms.Label labelStep2;
        private System.Windows.Forms.GroupBox groupBoxInitialmV;
        private System.Windows.Forms.Button buttonCaptureInitialmV;
        private System.Windows.Forms.TextBox textInitialmV;
        private System.Windows.Forms.Label labelStep4;
        private System.Windows.Forms.TextBox textSalinity;
        private System.Windows.Forms.TextBox textSampleT;
        private System.Windows.Forms.TextBox textBottleID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textSampleID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button newSampleButton;
        private DosimatStepSettingPanel TADosimatSettingsPanel;
        private DosimatStepSettingPanel OTADosimatSettingsPanel;
        private ChartControl NaOH_pHChartControl;
        private ChartControl HCL_pHChartControl;
        private System.Windows.Forms.TextBox textSampleM;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textAcidConc;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ToolStripStatusLabel toolStripPHValueLabel;
        private System.Windows.Forms.ToolStripStatusLabel toolStripPHValue;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStepLabel;
        private System.Windows.Forms.ToolStripStatusLabel toolStripPurgingStatusLabel;
        private System.Windows.Forms.ToolStripStatusLabel toolStripPurgingStatus;
    }
}

