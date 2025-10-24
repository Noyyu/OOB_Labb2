namespace OOB_Labb2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var genericPlane = new Airplane(2005, "Shhhhhhhh", 240, 560, "white", "Dallas");
            var husquarnaMower = new LawnMower(2013, "Brup brup brup", 1, 10, "red", 3);
            var nikkisMazda = new NikkisCar(2010, "Brrrrr brrr", 5, 180, "green", 4);
            var boeing737 = new Boeing737(2011, "BROOOOOM", 215, 876, "white", "Stockholm", 2999);
            var JAS39Gripen = new JAS_39_Gripen(1988, "PUSHHHHHHH", 2, 9999, "gray", "Moscow", 26);

            Console.WriteLine(genericPlane.GetType().Name);
            genericPlane.GetStats();
            genericPlane.WhereIsThisGoing();
            genericPlane.GoToDestination("Denver");
            genericPlane.StartEngine();
            Console.WriteLine();

            Console.WriteLine(husquarnaMower.GetType().Name);
            husquarnaMower.GetStats();
            husquarnaMower.CutSomeGrass();
            husquarnaMower.GetHowMuchGrassHasBeenCut();
            husquarnaMower.Boost();
            husquarnaMower.Boost();
            husquarnaMower.StartEngine();
            Console.WriteLine();

            Console.WriteLine(nikkisMazda.GetType().Name);
            nikkisMazda.GetStats();
            nikkisMazda.GetAmountOfProblems();
            nikkisMazda.GenerateProblem();
            nikkisMazda.GetAmountOfProblems();
            nikkisMazda.StartEngine();
            Console.WriteLine();

            Console.WriteLine(boeing737.GetType().Name);
            boeing737.GetStats();
            boeing737.WhereIsThisGoing();
            boeing737.BuyATicket();
            boeing737.StartEngine();
            Console.WriteLine();

            Console.WriteLine(JAS39Gripen.GetType().Name);
            JAS39Gripen.GetStats();
            JAS39Gripen.KillSomeone();
            JAS39Gripen.GoToDestination("Horred");
            JAS39Gripen.StartEngine();
        }
    }
}
