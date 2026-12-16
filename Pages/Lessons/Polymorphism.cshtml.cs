using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OOP_Four_Pillars.Pages.Lessons;

public class PolymorphismModel : PageModel
{
    public List<string> AnimalSounds { get; } = new();
    public List<string> HandoffInstructions { get; } = new();

    public void OnGet()
    {
        Animal[] animals = { new Dog(), new Cow() };

        foreach (Animal animal in animals)
        {
            AnimalSounds.Add(animal.Speak());
        }

        IOrderHandoff[] orders = { new PickupOrder(), new DeliveryOrder() };

        foreach (IOrderHandoff order in orders)
        {
            HandoffInstructions.Add(order.GetHandoffInstructions());
        }
    }

    private class Animal
    {
        public virtual string Speak() => "Animal sound";
    }

    private class Dog : Animal
    {
        public override string Speak() => "Woof!";
    }

    private class Cow : Animal
    {
        public override string Speak() => "Mooooooo!";
    }

    private interface IOrderHandoff
    {
        string GetHandoffInstructions();
    }

    private class PickupOrder : IOrderHandoff
    {
        public string GetHandoffInstructions() => "Place the order on the pickup shelf.";
    }

    private class DeliveryOrder : IOrderHandoff
    {
        public string GetHandoffInstructions() => "Hand the order to the delivery driver.";
    }
}