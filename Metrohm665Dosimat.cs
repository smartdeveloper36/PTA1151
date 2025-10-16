using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OTA
{

    public enum Metrohm665Mode { DOS, DISR, DISC, PIP, DIL, MDO, MDR, MDC, MPUON, MPUOFF };
    public enum Metrohm665Unit { percent, g, mg, gl, mgl, mol, moll, ml, l, pc, nounit, ppm };

    public class Metrohm665Dosimat
    {
        private SerialPort port;

        public String[] Metrohm665UnitStrings = { "%", "g", "mg", "g/l", "mg/l", "mol", "mol/l", "ml", "l", "/pc", "no unit", "ppm" };

        public bool IsConnected
        {
            get { return this.port.IsOpen; }
        }

        private bool dosing = false;
        public bool IsDosing
        {
            get { return this.dosing; }
        }

        public Metrohm665Dosimat(String port)
        {
            this.port = new SerialPort(port, 9600, Parity.Even, 7, StopBits.One);
            this.port.ReadTimeout = 2000;
            this.port.NewLine = "\r\n";
            this.port.RtsEnable = true;
            this.port.DtrEnable = true;
        }

        public void Connect()
        {
            if (!this.port.IsOpen)
            {
                this.port.Open();
                this.port.WriteLine("");
                this.port.WriteLine("REM ON");
                string msg=this.port.ReadExisting();
            }
        }

        public void Disconnect()
        {
            if (this.port.IsOpen)
            {
                this.port.Close();
            }
        }

        public void Go()
        {
            if (this.port.IsOpen)
            {
                this.port.Write("G");
                //System.Threading.Thread.Sleep(200);
                this.dosing = true;
            }            
        }

        public void Stop()
        {
            if (this.port.IsOpen)
            {
                this.port.Write("S");
                //System.Threading.Thread.Sleep(200);
                this.dosing = false;
            }            
        }

        public void Fill()
        {
            if (this.port.IsOpen)
            {
                this.port.Write("F");
            }
        }

        public void Clear()
        {
            if (this.port.IsOpen)
            {
                this.port.Write("C");
            }
        }

        public DosimatInfo getInformation()
        {
            this.port.Write("I");
            byte[] buf = new byte[2];
            this.port.Read(buf, 0, 2);
            this.port.ReadLine();
            return new DosimatInfo(buf);
        }

        public void setMode(Metrohm665Mode mode)
        {
            String cmd = "";
            switch (mode)
            {
                case Metrohm665Mode.DISR:
                    cmd = "DIR";
                    break;
                case Metrohm665Mode.DISC:
                    cmd = "DIC";
                    break;
                case Metrohm665Mode.MPUON:
                    cmd = "MPU ON";
                    break;
                case Metrohm665Mode.MPUOFF:
                    cmd = "MPU OFF";
                    break;
                default:
                    cmd = Enum.GetName(typeof(Metrohm665Mode), mode);
                    break;
            }
            this.port.WriteLine(cmd);
        }

        public void storeMode(UInt16 address)
        {
            this.port.WriteLine("MST " + address);
        }

        public void recallMode(UInt16 address)
        {
            this.port.WriteLine("MRC " + address);
        }

        public void blankParameter(double blank)
        {
            this.port.WriteLine("PBL " + blank);
        }

        public void factorParameter(double factor)
        {
            this.port.WriteLine("PFA " + factor);
        }

        public void setSampleSize(double size)
        {
            this.port.WriteLine("PSM " + size.ToString("{0:#E+00}"));
        }

        public void setUnit(Metrohm665Unit unit)
        {
            String cmd = "UNI ";
            switch (unit)
            {
                case Metrohm665Unit.nounit:
                    cmd += "J";
                    break;
                case Metrohm665Unit.ppm:
                    cmd += "K";
                    break;
                default:
                    cmd += unit;
                    break;
            }
            this.port.WriteLine(cmd);
        }

        public void setRateUp(double rate)
        {
            this.port.WriteLine("VUP " + rate);
        }

        public void setRateDown(double rate)
        {
            this.port.WriteLine("VDW " + rate);
        }

        public void setRateUpAnalog()
        {
            this.port.WriteLine("VUA");
        }

        public void setRateDownAnalog()
        {
            this.port.WriteLine("VDA");
        }

        public void setDispensingVolume(double volume)
        {
            this.port.WriteLine("VDS " + volume);
        }

        public void setPipettingVolume(double volume)
        {
            this.port.WriteLine("VPI " + volume);
        }

        public void setDilutingVolume(double volume)
        {
            this.port.WriteLine("VDL " + volume);
        }

        public void setSecurityVolume(double volume)
        {
            this.port.WriteLine("VLI " + volume);
        }

        public void setSecurityVolumeOff()
        {
            this.port.WriteLine("VLI OFF");
        }

        public void setAutoFill(bool isOn)
        {
            this.port.WriteLine("AFI " + (isOn ? "ON" : "OFF"));
        }

        public String queryDisplay()
        {
            this.port.WriteLine("QDI");
            return this.port.ReadLine();
        }

        public String queryVolumeValue()
        {
            this.port.WriteLine("QVO");
            return this.port.ReadLine();
        }

        public UInt16 queryPistonPosition()
        {
            UInt16 retVal = 0;
            const UInt16 LOWMASK = 0x0F;
            this.port.WriteLine("QPO");
            byte[] response = new byte[6];
            this.port.Read(response, 0, 6);

            for (int i = 0; i < 4; i++)
            {
                retVal += (UInt16)((response[i] & LOWMASK) << (4 * i));
            }
            return retVal;
        }

        public String queryProgramVersion()
        {
            this.port.WriteLine("QPR");
            return this.port.ReadLine();
        }

        public Metrohm665Mode queryMode()
        {
            this.port.WriteLine("QMO");
            String modeString = this.port.ReadLine();
            String[] modes = Enum.GetNames(typeof(Metrohm665Mode));
            for (int i = 0; i < modes.Length; i++)
            {
                String mode = modes[i];
                if (modes[i] == "DISR")
                {
                    mode = "DIS R";
                }
                else if (modes[i] == "DISC")
                {
                    mode = "DIS C";
                }
                else if (modes[i] == "MPUON")
                {
                    mode = "MPU ON";
                }
                else if (modes[i] == "MPUOFF")
                {
                    mode = "MPU OFF";
                }

                if (modeString.Contains(mode))
                {
                    return (Metrohm665Mode)Enum.Parse(typeof(Metrohm665Mode), modes[i]);
                }
            }

            throw new Exception("Mode Returned from Dosimat Not Recognized.  Received: " + modeString);
        }

        private double queryDoubleValue(String cmd)
        {
            this.port.WriteLine(cmd);
            String value = this.port.ReadLine();
            return Double.Parse(value);
        }

        public double queryBlankValue()
        {
            return this.queryDoubleValue("QPB");
        }

        public double queryFactorValue()
        {
            return this.queryDoubleValue("QPF");
        }

        public double querySampleValue()
        {
            return this.queryDoubleValue("QPS");
        }

        public double queryUpRate()
        {
            return this.queryDoubleValue("QVU");
        }

        public double queryDownRate()
        {
            return this.queryDoubleValue("QVD");
        }

        public bool isUpRateAnalog()
        {
            this.port.WriteLine("QAU");
            String res = this.port.ReadLine();
            return res.Contains("on");
        }

        public bool isDownRateAnalog()
        {
            this.port.WriteLine("QAD");
            String res = this.port.ReadLine();
            return res.Contains("on");
        }

        public double queryDispensingVolume()
        {
            return this.queryDoubleValue("QDS");
        }

        public double queryPipettingVolume()
        {
            return this.queryDoubleValue("QPI");
        }

        public double queryLimitVolume()
        {
            return this.queryDoubleValue("QLI");
        }

        public double queryDilutingVolume()
        {
            return this.queryDoubleValue("QDL");
        }

        public Metrohm665Unit queryUnits()
        {
            Metrohm665Unit retVal = Metrohm665Unit.nounit;
            this.port.WriteLine("QUN");
            String res = this.port.ReadLine();
            for (int i = 0; i < Metrohm665UnitStrings.Length; i++)
            {
                if (res.Equals(Metrohm665UnitStrings[i] + "\r\n"))
                {
                    retVal = (Metrohm665Unit)i;
                    break;
                }
            }
            return retVal;
        }

        public bool queryIsAutoFillOn()
        {
            this.port.WriteLine("QAF");
            String res = this.port.ReadLine();
            return res.Contains("on");
        }
    }
}
