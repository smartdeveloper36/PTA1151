using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;
using System.Threading;
using System.Windows.Forms;
using static OTA.DosimatStepSettingPanel;
using System.Net.NetworkInformation;

namespace OTA
{
    class ThermoOrion720A
    {
        public bool remoteOn()
        {
            this.mPort.WriteLine("rem");
            string response = "";
            bool result = false;
            int count = 0;
            try
            {
                while (count < 5)
                {
                    Thread.Sleep(50);
                    string readMsg = this.mPort.ReadLine();
                    if (string.IsNullOrEmpty(readMsg))
                    {
                        count++;
                    }
                    else
                    {
                        count = 0;
                        response += readMsg;
                        if (response.Contains("rem"))
                        {
                            result = true;
                        }
                    }
                    this.mPort.WriteLine("\n");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error [setRemote]: {e}");
            }
            Console.WriteLine($"===start====: {response}");
            return result;
        }
        private void remoteOff()
        {
            this.mPort.WriteLine("exit");
            string response = "";
            int count = 0;
            try
            {
                while (count < 2)
                {
                    Thread.Sleep(50);
                    string readMsg = this.mPort.ReadLine();
                    if (string.IsNullOrEmpty(readMsg))
                    {
                        count++;
                    }
                    else
                    {
                        count = 0;
                        response += readMsg;
                    }
                    this.mPort.WriteLine("\n");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error [setRemote]: {e}");
            }
            Console.WriteLine($"===end====: {response}");
        }
        public double GetmVValue()
        {
            try
            {
                this.mPort.WriteLine("disp");

                string response = mPort.ReadLine();
                if (response.Trim().ToLower() == "disp")
                {
                    string data = mPort.ReadLine();  // "25.6,mV,25C"
                    string[] parts = data.Split(',');

                    if (parts.Length > 0 && double.TryParse(parts[0], out double mv))
                    {
                        return mv;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error [GetmVValue]: {ex.Message}");
            }
            return double.NaN;
        }
        public void Write(String msg)
        {
            try
            {
                this.mPort.WriteLine(msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Writing error: " + ex.Message, "Warning");
            }
        }
        public string ReadLine()
        {
            string readMsg = this.mPort.ReadLine();
            return readMsg;
        }

        private SerialPort mPort;
        private Boolean isReceiving = false;
        private Thread receivingThread = null;

        private double pHValue = double.NaN;
        private readonly object pHValueLock = new object();
        public ThermoOrion720A(String portName)
        {
            this.mPort = new SerialPort(portName, 1200, Parity.None, 8, StopBits.One);
            this.mPort.NewLine = "\r\n";
            this.mPort.ReadTimeout = 500;
        }
        public void Open()
        {
            if (this.mPort != null && !this.mPort.IsOpen)
            {
                this.mPort.Open();
            }
        }
        public double GetValue()
        {
            lock (pHValueLock)
            {
                return this.pHValue;
            }
        }
        private void DoReceiving()
        {
            while (isReceiving && mPort != null && mPort.IsOpen)
            {
                string response1 = "";
                try
                {
                    int count = 0;
                    mPort.WriteLine("disp");
                    try
                    {
                        while (isReceiving && count < 2)
                        {
                            Thread.Sleep(50);
                            string response = mPort.ReadLine();
                            response1 += response;
                            if (response.Trim().ToLower() == "disp")
                            {
                                Thread.Sleep(50);
                                string data = mPort.ReadLine();  // e.g., "25.6,mV,25C"
                                string[] parts = data.Split(',');
                                response1 += data;
                                if (parts.Length > 0 && double.TryParse(parts[0], out double mv))
                                {
                                    lock (pHValueLock)
                                    {
                                        this.pHValue = mv;
                                    }
                                    Console.WriteLine($"mV: {mv}");
                                }
                                break;
                            }
                            count++;
                            //this.mPort.WriteLine("\n");
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Error [setRemote]: {e}");
                    }
                    Console.WriteLine($"=======: {response1}");
                    Thread.Sleep(50);  // Wait between reads
                }
                catch (TimeoutException)
                {
                    // ignore timeout (no data)
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error [DoReceiving]: {ex.Message}");
                    break;
                }
            }
        }
        public void startGetValueThread()
        {
            if (this.receivingThread != null && this.receivingThread.IsAlive)
                return;
            if (this.mPort.IsOpen)
            {
                this.isReceiving = true;
                this.receivingThread = new Thread(DoReceiving);
                this.receivingThread.IsBackground = true;
                this.receivingThread.Start();
            }
        }
        private void stopThread()
        {
            try
            {
                this.isReceiving = false;

                if (this.receivingThread != null && this.receivingThread.IsAlive)
                {
                    this.receivingThread.Join();  // wait for thread to finish
                    this.receivingThread = null;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Closing comport error: " + e.Message, "Warning!");
            }
        }
        public void Close()
        {
            try
            {
                this.stopThread();
                if (this.mPort != null && this.mPort.IsOpen)
                {
                    this.remoteOff();
                    this.mPort.Close();
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Closing comport error: " + e.Message, "warning!"); ;
            }
        }
    }
}
