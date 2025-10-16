using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OTA
{
    public enum CylinderSize { ml1, ml5, ml10, ml20, ml50 };

    public class DosimatInfo
    {
        private CylinderSize cylSize;
        public CylinderSize CylinderSize
        {
            get { return this.cylSize; }
        }

        private Boolean exchUnit;
        public Boolean ExchangeUnit
        {
            get { return this.exchUnit; }
        }

        private Boolean newExchUnit;
        public Boolean NewExchangeUnit
        {
            get { return this.newExchUnit; }
        }

        private Boolean ready;
        public Boolean Ready
        {
            get { return this.ready; }
        }

        private Boolean vLimReached;
        public Boolean VLimReached
        {
            get { return this.vLimReached; }
        }

        private Boolean wrongCommand;
        public Boolean WrongCommand
        {
            get { return this.wrongCommand; }
        }

        private Boolean paramCorr;
        public Boolean ParameterCorrected
        {
            get { return this.paramCorr; }
        }

        private Boolean repCommand;
        public Boolean RepeatCommandinReady
        {
            get { return this.repCommand; }
        }

        private Boolean cylEmpty;
        public Boolean CylinderEmpty
        {
            get { return this.cylEmpty; }
        }

        private Boolean remOn;
        public Boolean RemoteOn
        {
            get { return this.remOn; }
        }

        private Boolean dataOn;
        public Boolean DataTransferOn
        {
            get { return this.dataOn; }
        }

        private const byte CYLMASK = 0x07; // 0b00000111
        private const byte EXCHUNITMASK = 0x08; // 0b00001000
        private const byte NEWEXCHMASK = 0x10; // 0b00010000
        private const byte READYMASK = 0x20; // 0b00100000
        private const byte VLIMMASK = 0x40; // 0b01000000
        private const byte WRONGMASK = 0x01;
        private const byte PARAMCORRMASK = 0x02;
        private const byte REPCOMMASK = 0x04;
        private const byte CYLEMPMASK = 0x08;
        private const byte REMONMASK = 0x10;
        private const byte DATAONMASK = 0x20;

        public DosimatInfo(byte[] info)
        {
            // Parse First Byte
            if (info.Length == 2)
            {
                byte cylCode = (byte)(info[0] & CYLMASK);
                switch (cylCode)
                {
                    case 0x06:
                        this.cylSize = CylinderSize.ml1;
                        break;
                    case 0x01:
                        this.cylSize = CylinderSize.ml5;
                        break;
                    case 0x07:
                        this.cylSize = CylinderSize.ml10;
                        break;
                    case 0x05:
                        this.cylSize = CylinderSize.ml20;
                        break;
                    case 0x03:
                        this.cylSize = CylinderSize.ml50;
                        break;
                    default:
                        this.cylSize = CylinderSize.ml1;
                        break;
                }
                this.exchUnit = (int)(EXCHUNITMASK & info[0]) != 0;
                this.newExchUnit = (int)(NEWEXCHMASK & info[0]) != 0;
                this.ready = (int)(READYMASK & info[0]) != 0;
                this.vLimReached = (int)(VLIMMASK & info[0]) != 0;

                // Parse Second Byte
                this.wrongCommand = (int)(WRONGMASK & info[1]) != 0;
                this.paramCorr = (int)(PARAMCORRMASK & info[1]) != 0;
                this.repCommand = (int)(REPCOMMASK & info[1]) != 0;
                this.cylEmpty = (int)(CYLEMPMASK & info[1]) != 0;
                this.remOn = (int)(REMONMASK & info[1]) != 0;
                this.dataOn = (int)(DATAONMASK & info[1]) != 0;
            }
            else
            {
                throw new ArgumentException("Info byte array for DosimatInfo constructor must only contain 2 bytes");
            }
        }
    }
}
