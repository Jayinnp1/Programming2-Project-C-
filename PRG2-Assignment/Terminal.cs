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
    internal class Terminal
    {
        private string terminalName;
        public string TerminalName { get; set; }

        private Dictionary<string,Airline> airlines = new Dictionary<string,Airline>();
        public Dictionary<string,Airline> Airlines { get; set; }

        private Dictionary<string,Flight> flights = new Dictionary<string,Flight>();
        public Dictionary <string,Flight> Flights { get; set; }

        private Dictionary<string,BoardingGate> boardingGates = new Dictionary<string,BoardingGate>();
        public Dictionary<string,BoardingGate> BoardingGates { get; set; }
        private Dictionary<string,double> gateFees = new Dictionary<string,double>();
        public Dictionary<string,double> GateFees { get; set; }

        public Terminal() 
        {
            Airlines = new Dictionary<string, Airline>();
            Flights = new Dictionary<string, Flight>();
            BoardingGates = new Dictionary<string, BoardingGate>();
            GateFees = new Dictionary<string, double>();
        }

        public Terminal(string tn)
        {
            TerminalName = tn;
            Airlines = new Dictionary<string, Airline>();
            Flights = new Dictionary<string, Flight>();
            BoardingGates = new Dictionary<string, BoardingGate>();
            GateFees = new Dictionary<string, double>();
        }

        public bool AddAirline(Airline airline) 
        {
            if (airline == null)
            {
                Console.WriteLine("Airline cannot be null");
                return false;
            }
            else if (Airlines.ContainsKey(airline.Code))
            {
                Console.WriteLine("Airline code already exists, please try again");
                return false;
            }
            Airlines[airline.Code] = airline;
            return true;
        }

        public bool AddBoardingGate(BoardingGate boardingGate) 
        {
            if (boardingGate ==null) 
            {
                Console.WriteLine("Boardinggate cannot be null");
                return false;
            }
            else if (BoardingGates.ContainsKey(boardingGate.GateName))
            {
                Console.WriteLine("Boardinggate {0} already exist",boardingGate.GateName);
                return false;
            }
            BoardingGates[boardingGate.GateName] = boardingGate;
            return true;
        }
        public Airline GetAirlineFromFlight(Flight flight) 
        {
            if (flight == null) 
            {
                return null;
            }

            //find the airline based on the flight
            //return
            else if (airlines.ContainsKey(flight.FlightNumber))
            {
                return airlines[flight.FlightNumber];
            }
            return null;
        }

        public void PrintAirlineFees()
        {
            Console.WriteLine("Have not done this");
        }

        public override string ToString()
        {
            return "Terminal Name: " + TerminalName;
        }



    }
}
