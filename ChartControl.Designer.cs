namespace OTA
{
    partial class ChartControl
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.pHChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.pHChart)).BeginInit();
            this.SuspendLayout();
            // 
            // pHChart
            // 
            chartArea1.Name = "pHChartArea";
            this.pHChart.ChartAreas.Add(chartArea1);
            this.pHChart.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.pHChart.Legends.Add(legend1);
            this.pHChart.Location = new System.Drawing.Point(0, 0);
            this.pHChart.Name = "pHChart";
            series1.ChartArea = "pHChartArea";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.FastLine;
            series1.IsVisibleInLegend = false;
            series1.LabelForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            series1.Legend = "Legend1";
            series1.Name = "Graph";
            this.pHChart.Series.Add(series1);
            this.pHChart.Size = new System.Drawing.Size(479, 409);
            this.pHChart.TabIndex = 22;
            this.pHChart.Text = "PhChart";
            title1.Name = "Dosing-pH relation";
            title1.Text = "Dosing-pH relation";
            this.pHChart.Titles.Add(title1);
            // 
            // ChartControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pHChart);
            this.Name = "ChartControl";
            this.Size = new System.Drawing.Size(479, 409);
            this.Load += new System.EventHandler(this.ChartControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pHChart)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart pHChart;
    }
}
