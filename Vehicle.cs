using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OOB_Labb2
{
    internal class Vehicle
    {
        public int Year { get; private set; } = 0;
        public string EngineSound { get; set; } = "noSound";
        public int Seats { get; set; } = 0;
        public int TopSpeed { get; private set; } = 0;
        public string Color { get; private set; } = "noColor";
        public bool IsBoosted { get; private set; } = false;
       
        
        public Vehicle(int Year, string EngineSound, int Seats, int TopSpeed, string Color)
        {
            this.Year = Year;
            this.EngineSound = EngineSound;
            this.Seats = Seats;
            this.Color = Color;
            this.TopSpeed = TopSpeed;
        }
        
        public void StartEngine()
        {
            Console.WriteLine(EngineSound);
        }
        public void Boost()
        {
            if (!IsBoosted)
            {
                TopSpeed += 30;
                IsBoosted = true;
                Console.WriteLine("This Vehicle now has a top speed of " + TopSpeed);
            }
            else
            {
                Console.WriteLine("This vehicle is already boosted");
            }
            
        }
        public void GetStats()
        {
            Console.WriteLine("Year: " + Year);
            Console.WriteLine("Seats: " + Seats);
            Console.WriteLine("Top speed: " + TopSpeed);
            Console.WriteLine("Color: " + Color);
        }
    }
}
