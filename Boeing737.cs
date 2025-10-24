using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace OOB_Labb2
{
    internal class Boeing737: Airplane
    {
        public int CostToRide { get; private set; } = 0;

        public Boeing737(int Year, string EngineSound, int Seats, int TopSpeed, string Color, string Destination, int CostToRide)
        : base(Year, EngineSound, Seats, TopSpeed, Color, Destination)
        {
            this.CostToRide = CostToRide;
        }

        public void BuyATicket()
        {
            Console.WriteLine("You've baught a ticket for " + CostToRide + " kr to " + Destination);
        }
    }
}
