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
    internal class DDJBFlight:Flight
    {
        private double requestFee;
        public double RequestFee { get; set; }

        public DDJBFlight() { }

        public DDJBFlight(string fn, string o, string d, DateTime et, string s, double req) : base(fn, o, d, et, s)
        {
            RequestFee = req;
        }

        public override double CalculateFees()
        {
            double fee = base.CalculateFees() + 300;
            //more code to calculate and then return fee
            return fee;
        }

        public override string ToString()
        {
            return base.ToString() + " RequestFee: " + RequestFee;
        }

    }
}
