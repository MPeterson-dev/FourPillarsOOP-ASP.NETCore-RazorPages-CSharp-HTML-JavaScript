namespace OOP_Four_Pillars.Models;

public class Animal
{
    public string Eat() => "The animal is eating.";
}

public class Dog : Animal
{
    public string Speak() => "Woof!";
}

public class Cow : Animal
{
    public string Speak() => "Mooooooo!";
}