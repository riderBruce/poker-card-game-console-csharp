using System;
using System.Linq;

namespace Assignment01004
{
    internal class PokerCardGameApp
    {
        const int PLAYER_NUMBER = 2;
        const int PLAYER_INITIAL_BALANCE = 10;

        static void Main(string[] args)
        {
            Player[] players = new Player[PLAYER_NUMBER]
            {
            new Player("Computer", PLAYER_INITIAL_BALANCE),
            new Player("User", PLAYER_INITIAL_BALANCE)
            };

            Player computer = players[0];
            Player user = players[1];

            Game game = new Game(players);

            game.Start();

            while (true)
            {
                if (computer.Balance <= 0)
                {
                    Console.WriteLine("Computer lost!"); break;
                }
                if (user.Balance <= 0)
                {
                    Console.WriteLine("User lost!"); break;
                }
                if (!game.WantToContinue)
                {
                    Console.WriteLine("User wants to Quit."); break;
                }
                game.RunRound();
            }

            Console.WriteLine(new string('=', 60));
            Console.ReadKey();
        }
    }
}
