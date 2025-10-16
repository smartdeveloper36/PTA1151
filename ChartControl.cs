using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace OTA
{
    public partial class ChartControl: UserControl
    {
        String chartPrefix = "";
        public String ChartPrefix
        {
            get { return this.chartPrefix; }
            set { this.chartPrefix = value; }
        }

        DataTable dosingPhTable;

        private StripLine verticalCursorLine;

        private TextAnnotation lastPointAnnotation;
        private TextAnnotation cursorPointAnnotation;
        public ChartControl()
        {
            InitializeComponent();
            InitializeDosingPhDataTable();
        }
        private void InitializeDosingPhDataTable()
        {
            this.dosingPhTable = new DataTable("DosingPh");
            this.pHChart.DataSource = this.dosingPhTable;
            this.dosingPhTable.Columns.Add(new DataColumn("Dosing", typeof(double)));
            this.dosingPhTable.Columns.Add(new DataColumn("Ph", typeof(double)));

            this.pHChart.BorderlineColor = Color.Black;

            // Enable grid lines for better readability
            this.pHChart.ChartAreas[0].AxisX.MajorGrid.Enabled = true;
            this.pHChart.ChartAreas[0].AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            this.pHChart.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.LightGray;
            this.pHChart.ChartAreas[0].AxisY.MajorGrid.Enabled = true;
            this.pHChart.ChartAreas[0].AxisY.MajorGrid.LineDashStyle = ChartDashStyle.DashDot;
            this.pHChart.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.Gray;

            pHChart.ChartAreas[0].AxisX.Interval = 1;
            pHChart.ChartAreas[0].AxisY.Interval = 20;

            // Set axis titles
            this.pHChart.ChartAreas[0].AxisX.Title = "Dosing Volume (mL)";
            this.pHChart.ChartAreas[0].AxisY.Title = "PH Value (mV)";

            // Configure series
            if (this.pHChart.Series.Count > 0)
            {
                this.pHChart.Series[0].XValueMember = "Dosing";
                this.pHChart.Series[0].YValueMembers = "Ph";
                this.pHChart.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                this.pHChart.Series[0].MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            }

            // Add a strip line at y=0
            StripLine stripLine = new StripLine();
            stripLine.Interval = 0;
            stripLine.IntervalOffset = 0;
            stripLine.StripWidth = 0.1;
            stripLine.BackColor = Color.Black;

            // Add the strip line to the Y axis
            pHChart.ChartAreas[0].AxisY.StripLines.Add(stripLine);

            // Initialize vertical cursor line
            verticalCursorLine = new StripLine();
            verticalCursorLine.BorderColor = Color.DarkCyan;
            verticalCursorLine.BorderWidth = 1;
            verticalCursorLine.BorderDashStyle = ChartDashStyle.Dash;
            verticalCursorLine.Interval = 0;
            verticalCursorLine.IntervalOffset = 0;
            verticalCursorLine.StripWidth = 0;

            // Initialize point value annotation
            lastPointAnnotation = new TextAnnotation();
            lastPointAnnotation.ForeColor = Color.DarkBlue;
            lastPointAnnotation.Font = new Font("Arial", 9, FontStyle.Bold);
            lastPointAnnotation.AnchorX = 0;
            lastPointAnnotation.AnchorY = 0;
            lastPointAnnotation.AxisX = pHChart.ChartAreas[0].AxisX;
            lastPointAnnotation.AxisY = pHChart.ChartAreas[0].AxisY;
            // Add annotation to chart
            pHChart.Annotations.Add(lastPointAnnotation);

            // Initialize point value annotation
            cursorPointAnnotation = new TextAnnotation();
            cursorPointAnnotation.ForeColor = Color.DarkRed;
            cursorPointAnnotation.Font = new Font("Arial", 9, FontStyle.Bold);
            cursorPointAnnotation.AnchorX = 0;
            cursorPointAnnotation.AnchorY = 0;
            cursorPointAnnotation.AxisX = pHChart.ChartAreas[0].AxisX;
            cursorPointAnnotation.AxisY = pHChart.ChartAreas[0].AxisY;
            // Add annotation to chart
            pHChart.Annotations.Add(cursorPointAnnotation);
        }
        public void initData()
        {
            this.pHChart.Titles[0].Text = $"Dosing [{this.chartPrefix}]-pH relation";

            // Configure chart for displaying totalDispensedVolume vs mV values
            this.pHChart.ChartAreas[0].AxisX.Minimum = 0;
            this.pHChart.ChartAreas[0].AxisX.Maximum = 1;
            this.pHChart.ChartAreas[0].AxisY.Minimum = -100; // Allow for negative mV values
            this.pHChart.ChartAreas[0].AxisY.Maximum = 200;

            dosingPhTable.Rows.Clear();


            lastPointAnnotation.Text = $"";
            verticalCursorLine.IntervalOffset = 0;
            cursorPointAnnotation.Text = $"";

            setChartData(0, 0, false);
            //setChartData(0.5, 100, false);
            //setChartData(3.291, -11.4, false);
            //setChartData(250.291, -11.4, false);
            //setChartData(353.234, 123.8, false);
        }
        private void pHChart_MouseClick(object sender, MouseEventArgs e)
        {
            // Get the chart area position
            ChartArea chartArea = pHChart.ChartAreas[0];

            // Convert mouse position to chart coordinates
            double xValue = chartArea.AxisX.PixelPositionToValue(e.X);

            // Find the nearest data point
            DataPoint closestPoint = null;
            double minDistance = double.MaxValue;
            if (pHChart.Series[0].Points.Count == 1)
                return;

            foreach (DataPoint point in pHChart.Series[0].Points)
            {
                double distance = Math.Abs(point.XValue - xValue);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestPoint = point;
                }
            }

            if (closestPoint != null)
            {
                // Remove existing vertical line if any
                chartArea.AxisX.StripLines.Clear();

                // Set the vertical line at the x-value of the closest point
                verticalCursorLine.IntervalOffset = closestPoint.XValue;
                verticalCursorLine.StripWidth = 0; // Small width for the line

                // Add the vertical line to the chart
                chartArea.AxisX.StripLines.Add(verticalCursorLine);

                // Update the annotation with point values
                cursorPointAnnotation.Text = $"({closestPoint.XValue:F3}, {closestPoint.YValues[0]:F1})";

                // Position the annotation near the data point
                cursorPointAnnotation.AnchorX = closestPoint.XValue;
                cursorPointAnnotation.AnchorY = closestPoint.YValues[0];
                //cursorPointAnnotation.X = closestPoint.XValue;
                //cursorPointAnnotation.Y = closestPoint.YValues[0] + 10; // Offset to avoid overlapping with the point

                // Refresh the chart
                pHChart.Invalidate();
            }
        }
        public void setChartData(double x, double y, bool isShowValue = true)
        {
            if (dosingPhTable.Rows.Count > 0 && dosingPhTable.Rows[dosingPhTable.Rows.Count - 1]["Dosing"].Equals(x))
            {
                dosingPhTable.Rows[dosingPhTable.Rows.Count - 1]["Ph"] = y;
            }
            else
            {
                if (dosingPhTable.Rows.Count == 1 && dosingPhTable.Rows[0]["Dosing"].Equals(0.0) && dosingPhTable.Rows[0]["Ph"].Equals(0.0))
                {
                    dosingPhTable.Rows.Clear();
                }
                DataRow newRow = dosingPhTable.NewRow();
                newRow["Dosing"] = x;
                newRow["Ph"] = y;
                this.dosingPhTable.Rows.Add(newRow);

                // Update chart axis limits if needed
                if (x > pHChart.ChartAreas[0].AxisX.Maximum)
                {

                    double currentMin = pHChart.ChartAreas[0].AxisX.Minimum;
                    int currentMax = (int)x + 1;// (((int)(x - currentMax) + 10) / 10) * 10;

                    // Shift the Y-axis range up by 50 units
                    pHChart.ChartAreas[0].AxisX.Maximum = currentMax;
                    pHChart.ChartAreas[0].AxisX.Minimum = Math.Max(currentMax - 10, 0);
                }
            }
            // If y value exceeds current maximum, shift the Y-axis range up by 50 units
            if (y > pHChart.ChartAreas[0].AxisY.Maximum)
            {
                int movingY = ((int)(y + 10) / 10) * 10;

                pHChart.ChartAreas[0].AxisY.Maximum = movingY;
            }
            if (y < pHChart.ChartAreas[0].AxisY.Minimum)
            {
                int movingY = ((int)(y - 10) / 10) * 10;

                pHChart.ChartAreas[0].AxisY.Minimum = movingY;
            }
            if (isShowValue)
            {
                lastPointAnnotation.Text = $"({x}, {y})";
                lastPointAnnotation.AnchorX = x;
                lastPointAnnotation.AnchorY = y;
            }
            this.pHChart.DataBind();
        }

        private void ChartControl_Load(object sender, EventArgs e)
        {
            initData();
            pHChart.MouseClick += new MouseEventHandler(pHChart_MouseClick);
        }
    }
}
