namespace OTA
{
    partial class WndPortAssignment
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WndPortAssignment));
            this.groupDevices = new System.Windows.Forms.GroupBox();
            this.cbxAcidDosimatPort = new System.Windows.Forms.ComboBox();
            this.labelBaseDosimatPort = new System.Windows.Forms.Label();
            this.labelAcidDosimatPort = new System.Windows.Forms.Label();
            this.labelRelayBoardPort = new System.Windows.Forms.Label();
            this.labelpHmeterPort = new System.Windows.Forms.Label();
            this.cbxRelayBoardPort = new System.Windows.Forms.ComboBox();
            this.cbxBaseDosimatPort = new System.Windows.Forms.ComboBox();
            this.cbxPHmeterPort = new System.Windows.Forms.ComboBox();
            this.btnPortAssignmentOK = new System.Windows.Forms.Button();
            this.btnPortAssignmentCancel = new System.Windows.Forms.Button();
            this.groupDevices.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupDevices
            // 
            this.groupDevices.Controls.Add(this.cbxAcidDosimatPort);
            this.groupDevices.Controls.Add(this.labelBaseDosimatPort);
            this.groupDevices.Controls.Add(this.labelAcidDosimatPort);
            this.groupDevices.Controls.Add(this.labelRelayBoardPort);
            this.groupDevices.Controls.Add(this.labelpHmeterPort);
            this.groupDevices.Controls.Add(this.cbxRelayBoardPort);
            this.groupDevices.Controls.Add(this.cbxBaseDosimatPort);
            this.groupDevices.Controls.Add(this.cbxPHmeterPort);
            this.groupDevices.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.groupDevices.Location = new System.Drawing.Point(15, 15);
            this.groupDevices.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupDevices.Name = "groupDevices";
            this.groupDevices.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupDevices.Size = new System.Drawing.Size(220, 283);
            this.groupDevices.TabIndex = 0;
            this.groupDevices.TabStop = false;
            this.groupDevices.Text = "Devices";
            // 
            // cbxAcidDosimatPort
            // 
            this.cbxAcidDosimatPort.FormattingEnabled = true;
            this.cbxAcidDosimatPort.Location = new System.Drawing.Point(29, 175);
            this.cbxAcidDosimatPort.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbxAcidDosimatPort.Name = "cbxAcidDosimatPort";
            this.cbxAcidDosimatPort.Size = new System.Drawing.Size(169, 28);
            this.cbxAcidDosimatPort.TabIndex = 2;
            this.cbxAcidDosimatPort.DropDown += new System.EventHandler(this.cbxAcidDosimatPort_DropDown);
            // 
            // labelBaseDosimatPort
            // 
            this.labelBaseDosimatPort.AutoSize = true;
            this.labelBaseDosimatPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.labelBaseDosimatPort.Location = new System.Drawing.Point(25, 211);
            this.labelBaseDosimatPort.Name = "labelBaseDosimatPort";
            this.labelBaseDosimatPort.Size = new System.Drawing.Size(146, 20);
            this.labelBaseDosimatPort.TabIndex = 1;
            this.labelBaseDosimatPort.Text = "Base Dosimat Port:";
            // 
            // labelAcidDosimatPort
            // 
            this.labelAcidDosimatPort.AutoSize = true;
            this.labelAcidDosimatPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.labelAcidDosimatPort.Location = new System.Drawing.Point(23, 150);
            this.labelAcidDosimatPort.Name = "labelAcidDosimatPort";
            this.labelAcidDosimatPort.Size = new System.Drawing.Size(140, 20);
            this.labelAcidDosimatPort.TabIndex = 1;
            this.labelAcidDosimatPort.Text = "Acid Dosimat Port:";
            // 
            // labelRelayBoardPort
            // 
            this.labelRelayBoardPort.AutoSize = true;
            this.labelRelayBoardPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.labelRelayBoardPort.Location = new System.Drawing.Point(23, 89);
            this.labelRelayBoardPort.Name = "labelRelayBoardPort";
            this.labelRelayBoardPort.Size = new System.Drawing.Size(133, 20);
            this.labelRelayBoardPort.TabIndex = 1;
            this.labelRelayBoardPort.Text = "Relay Board Port:";
            // 
            // labelpHmeterPort
            // 
            this.labelpHmeterPort.AutoSize = true;
            this.labelpHmeterPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.labelpHmeterPort.Location = new System.Drawing.Point(21, 28);
            this.labelpHmeterPort.Name = "labelpHmeterPort";
            this.labelpHmeterPort.Size = new System.Drawing.Size(113, 20);
            this.labelpHmeterPort.TabIndex = 1;
            this.labelpHmeterPort.Text = "PH Meter Port:";
            // 
            // cbxRelayBoardPort
            // 
            this.cbxRelayBoardPort.FormattingEnabled = true;
            this.cbxRelayBoardPort.Location = new System.Drawing.Point(27, 114);
            this.cbxRelayBoardPort.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbxRelayBoardPort.Name = "cbxRelayBoardPort";
            this.cbxRelayBoardPort.Size = new System.Drawing.Size(171, 28);
            this.cbxRelayBoardPort.TabIndex = 1;
            this.cbxRelayBoardPort.DropDown += new System.EventHandler(this.cbxRelayBoardPort_DropDown);
            // 
            // cbxBaseDosimatPort
            // 
            this.cbxBaseDosimatPort.FormattingEnabled = true;
            this.cbxBaseDosimatPort.Location = new System.Drawing.Point(29, 236);
            this.cbxBaseDosimatPort.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbxBaseDosimatPort.Name = "cbxBaseDosimatPort";
            this.cbxBaseDosimatPort.Size = new System.Drawing.Size(171, 28);
            this.cbxBaseDosimatPort.TabIndex = 3;
            this.cbxBaseDosimatPort.DropDown += new System.EventHandler(this.cbxBaseDosimatPort_DropDown);
            // 
            // cbxPHmeterPort
            // 
            this.cbxPHmeterPort.FormattingEnabled = true;
            this.cbxPHmeterPort.Location = new System.Drawing.Point(25, 53);
            this.cbxPHmeterPort.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbxPHmeterPort.Name = "cbxPHmeterPort";
            this.cbxPHmeterPort.Size = new System.Drawing.Size(171, 28);
            this.cbxPHmeterPort.TabIndex = 0;
            this.cbxPHmeterPort.DropDown += new System.EventHandler(this.cbxPhmeterPort_DropDown);
            // 
            // btnPortAssignmentOK
            // 
            this.btnPortAssignmentOK.ForeColor = System.Drawing.Color.Navy;
            this.btnPortAssignmentOK.Location = new System.Drawing.Point(13, 308);
            this.btnPortAssignmentOK.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPortAssignmentOK.Name = "btnPortAssignmentOK";
            this.btnPortAssignmentOK.Size = new System.Drawing.Size(98, 35);
            this.btnPortAssignmentOK.TabIndex = 4;
            this.btnPortAssignmentOK.Text = "OK";
            this.btnPortAssignmentOK.UseVisualStyleBackColor = true;
            this.btnPortAssignmentOK.Click += new System.EventHandler(this.btnPortAssignmentOK_Click);
            // 
            // btnPortAssignmentCancel
            // 
            this.btnPortAssignmentCancel.Location = new System.Drawing.Point(137, 308);
            this.btnPortAssignmentCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPortAssignmentCancel.Name = "btnPortAssignmentCancel";
            this.btnPortAssignmentCancel.Size = new System.Drawing.Size(98, 35);
            this.btnPortAssignmentCancel.TabIndex = 5;
            this.btnPortAssignmentCancel.Text = "Cancel";
            this.btnPortAssignmentCancel.UseVisualStyleBackColor = true;
            this.btnPortAssignmentCancel.Click += new System.EventHandler(this.btnPortAssignmentCancel_Click);
            // 
            // WndPortAssignment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(251, 356);
            this.Controls.Add(this.btnPortAssignmentCancel);
            this.Controls.Add(this.btnPortAssignmentOK);
            this.Controls.Add(this.groupDevices);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "WndPortAssignment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Port Assignment";
            this.Load += new System.EventHandler(this.WndPortAssignment_Load);
            this.groupDevices.ResumeLayout(false);
            this.groupDevices.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupDevices;
        private System.Windows.Forms.ComboBox cbxPHmeterPort;
        private System.Windows.Forms.ComboBox cbxAcidDosimatPort;
        private System.Windows.Forms.Button btnPortAssignmentOK;
        private System.Windows.Forms.Button btnPortAssignmentCancel;
        private System.Windows.Forms.Label labelAcidDosimatPort;
        private System.Windows.Forms.Label labelpHmeterPort;
        private System.Windows.Forms.ComboBox cbxBaseDosimatPort;
        private System.Windows.Forms.Label labelBaseDosimatPort;
        private System.Windows.Forms.Label labelRelayBoardPort;
        private System.Windows.Forms.ComboBox cbxRelayBoardPort;
    }
}