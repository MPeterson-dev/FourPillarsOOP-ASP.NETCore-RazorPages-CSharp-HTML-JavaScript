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

        public (
            string Name,
            string Description,
            string Purpose,
            string DeveloperBenefit,
            string Example
        )[] Pillars
        { get; } =
        [
            (
        "Abstraction",
        "Abstraction exposes what an operation does while hiding how it works.",
        "Give callers a clear way to request an operation without needing to understand its internal steps.",
        "Developers can change the implementation while keeping existing callers working, as long as the operation still behaves as promised.",
        "A dashboard calls a method to export a report. The export can move from local storage to cloud storage while the dashboard still calls the same method."
    ),
    (
        "Polymorphism",
        "Polymorphism lets different object types respond to the same method call in their own way.",
        "Let calling code work with different types through a shared base class or interface.",
        "Developers can add a new type that supports the same operation and use it with existing code that works through the shared type.",
        "A notification service calls the same send method for email and text messages. Each sender handles delivery in its own way."
    ),
    (
        "Inheritance",
        "Inheritance lets a derived class reuse and extend behavior from a base class.",
        "Define shared properties and methods once for classes that represent different kinds of the same thing.",
        "Developers can update shared behavior in one place and add type-specific behavior in each derived class.",
        "A digital book and an audiobook both inherit a title and author from a publication class. The digital book adds a file format, and the audiobook adds a narrator."
    ),
    (
        "Encapsulation",
        "Encapsulation lets an object control how its data is accessed and changed.",
        "Keep an object in a valid state by making it enforce its own rules.",
        "Developers can call the same public method from different parts of the application and rely on it to enforce the same rules. This keeps validation and state changes in one place, so developers only need to update the rules once.",
        "An online checkout and a warehouse dashboard both call the same method to reserve inventory. With five units left, a request for three succeeds. A later request for three is declined, and the stock count stays at two."
    )
        ];

        public void OnGet()
        {

        }
    }
}
