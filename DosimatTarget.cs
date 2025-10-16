using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace OTA
{
    [XmlRoot("DosimatTarget")]
    public class DosimatTarget : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private double target;
        [XmlElement("Target")]
        public double Target
        {
            get { return this.target; }
            set
            {
                this.target = value;
                this.NotifyPropertyChanged("Target(mV)");
            }
        }

        private double rate;
        [XmlElement("Rate")]
        public double Rate
        {
            get { return this.rate; }
            set
            {
                this.rate = value;
                this.NotifyPropertyChanged("Rate(ml/min");
            }
        }

        private int wait;
        [XmlElement("Wait")]
        public int Wait
        {
            get { return this.wait; }
            set
            {
                this.wait = value;
                this.NotifyPropertyChanged("Wait(s)");
            }
        }

        private bool purging;
        [XmlElement("Purging")]
        public bool Purging
        {
            get { return this.purging; }
            set
            {
                this.purging = value;
                this.NotifyPropertyChanged("Purging");
            }
        }

        private double pHValue;
        [XmlElement("PHValue")]
        public double PHValue
        {
            get { return this.pHValue; }
            set
            {
                this.pHValue = value;
                this.NotifyPropertyChanged("PHValue(mV)");
            }
        }

        private string dosing;
        [XmlElement("Dosing")]
        public string Dosing
        {
            get { return this.dosing; }
            set
            {
                this.dosing = value;
                this.NotifyPropertyChanged("Dosing(ml)");
            }
        }
        public DosimatTarget()
        {
            this.target = 0;
            this.rate = 0;
            this.wait = 0;
            this.purging = true;
        }

        public DosimatTarget(double ratio, double rate, int wait, bool purging = true)
        {
            this.target = ratio;
            this.rate = rate;
            this.wait = wait;
            this.purging = purging;
        }

        public void resetStatus()
        {
            this.pHValue = 0;
            this.dosing = "0";
        }

        private void NotifyPropertyChanged(string name)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(name));
        }
    }
}
