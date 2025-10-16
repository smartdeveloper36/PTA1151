namespace OTA
{
    partial class WndParameterSetup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WndParameterSetup));
            this.stepVolumeSetBtn = new System.Windows.Forms.Button();
            this.stepVolumeCancelBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ctlDosimatFillingSpeed = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.btnFilePath = new System.Windows.Forms.Button();
            this.textFilePath = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ctlWaitTime = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ctlDosimatFillingSpeed)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ctlWaitTime)).BeginInit();
            this.SuspendLayout();
            // 
            // stepVolumeSetBtn
            // 
            this.stepVolumeSetBtn.ForeColor = System.Drawing.Color.Navy;
            this.stepVolumeSetBtn.Location = new System.Drawing.Point(55, 243);
            this.stepVolumeSetBtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.stepVolumeSetBtn.Name = "stepVolumeSetBtn";
            this.stepVolumeSetBtn.Size = new System.Drawing.Size(112, 35);
            this.stepVolumeSetBtn.TabIndex = 10;
            this.stepVolumeSetBtn.Text = "Set";
            this.stepVolumeSetBtn.UseVisualStyleBackColor = true;
            this.stepVolumeSetBtn.Click += new System.EventHandler(this.stepVolumeSetBtn_Click);
            // 
            // stepVolumeCancelBtn
            // 
            this.stepVolumeCancelBtn.Location = new System.Drawing.Point(199, 243);
            this.stepVolumeCancelBtn.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.stepVolumeCancelBtn.Name = "stepVolumeCancelBtn";
            this.stepVolumeCancelBtn.Size = new System.Drawing.Size(112, 35);
            this.stepVolumeCancelBtn.TabIndex = 11;
            this.stepVolumeCancelBtn.Text = "Cancel";
            this.stepVolumeCancelBtn.UseVisualStyleBackColor = true;
            this.stepVolumeCancelBtn.Click += new System.EventHandler(this.stepVolumeCancelBtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label1.Location = new System.Drawing.Point(15, 35);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Filling Rate:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ctlDosimatFillingSpeed);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.groupBox1.Location = new System.Drawing.Point(26, 23);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(285, 74);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Dosimat";
            // 
            // ctlDosimatFillingSpeed
            // 
            this.ctlDosimatFillingSpeed.DecimalPlaces = 2;
            this.ctlDosimatFillingSpeed.Location = new System.Drawing.Point(110, 32);
            this.ctlDosimatFillingSpeed.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ctlDosimatFillingSpeed.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.ctlDosimatFillingSpeed.Name = "ctlDosimatFillingSpeed";
            this.ctlDosimatFillingSpeed.Size = new System.Drawing.Size(99, 26);
            this.ctlDosimatFillingSpeed.TabIndex = 5;
            this.ctlDosimatFillingSpeed.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ctlDosimatFillingSpeed.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(215, 39);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 16);
            this.label2.TabIndex = 10;
            this.label2.Text = "mL/min";
            // 
            // btnFilePath
            // 
            this.btnFilePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnFilePath.Location = new System.Drawing.Point(26, 195);
            this.btnFilePath.Name = "btnFilePath";
            this.btnFilePath.Size = new System.Drawing.Size(80, 28);
            this.btnFilePath.TabIndex = 8;
            this.btnFilePath.Text = "File Path";
            this.btnFilePath.UseVisualStyleBackColor = true;
            this.btnFilePath.Click += new System.EventHandler(this.btnFilePath_Click);
            // 
            // textFilePath
            // 
            this.textFilePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.textFilePath.Location = new System.Drawing.Point(112, 196);
            this.textFilePath.Name = "textFilePath";
            this.textFilePath.ReadOnly = true;
            this.textFilePath.Size = new System.Drawing.Size(199, 26);
            this.textFilePath.TabIndex = 9;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ctlWaitTime);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.groupBox2.Location = new System.Drawing.Point(26, 107);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Size = new System.Drawing.Size(285, 74);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Purging";
            // 
            // ctlWaitTime
            // 
            this.ctlWaitTime.Location = new System.Drawing.Point(109, 32);
            this.ctlWaitTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.ctlWaitTime.Name = "ctlWaitTime";
            this.ctlWaitTime.Size = new System.Drawing.Size(99, 26);
            this.ctlWaitTime.TabIndex = 11;
            this.ctlWaitTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ctlWaitTime.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(215, 39);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "seconds";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label3.Location = new System.Drawing.Point(15, 35);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(83, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "Wait Time:";
            // 
            // WndParameterSetup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(337, 299);
            this.Controls.Add(this.textFilePath);
            this.Controls.Add(this.btnFilePath);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.stepVolumeCancelBtn);
            this.Controls.Add(this.stepVolumeSetBtn);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "WndParameterSetup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Parameter Setup";
            this.Load += new System.EventHandler(this.WndStepVolumeConfig_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ctlDosimatFillingSpeed)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ctlWaitTime)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button stepVolumeSetBtn;
        private System.Windows.Forms.Button stepVolumeCancelBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown ctlDosimatFillingSpeed;
        private System.Windows.Forms.Button btnFilePath;
        private System.Windows.Forms.TextBox textFilePath;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown ctlWaitTime;
    }
}