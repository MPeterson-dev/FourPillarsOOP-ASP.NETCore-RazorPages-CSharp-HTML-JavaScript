using Microsoft.AspNetCore.Mvc.RazorPages;
using OOP_Four_Pillars.Models;
namespace OOP_Four_Pillars.Pages.Lessons;

public class InheritanceModel : PageModel
{
    //Simple example Dog and Cow
    public string DogResult { get; private set; } = "";
    public string CowResult { get; private set; } = "";

    //Complex example Car and Motorcycle
    public string CarDetails { get; private set; } = "";
    public string EngineResult { get; private set; } = "";

    public string MotorcycleDetails { get; private set; } = "";
    public string MotorcycleEngineResult { get; private set; } = "";

    public void OnGet()
    {
        var dog = new Dog();
        var cow = new Cow();

        DogResult = $"{dog.Eat()} {dog.Speak()}";
        CowResult = $"{cow.Eat()} {cow.Speak()}";

        var myCar = new Car("Toyota", 4);

        CarDetails = $"Brand: {myCar.Brand}, Doors: {myCar.NumberOfDoors}";
        EngineResult = myCar.StartEngine();

        var myMotorcycle = new Motorcycle("Harley", 2);

        MotorcycleDetails = $"Brand: {myMotorcycle.Brand}, Tires: {myMotorcycle.NumberOfTires}";
        MotorcycleEngineResult = myMotorcycle.StartEngine();
    }

    public class Vehicle
    {
        public string Brand { get; }

        public Vehicle(string brand)
        {
            Brand = brand;
        }

        public string StartEngine()
        {
            return $"{Brand} engine started.";
        }

    }

    private class Car : Vehicle
    {
        public int NumberOfDoors { get; }

        public Car(string brand, int doors) : base(brand)
        {
            NumberOfDoors = doors;
        }

    }

    private class Motorcycle : Vehicle
    {
        public int NumberOfTires { get; }

        public Motorcycle(string brand, int tires) : base(brand)
        {
            NumberOfTires = tires;
        }

    }
}