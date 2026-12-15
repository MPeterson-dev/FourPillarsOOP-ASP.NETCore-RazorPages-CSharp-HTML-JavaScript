using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OOP_Four_Pillars.Models;

namespace OOP_Four_Pillars.Pages.Lessons
{
    public class AbstractionModel : PageModel
    {
        public string OrderResult { get; private set; } = "";
        
        public string LabResultMessage { get; private set; } = "";

        public void OnGet()
        {
            var restaurant = new Restaurant();
            OrderResult = restaurant.OrderFood("Cheeseburger");

            ILabResultProvider labResults = new SampleLabResultProvider();
            LabResultMessage = labResults.GetLabResult("P-101");

        }
    }
}
