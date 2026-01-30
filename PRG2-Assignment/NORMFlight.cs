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
    internal class NORMFlight:Flight
    {
        public NORMFlight() { }
        public NORMFlight(string fn, string o, string d,DateTime et,string s):base(fn,o,d,et,s) { }


        public override double CalculateFees()
        {

            //need to determine if arriving or departing flight
            //Arriving flights = flights with destination (Singapore (SIN))
            //Departing flights = flights 
            double fee = base.CalculateFees();
            return fee;
        }

        public override string ToString() 
        {
            return base.ToString();
        }
    }
}
