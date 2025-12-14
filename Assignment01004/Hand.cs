using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Assignment01004
{
    internal class Hand
    {
        public List<Card> Cards = new List<Card>();

        public bool IsStraightFlush { get; private set; }
        public bool IsRoyalFlush { get; private set; }
        public int HandSummation { get; private set; }
        public int AbsoluteGrade { get; private set; }

        public void AddCard(Card card) => Cards.Add(card);
        public void Clear() => Cards.Clear();

        public void Compute()
        {
            if (Cards.Count != 3) { AbsoluteGrade = 0; return; }

            List<Card> arranged = Cards.OrderBy(c => c.Num).ToList();
            IsStraightFlush = CheckIsStraightFlush(arranged);
            IsRoyalFlush = CheckIsRoyalFlush(arranged);
            HandSummation = arranged.Sum(c => (int)c.Num);
            AbsoluteGrade = CalculateAbsoluteGrade();
        }
        private bool CheckIsStraightFlush(List<Card> arranged)
        {
            return ((int)arranged[0].Num + 1 == (int)arranged[1].Num &&
                    (int)arranged[1].Num + 1 == (int)arranged[2].Num);
        }
        private bool CheckIsRoyalFlush(List<Card> arranged)
        {
            return (IsStraightFlush &&
                    arranged[0].Type == arranged[1].Type &&
                    arranged[1].Type == arranged[2].Type);
        }

        private int CalculateAbsoluteGrade()
        {
            int WEIGHT_ROYAL = 100_000;
            int WEIGHT_STFL = 1000;

            return IsRoyalFlush ? WEIGHT_ROYAL * HandSummation :
                   IsStraightFlush ? WEIGHT_STFL * HandSummation :
                   HandSummation;
        }
        private string MyHand()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append(new string('-', 60) + '\n');
            foreach (var c in Cards.OrderBy(c => c.Num))
                sb.Append(c.ToString() + '\n');
            if (IsRoyalFlush)
                sb.Append("Hand is a royal flush.       @ @\n");
            else if (IsStraightFlush)
                sb.Append("Hand is a straight flush.    @\n");
            else
                sb.Append("Hand is other.\n");
            sb.Append($"Summation is {HandSummation}. \n");
            sb.Append(new string('-', 60) + '\n');

            return sb.ToString();
        }
        public override string ToString()
        {
            return MyHand();
        }
    }
}
