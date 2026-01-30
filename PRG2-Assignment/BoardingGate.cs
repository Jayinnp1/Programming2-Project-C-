//==========================================================
// Student Number : S10270577B
// Student Name : Jay Tan Chee Leong
// Partner Name : Khoo Zhi Xian
//==========================================================



using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRG2_Assignment
{
    internal class BoardingGate
    {
        private string gateName;
        public string GateName { get;set; }

        private bool supportsCFFT;
        public bool SupportsCFFT { get; set; }
        private bool supportsDDJB;
        public bool SupportsDDJB { get; set; }
        private bool supportsLWTT;
        public bool SupportsLWTT { get; set; }
        private Flight flight;
        public Flight Flight { get; set; }

        public BoardingGate() { }

        public BoardingGate(string gn, bool cfft, bool ddjb, bool lwtt, Flight f)
        {
            GateName = gn;
            SupportsCFFT = cfft;
            SupportsDDJB = ddjb;
            SupportsLWTT = lwtt;
            Flight = null;
        }

        public double CalculateFees()
        {
            double cf = 0;
            return cf;
        }

        public override string ToString() 
        {
            return "GateName: " + GateName + " SupportsCFFT: " + SupportsCFFT + " SupportsDDJB: " + SupportsDDJB + " SupportsLWTT: " + SupportsLWTT + " Flight: " + Flight;
        }

    }
}
