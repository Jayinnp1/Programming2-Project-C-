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
    internal class Airline
    {
        private string name;
        public string Name { get; set; }

        private string code;
        public string Code { get; set; }

        private Dictionary<string, Flight> flights;
        public Dictionary<string, Flight> Flights { get; set; }

        public bool AddFlight(Flight flight)
        {
            if (flight == null)
            {
                return false;
            }
            else if (Flights.ContainsKey(flight.FlightNumber)) 
            {
                return false;
            }
            Flights[flight.FlightNumber] = flight;
            return true;
        }
        public Airline()
        {
            

        }

        public Airline(string n, string c)
        {
            Name = n;
            Code = c;
            

        }


        public double CalculateFees()
        {

            double fees = 0;
            return fees;
        }

        public bool RemoveFlight(Flight flight) 
        {
            if (flight == null)
            {
                return false;
            }
            else if (Flights.ContainsKey(flight.FlightNumber))
            {
                Flights.Remove(flight.FlightNumber);
                return true;
            }
            return false;

        }

        public override string ToString() 
        {
            return "Name: "+ Name+" Code:"+ Code;
        }


    }
}
