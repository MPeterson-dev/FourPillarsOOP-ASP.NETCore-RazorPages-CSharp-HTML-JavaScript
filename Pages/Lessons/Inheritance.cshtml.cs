using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OOP_Four_Pillars.Pages.Lessons;

public class InheritanceModel : PageModel
{
    public string CarDetails { get; private set; } = "";
    public string EngineResult { get; private set; } = "";

    public string MotorcycleDetails { get; private set; } = "";
    public string MotorcycleEngineResult { get; private set; } = "";

    public void OnGet()
    {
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