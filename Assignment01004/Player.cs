namespace Assignment01004
{
    internal class Player
    {
        public string Name { get; set; }
        public int Balance { get; set; }
        public Hand Hand { get; set; }

        public Player(string name, int balance)
        {
            Name = name;
            Balance = balance;
            Hand = new Hand();
        }
        public void UpdateBalance() => Balance++;
        public void DecreaseBalance() => Balance--;

        public override string ToString()
        {
            return $"[{Name,-10}: {Balance,5}points]";
        }
    }
}
