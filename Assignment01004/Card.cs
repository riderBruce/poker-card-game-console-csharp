using System;
using System.Linq;

namespace Assignment01004
{
    enum Rank
    {
        One = 1, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King
    }
    enum Suit
    {
        Club = 1, Heart, Diamond, Spade
    }

    internal class Card
    {
        public Rank Num { get; set; }
        public Suit Type { get; set; }

        public Card(Rank num, Suit type)
        {
            Num = num;
            Type = type;
        }

        public static Player HandEvaluate(Player[] players)
        {
            Player computer = players.First(p => p.Name == "Computer");
            Player user = players.First(p => p.Name == "User");

            computer.Hand.Compute();
            Console.WriteLine("Computer > ");
            Console.WriteLine(computer.Hand);

            user.Hand.Compute();
            Console.WriteLine("User > ");
            Console.WriteLine(user.Hand);

            return (computer.Hand.AbsoluteGrade > user.Hand.AbsoluteGrade)
                ? computer
                : user;
        }

        public override string ToString()
        {
            return $"[{Num,7} of {Type,7}]";
        }
    }
}
