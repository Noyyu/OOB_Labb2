using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOB_Labb2
{
    internal class Airplane: Vehicle
    {
        internal string Destination { get; set; } = string.Empty;

        public Airplane(int Year, string EngineSound, int Seats, int TopSpeed, string Color, string Destination) 
            : base ( Year, EngineSound,  Seats,  TopSpeed,  Color)
        {
            this.Destination = Destination;
        }

        public void GoToDestination(string Destination)
        {
            this.Destination = Destination;
            Console.WriteLine("This plane now goes to " + Destination);
        }
        public void WhereIsThisGoing()
        {
            Console.WriteLine("This plane is going to " + Destination);
        }
    }
}
