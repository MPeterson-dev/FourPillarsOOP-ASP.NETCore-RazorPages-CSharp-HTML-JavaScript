namespace OOP_Four_Pillars.Models
{
    // 1. Base Class (Parent)
    public class Vehicle
    {
        public string Brand { get; set; }

        public Vehicle(string brand)
        {
            Brand = brand;
        }

        public void StartEngine()
        {
            Console.WriteLine($"{Brand} engine started.");
        }
    }

    // 2. Derived Class (Child)
    public class Car : Vehicle
    {
        public int NumberOfDoors { get; set; }

        // ': base(brand)' passes the brand parameter up to the Vehicle constructor
        public Car(string brand, int doors) : base(brand)
        {
            NumberOfDoors = doors;
        }

    }

    // 3. Usage
    class Program
    {
        static void Main()
        {
            Car myCar = new Car("Toyota", 4);

            // Inherited property and method from Vehicle
            Console.WriteLine($"Brand: {myCar.Brand}, Doors: {myCar.NumberOfDoors}");
            myCar.StartEngine(); // Output: Toyota engine started.

        }
    }
}
