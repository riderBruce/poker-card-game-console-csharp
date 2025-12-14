using System;
using System.Linq;
using System.Text;

namespace Assignment01004
{
    internal class Game
    {
        const int CARD_PER_PERSON = 3;
        public int Round { get; set; } = 0;
        public int RoundUserWin { get; set; } = 0;
        public bool ShouldFinishAuto => Players.Any(p => p.Balance <= 0);
        public bool WantToContinue { get; set; } = true;

        public Player[] Players { get; set; }
        private Player User => Players.First(p => p.Name == "User");

        public Game(Player[] players) { Players = players; }

        public void Start()
        { 
            Console.WriteLine("Let's Start the Card Game." + "\n");
        }

        public void RunRound()
        {
            Round++;
            DisplayRound();

            Deck deck = new Deck();
            deck.Shuffle();
            deck.DealCards(Players, CARD_PER_PERSON);
            DisplayUserCards();

            bool wantToPlay = AskPlayOrFold();
            if (!wantToPlay) { return; }

            Player winner = Card.HandEvaluate(Players);
            Player loser = Players.First(p => p != winner);

            winner.UpdateBalance();
            loser.DecreaseBalance();
            if (winner == User) { RoundUserWin++; }

            DisplayResults(winner);

            if (ShouldFinishAuto) { return; }

            WantToContinue = AskContinue();
            if (WantToContinue) { return; }

            DisplaySummary(); return;
        }
        private void DisplayRound()
        {
            Console.Write($"Round({Round}) ");
            Console.WriteLine(new String('-', 40));
        }
        private void DisplayUserCards()
        {
            foreach (Card c in User.Hand.Cards) 
                Console.WriteLine(c);
            Console.WriteLine(new String('-', 60));
        }
        private bool AskPlayOrFold()
        {
            while (true)
            {
                Console.Write("Play or Fold? Push P(play) or F(fold): ");
                char input = char.ToUpper(Console.ReadKey().KeyChar);
                Console.WriteLine("\n" + new string('=', 60));

                switch (input)
                {
                    case 'P':
                        Console.WriteLine("\nLet's play!\n");
                        return true;
                    case 'F':
                        Console.WriteLine("\nYou folded! Moving to the next round.\n");
                        return false;
                    default:
                        Console.WriteLine("\nInvalid input.\n");
                        break;
                }
            }
        }
        private void DisplayResults(Player winner)
        {
            Console.WriteLine($"{winner.Name, -10} is the Winner!");
            foreach (var p in Players) Console.WriteLine(p);
            Console.WriteLine(new String('=', 60));
        }
        private bool AskContinue()
        {
            while (true)
            {
                Console.Write("Continue or Quit? Push C(continue) or Q(quit): ");
                char input = char.ToUpper(Console.ReadKey().KeyChar);
                Console.WriteLine("\n" + new string('=', 60));

                switch (input)
                {
                    case 'C':
                        Console.WriteLine("\nLet's continue!\n");
                        return true;
                    case 'Q':
                        Console.WriteLine("\nGame results >> \n");
                        return false;
                    default:
                        Console.WriteLine("\nInvalid input.\n");
                        break;
                }
            }
        }
        public void DisplaySummary()
        {
            Console.WriteLine(this);
        }
        private string DisplayPlayersBalance()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(new string('-', 60) + '\n');
            sb.Append($"The final Balance of both players: \n");
            foreach (Player p in Players)
            {
                sb.Append(p.ToString() + "\n");
            }
            sb.Append(new string('-', 60) + "\n");
            return sb.ToString();
        }
        public override string ToString()
        {
            return $"How many rounds played: {Round} \n" +
                   $"How many rounds user wins: {RoundUserWin} \n" +
                   DisplayPlayersBalance();
        }
    }
}
