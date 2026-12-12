using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

//The C# code behind the HTML and the Model for the Index page. 

namespace OOP_Four_Pillars.Pages
{
    public class IndexModel : PageModel
    {

        //String method to display heading in Index page
        public string Heading { get; } = "The Four Pillars of OOP";

        //String array to display in list 
        /*
        public string[] Pillars { get; } =
            [
            "Abstraction",
            "Polymorphism",
            "Inheritance",
            "Encapsulation"
            ];
        */

        public (string Name, string Description)[] Pillars { get; } =
            [
            ("Abstraction", "Expose what an object does and hide how it does it."),
            ("Polymorphism", "Use the same method call to get behavior specific to the object."),
            ("Inheritance", "Reusue and extend behavior from a base class."),
            ("Encapsulation", "Control how an object's data is accessed and changed.")
            ];

        public void OnGet()
        {

        }
    }
}
