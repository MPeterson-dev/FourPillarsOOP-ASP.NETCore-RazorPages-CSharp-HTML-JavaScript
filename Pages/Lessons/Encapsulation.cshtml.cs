using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OOP_Four_Pillars.Models;

namespace OOP_Four_Pillars.Pages.Lessons
{

    public class EncapsulationModel : PageModel
    {
        //Gift card properties
        public bool FirstPurchaseSucceeded { get; private set; }
        public bool SecondPurchaseSucceeded { get; private set; }
        public decimal RemainingBalance { get; private set; }
        public decimal StartingBalance { get; private set; }

        //Restaurant properties
        public bool MarkedReadyTooEarly { get; private set; }
        public OrderStatus StatusAfterEarlyAttempt { get; private set; }
        public OrderStatus FinalOrderStatus { get; private set; }

        public void OnGet()
        {
            var giftCard = new GiftCard();

            StartingBalance = giftCard.Balance;
            FirstPurchaseSucceeded = giftCard.TrySpend(10m);
            SecondPurchaseSucceeded = giftCard.TrySpend(20m);
            RemainingBalance = giftCard.Balance;
            

            var order = new RestaurantOrder();

            MarkedReadyTooEarly = order.TryMarkReady();
            StatusAfterEarlyAttempt = order.Status;

            order.TryStartPreparing();
            order.TryMarkReady();

            FinalOrderStatus = order.Status;

        }
    }
}
