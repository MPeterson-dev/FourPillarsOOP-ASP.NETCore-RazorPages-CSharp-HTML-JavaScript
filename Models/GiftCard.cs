namespace OOP_Four_Pillars.Models
{
    public class GiftCard
    {
        public decimal Balance { get; private set; } = 25m;        

        public bool TrySpend(decimal amount)
        {
            if (amount <= 0 || amount > Balance)
            {
                return false;
            }

            Balance -= amount;
            return true; 
        }
    }
}
