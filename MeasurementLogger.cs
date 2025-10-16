using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace OTA
{
    public class Measurement
    {
        public double mV { get; set; }
        public double Volume { get; set; }
        public double MassAcid { get; set; }
        public double F1 { get; set; }
        public double E0Est { get; set; }
        public double TAEst { get; set; }
        public double TA { get; set; }
        public double E0 { get; set; }
        public string timestamp { get; set; }
        public Measurement(double mV, double volume)
        {
            this.mV = mV;
            this.Volume = volume;
            this.MassAcid = 0;
            this.F1 = 0;
            this.E0Est = 0;
            this.TAEst = 0;
            this.E0 = 0;
            this.timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
    }
    public class MeasurementLogger
    {
        private List<Measurement> measurements = new List<Measurement>();
        private string csvFilePath;
        private readonly int maxItemsBeforeSave;
        public MeasurementLogger(string filePath, int maxItems = 1000)
        {
            csvFilePath = filePath;
            maxItemsBeforeSave = maxItems;
            //if (File.Exists(csvFilePath))
            //{
            //    File.WriteAllText(csvFilePath, string.Empty);
            //}
        }
        public void setFilePath(string filePath)
        {
            csvFilePath = filePath;
            //if (File.Exists(csvFilePath))
            //{
            //    File.WriteAllText(csvFilePath, string.Empty);
            //}
        }
        public void AddMeasurement(double mV, double volume)
        {
            try
            {
                measurements.Add(new Measurement(mV, volume));
                if (measurements.Count >= maxItemsBeforeSave)
                {
                    SaveToCsv();
                    measurements.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error Add Measurement", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void InsertHeader(string headerString)
        {
            try
            {
                string dir = Path.GetDirectoryName(csvFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                bool fileExists = File.Exists(csvFilePath);
                using (StreamWriter writer = new StreamWriter(csvFilePath, append: fileExists))
                {
                    writer.WriteLine(headerString);
                }
                Console.WriteLine($"Saved {headerString} to {csvFilePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error saving to CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void InsertStatus(string status)
        {
            try
            {
                string dir = Path.GetDirectoryName(csvFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                bool fileExists = File.Exists(csvFilePath);
                using (StreamWriter writer = new StreamWriter(csvFilePath, append: fileExists))
                {
                    writer.WriteLine(" ");
                    writer.WriteLine($" ,{status},{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}");
                }
                Console.WriteLine($"Saved {status} to {csvFilePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error saving to CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private static double CalculateAcidDensity(double tempAcid)
        {
            return 1.02901 - 1.233e-4 * tempAcid - 3.70e-6 * tempAcid * tempAcid;
        }
        private static double CalculateKS(double Tk, double ionS)
        {
            return Math.Exp(-4276.1 / Tk + 141.328 - 23.093 * Math.Log(Tk) +
                            (-13856 / Tk + 324.57 - 47.986 * Math.Log(Tk)) * Math.Sqrt(ionS) +
                            (35474 / Tk - 771.54 + 114.723 * Math.Log(Tk)) * ionS -
                            (2698 / Tk) * Math.Pow(ionS, 1.5) +
                            (1776 / Tk) * Math.Pow(ionS, 2) +
                            Math.Log(1 - 0.001005 * ionS));
        }

        private static double CalculateKH(double Tk, double salinity)
        {
            return Math.Exp(874 / Tk - 9.68 + 0.111 * Math.Sqrt(salinity));
        }
        private static (double, double) PerformRegression(double[] F1, double[] massAcid)
        {
            if (F1.Length != massAcid.Length || F1.Length < 2)
                throw new ArgumentException("Arrays must have the same length and at least 2 points");

            int n = F1.Length;
            double sumX = massAcid.Sum();
            double sumY = F1.Sum();
            double sumXY = massAcid.Zip(F1, (x, y) => x * y).Sum();
            double sumXX = massAcid.Sum(x => x * x);

            // Calculate slope (m) and y-intercept (b) using least squares method
            // y = mx + b
            double slope = (n * sumXY - sumX * sumY) / (n * sumXX - sumX * sumX);
            double yIntercept = (sumY - slope * sumX) / n;

            return (slope, yIntercept);
        }
        private static double[] Optimize(Func<double[], double> h, double[] inputs, double[] inputLower, double[] inputUpper)
        {
            // Simple gradient descent optimization
            double[] x = (double[])inputs.Clone();
            double[] bestX = (double[])x.Clone();
            double bestValue = h(x);
            
            double learningRate = 0.01;
            double epsilon = 1e-8;
            int maxIterations = 1000;
            
            for (int iter = 0; iter < maxIterations; iter++)
            {
                double[] gradient = new double[x.Length];
                
                // Calculate numerical gradient
                for (int i = 0; i < x.Length; i++)
                {
                    double[] xPlus = (double[])x.Clone();
                    double[] xMinus = (double[])x.Clone();
                    
                    xPlus[i] += epsilon;
                    xMinus[i] -= epsilon;
                    
                    gradient[i] = (h(xPlus) - h(xMinus)) / (2 * epsilon);
                }
                
                // Update parameters
                for (int i = 0; i < x.Length; i++)
                {
                    x[i] -= learningRate * gradient[i];
                    
                    // Apply bounds
                    if (x[i] < inputLower[i]) x[i] = inputLower[i];
                    if (x[i] > inputUpper[i]) x[i] = inputUpper[i];
                }
                
                // Check if this is the best solution so far
                double currentValue = h(x);
                if (currentValue < bestValue)
                {
                    bestValue = currentValue;
                    bestX = (double[])x.Clone();
                }
                
                // Check convergence
                double gradientMagnitude = Math.Sqrt(gradient.Sum(g => g * g));
                if (gradientMagnitude < epsilon)
                    break;
            }
            
            return bestX;
        }
        private static double[] CalculateE0Est(double[] E, double NF, double[] massAcid, double acidC, double mass, double AT_est)
        {
            return E.Select(e => e - NF * Math.Log(((massAcid.Sum() * acidC) - (mass * AT_est)) / (mass + massAcid.Sum()))).ToArray();
        }

        private static double SumsqCalc(double[] x, double[] massAcid, double[] H, double ST, double KS, double Z, double sampleM, double acidConc, double FT, double KH)
        {
            double AT = x[0];
            double f = x[1];
            
            double sumsq = 0;
            for (int i = 0; i < massAcid.Length; i++)
            {
                double totalMass = sampleM + massAcid.Take(i + 1).Sum();
                double currentAT = (sampleM * AT - massAcid.Take(i + 1).Sum() * acidConc) / totalMass;
                
                // Calculate theoretical H+ concentration
                double hCalc = (-currentAT + Math.Sqrt(currentAT * currentAT + 4 * KS * ST / Z)) / 2;
                
                // Calculate residual
                double residual = H[i] - f * hCalc;
                sumsq += residual * residual;
            }
            
            return sumsq;
        }
        public void TitratorTACalc(double sampleM, double sampleT, double salinity, double acidConc)
        {
            double R = 8.314472;
            double F = 96485.3399;
            double Tk = sampleT + 273.15; // Sample Temp in Kelvin
            double acidDensity = CalculateAcidDensity(sampleT);
            double NF = R*Tk/F;
            double ionS = 19.924 * (salinity / (1000 - (1.005 * salinity)));
            double KS = CalculateKS(Tk, ionS);
            double KH = CalculateKH(Tk, salinity);
            double ST = 0.02824 * salinity / 35;
            double FT = 0.00007 * salinity / 35;
            double Z = 1 + ST / KS;

            double[] E = measurements.Select(m => m.mV).ToArray();
            double[] volAcid = measurements.Select(m => m.Volume).ToArray();


            E = E.Select(e => e / 1000).ToArray(); // electrode reading in V
            double[] massAcid = volAcid.Select(volume => acidDensity * volume).ToArray(); // mass of acid dispensed, in g
            double[] F1 = massAcid.Zip(E, (mass, e) => (mass + massAcid.Sum()) * Math.Exp(e / NF)).ToArray();
            var regressionResult = PerformRegression(F1, massAcid);
            double slope = regressionResult.Item1;
            double yIntercept = regressionResult.Item2;
            double eqPt = (-1 * yIntercept) / slope;
            double AT_est = (eqPt * acidConc) / sampleM;
            double[] E0_est = CalculateE0Est(E, NF, massAcid, acidConc, sampleM, AT_est);
            double E0_mean = Math.Round(E0_est.Average(), 4);
            double[] H = E.Select(e => Math.Exp((e - E0_mean) / NF)).ToArray();
            double f_est = 1;

            var inputs = new double[] { AT_est, f_est };
            var h = new Func<double[], double>(x => SumsqCalc(x, massAcid, H, ST, KS, Z, sampleM, acidConc, FT, KH));
            var inputUpper = new double[] { AT_est + 20, f_est + 0.5 };
            var inputLower = new double[] { AT_est - 20, f_est - 0.5 };
            var outputsCon = Optimize(h, inputs, inputLower, inputUpper);
            double E0 = E0_mean + 59.16 / (1000 * Math.Log(10)) * Math.Log(outputsCon[1]);
            
            // Store the final results
            double finalTA = outputsCon[0];
            double finalE0 = E0;
            
            // Update measurements with calculated values
            for (int i = 0; i < measurements.Count; i++)
            {
                measurements[i].MassAcid = massAcid[i];
                measurements[i].F1 = F1[i];
                measurements[i].E0Est = E0_est[i];
                measurements[i].TAEst = AT_est;
                measurements[i].TA = finalTA;
                measurements[i].E0 = finalE0;
            }
        }
        public void SaveAllToCsv()
        {
            try
            {
                string dir = Path.GetDirectoryName(csvFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                bool fileExists = File.Exists(csvFilePath);
                using (StreamWriter writer = new StreamWriter(csvFilePath, append: fileExists))
                {
                    //if (!fileExists)
                    {
                        writer.WriteLine("PH(mV),Volume(ml),Mass_Acid(g),F1, E0Est, TAEst, TA, E0, Timestamp");
                    }
                    foreach (var measurement in measurements)
                    {
                        writer.WriteLine($"{measurement.mV},{measurement.Volume},{measurement.MassAcid},{measurement.F1},{measurement.E0Est},{measurement.TAEst},{measurement.TA},{measurement.E0},{measurement.timestamp}");
                    }
                }
                Console.WriteLine($"Saved {measurements.Count} measurements to {csvFilePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error saving to CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void SaveToCsv()
        {
            try
            {
                string dir = Path.GetDirectoryName(csvFilePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                bool fileExists = File.Exists(csvFilePath);
                using (StreamWriter writer = new StreamWriter(csvFilePath, append: fileExists))
                {
                    //if (!fileExists)
                    {
                        writer.WriteLine("PH(mV),Volume(ml),Timestamp");
                    }
                    foreach (var measurement in measurements)
                    {
                        writer.WriteLine($"{measurement.mV},{measurement.Volume},{measurement.timestamp}");
                    }
                }
                Console.WriteLine($"Saved {measurements.Count} measurements to {csvFilePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error saving to CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void Flush(bool isAll = false)
        {
            try
            {
                if (measurements.Count > 0)
                {
                    if (isAll)
                    {
                        SaveAllToCsv();
                    }
                    else
                    {
                        SaveToCsv();
                    }
                    measurements.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error Flush", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
