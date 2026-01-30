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
    internal class  Flight:IComparable<Flight>
    {
        private string flightNumber;
        public string FlightNumber { get; set; }
        private string origin;
        public string Origin { get; set; }
        private string destination;
        public string Destination { get; set; }

        private DateTime expectedTime;
        public DateTime ExpectedTime { get; set; }

        private string status;
        public string Status { get; set; }
        //public string AirlineCode { get; internal set; }
        //public string AirlineCode { get;  set; }
        //public string? SpecialRequestCode { get; internal set; }
        //public string? BoardingGate { get; internal set; }
        //public string SpecialRequestCode { get; internal set; } = "Not Provided";  // Default value
        //public string BoardingGate { get; internal set; } = "Unassigned";  // Default value

        public Flight() { }

        public Flight(string fn, string o,string d,DateTime et,string s)
        {
            FlightNumber = fn;
            Origin = o;
            Destination = d;
            ExpectedTime = et;
            Status = s;
        }

        public virtual double CalculateFees()
        {
            double fees = 300.0;
            if (Origin == "Singapore (SIN)")
            {
                fees += 800;
            }
            else if (Destination == "Singapore (SIN)") 
            {
                fees += 500;
            }

            return fees;
        }


        public int CompareTo(Flight other)
        {
            return ExpectedTime.CompareTo(other.ExpectedTime);
        }


        public override string ToString() 
        {
            return "FlightNumber: " + FlightNumber + " Origin: " + Origin + " Destination: "+ Destination + " Expected Time: " + ExpectedTime +" Status: "+ Status;
        }

        


    }
}
