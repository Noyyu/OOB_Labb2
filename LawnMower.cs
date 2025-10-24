using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOB_Labb2
{
    internal class LawnMower : Vehicle
    {
        private int AmountOfGrassCut {  get;  set; } = 0;

        public LawnMower(int Year, string EngineSound, int Seats, int TopSpeed, string Color, int amountOfGrassCut)
            : base (Year, EngineSound, Seats, TopSpeed, Color)
        {
            AmountOfGrassCut = amountOfGrassCut;
        }

        public void CutSomeGrass()
        {
            AmountOfGrassCut += new Random().Next(2, 5);
            Console.WriteLine("The mower cut some grass");
        }
        public void GetHowMuchGrassHasBeenCut()
        {
            Console.WriteLine("This boy has cut " + AmountOfGrassCut + " kg grass");
        }
    }
}
