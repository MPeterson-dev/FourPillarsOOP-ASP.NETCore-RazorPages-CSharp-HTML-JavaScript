namespace OOP_Four_Pillars.Models
{
    public enum OrderStatus
    {
        Placed,
        Preparing,
        Ready
    }

    public class RestaurantOrder
    {
        public OrderStatus Status { get; private set; } = OrderStatus.Placed;

        public bool TryStartPreparing()
        {
            if (Status != OrderStatus.Placed)
            {
                return false;
            }
            Status = OrderStatus.Preparing;
            return true;
        }

        public bool TryMarkReady()
        {
            if (Status != OrderStatus.Preparing)
            {
                return false;
            }
            Status = OrderStatus.Ready;
            return true;
            }
        }
}
