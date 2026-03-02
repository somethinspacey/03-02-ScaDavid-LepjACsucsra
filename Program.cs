using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _03_02_ScaDavid_LepjACsucsra
{
    internal class Program
    {
        static string[] TombMaker()
        {
            Console.WriteLine("kerem a jatekosok mennyiseget");
            int PlayerAmount = Int32.Parse(Console.ReadLine());
            string[] Players = new string[PlayerAmount];
            for (int i = 0; i < PlayerAmount; i++)
            {
                Console.WriteLine($"Kerem a(z) {i+1} szamu jatekos nevet:");
                Players[i] = Console.ReadLine();
            }
            Console.WriteLine("jatekosok felveve");
            return Players;
        }

        static void Main(string[] args)
        {
            string[] Players = TombMaker();
            int[] PlayerLocations = new int[Players.Length];
            int[] DiceResults = new int[Players.Length];
            string[] EndResults = new string[Players.Length];
            string FirstWinner;
            Random rnd = new Random();
            for (int i = 0; i < PlayerLocations.Length; i++)
            {
                PlayerLocations[i] = 0;
            }
            do
            {
                
                for (int i = 0; i < Players.Length; i++)
                {
                    DiceResults[i] = rnd.Next(1, 7);
                    if (DiceResults[i] == 6)
                    {
                        PlayerLocations[i] += 10;
                        Console.WriteLine($"{i}. jatekos roviditest talalt, 10 lepest mehet elore. elorehaladas utani helye: {PlayerLocations[i]}");
                    }else if(2 <= DiceResults[i] && DiceResults[i] <= 5)
                    {
                        PlayerLocations[i] += DiceResults[i];
                        Console.WriteLine($"{i}.jatekos {DiceResults[i]} lepest ment elore. elorehaladas utani helye: {PlayerLocations[i]}");
                    }
                    else
                    {
                        PlayerLocations[i] -= 3;
                        if (PlayerLocations[i] < 0)
                        {
                            PlayerLocations[i] = 0;
                        }
                        Console.WriteLine($"{i}. jatekos visszacsuszott 3 lepest. visszacsuszasa utani helye: {PlayerLocations[i]} ");
                    }
                    if (PlayerLocations[i] <= 50)
                    {
                        EndResults.Append(Players[i]);
                    }
                    if (PlayerLocations[i] == 25)
                    {
                        Console.WriteLine($"{Players[i]} jatekos pontosan 25 meternel jar, kap egy bonusz dobast");
                        i--; 
                    }
                        
                    

                }
            }while (PlayerLocations.Max() < 50);
            Console.WriteLine($"a jatek veget ert, mivel {EndResults[0]} nevu jatekos elerte elsokent a csucsot");
            Console.WriteLine($"a csucsra erkezes sorrendje: {EndResults.ToString()}");
            for (int i = 0; i < Players.Length; i++) {
                Console.WriteLine($"{Players[i]} vegso helye: {PlayerLocations[i]}");
            }
            

        }
    }
}
