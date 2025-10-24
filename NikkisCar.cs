using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOB_Labb2
{
    internal class NikkisCar: Vehicle
    {
        private int AmountOfProblemsThisYear { get; set; } = 0;

        public NikkisCar(int Year, string EngineSound, int Seats, int TopSpeed, string Color, int AmountOfProblemsThisYear)
            : base(Year, EngineSound, Seats, TopSpeed, Color)
        {
            this.AmountOfProblemsThisYear = AmountOfProblemsThisYear;
        }

        public void GenerateProblem()
        {
            AmountOfProblemsThisYear++;
            Console.WriteLine("Oh no! Another problem!");
        }
        public void GetAmountOfProblems()
        {
            Console.WriteLine("Nikki's car has suffered " + AmountOfProblemsThisYear + " problems this year");
        }
    }
}
