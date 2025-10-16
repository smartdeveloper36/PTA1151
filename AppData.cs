using System;
using System.IO;
using System.Xml.Serialization;

/*
Class names defined here should be post-fixed with "Config"
This is in order to avoid conflicts with other "Device" class definitions

Class properties need to implement get & set in order to be written properly to the xml file
*/

namespace OTA
{
    public class AppDataManager
    {
        private readonly string mOutputFilePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + 
            "\\" + Globals.APP_NAME  + "\\" + Globals.APP_OUTPUT_FILENAME;
        public string OutputFilePath
        { get { return mOutputFilePath; } }
        private OTAConfig mDataStruct = new OTAConfig();
        public OTAConfig Config
        {
            get { return mDataStruct; }
            set { mDataStruct = value; }
        }
    }
    //Hardware-related settings
    [Serializable()]
    public class OTAConfig
    {
        private AppConfig mApp = new AppConfig();
        private HardwareConfig mHardware = new HardwareConfig();
        public AppConfig App
        {
            get { return mApp; }
            set { mApp = value; }
        }
        public HardwareConfig Hardware
        {
            get { return mHardware; }
            set { mHardware = value; }
        }
    }
    [Serializable()]
    public class AppConfig
    {
        public bool StartMaximized { get; set; }
        public string OutputDataFileNamePath { get; set; }
    }
    [Serializable()]
    public class HardwareConfig
    {
        private Metrohm665DosimatConfig mMetrohm665Dosimat = new Metrohm665DosimatConfig();
        private ThermoOrion720AConfig mThermoOrion720A = new ThermoOrion720AConfig();
        public Metrohm665DosimatConfig Phmeter
        {
            get { return mMetrohm665Dosimat; }
            set { mMetrohm665Dosimat = value; }
        }
        public ThermoOrion720AConfig AcidDosimat
        {
            get { return mThermoOrion720A; }
            set { mThermoOrion720A = value; }
        }
    }
    [Serializable()]
    public class Metrohm665DosimatConfig
    {
        public string PortName { get; set; }
    }
    [Serializable()]
    public class ThermoOrion720AConfig
    {
        public string PortName { get; set; }
    }
}
