using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOB_Labb2
{
    internal class JAS_39_Gripen: Airplane
    {
        private int Kills { get; set; }

        public JAS_39_Gripen(int Year, string EngineSound, int Seats, int TopSpeed, string Color, string Destination, int Kills)
        : base(Year, EngineSound, Seats, TopSpeed, Color, Destination)
        {
            this.Kills = Kills;
        }

        public void KillSomeone()
        {
            Kills += 1;
            Console.WriteLine("The JAS 39 Gripen killed a random person, im pretty sure he had a wife and kids");
            Console.WriteLine("This makes " + Kills + " confirmed kills");
        }
    }
}
